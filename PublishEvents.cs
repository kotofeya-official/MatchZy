using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;


namespace MatchZy
{
    public partial class MatchZy
    {
        private static readonly HttpClient s_httpClient = new()
        {
            Timeout = TimeSpan.FromSeconds(15)
        };

        private readonly ConcurrentQueue<MatchZyEvent> _eventQueue = new();
        private int _isProcessing = 0;

        public void EnqueueEvent(MatchZyEvent @event)
        {
            if (@event == null) return;

            _eventQueue.Enqueue(@event);

            if (Interlocked.CompareExchange(ref _isProcessing, 1, 0) == 0)
            {
                Task.Run(ProcessQueueAsync);
            }
        }

        private async Task ProcessQueueAsync()
        {
            try
            {
                while (_eventQueue.TryDequeue(out var @event))
                {
                    await SendEventAsync(@event);
                }
            }
            catch (Exception e)
            {
                Log($"[ProcessQueueAsync FATAL] {e.Message}");
            }
            finally
            {
                Interlocked.Exchange(ref _isProcessing, 0);

                // If more events were enqueued while we were finishing, start again.
                if (!_eventQueue.IsEmpty)
                {
                    if (Interlocked.CompareExchange(ref _isProcessing, 1, 0) == 0)
                    {
                        Task.Run(ProcessQueueAsync);
                    }
                }
            }
        }

        public async Task SendEventAsync(MatchZyEvent @event)
        {
            try
            {
                string? remoteLogUrl = matchConfig.RemoteLogURL;
                string? portalUrl = matchConfig.PortalURL;

                if (string.IsNullOrEmpty(remoteLogUrl) && string.IsNullOrEmpty(portalUrl)) return;

                string eventId = Guid.NewGuid().ToString("N");
                long timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

                JsonNode? baseNode = JsonSerializer.SerializeToNode(@event, @event.GetType());
                if (baseNode == null) return;

                string legacyJson = baseNode.ToJsonString();

                JsonNode? portalNode = baseNode.DeepClone();
                portalNode["event_id"] = eventId;
                portalNode["timestamp"] = timestamp;
                string portalJson = portalNode.ToJsonString();

                Log($"[SendEventAsync] Sending Event: {@event.EventName} for matchId: {liveMatchId} mapNumber: {matchConfig.CurrentMapNumber}");

                // Legacy get5/MatchZy remote log endpoint
                if (!string.IsNullOrEmpty(remoteLogUrl))
                {
                    var legacyHeaders = new Dictionary<string, string>();
                    if (!string.IsNullOrEmpty(matchConfig.RemoteLogHeaderKey) && !string.IsNullOrEmpty(matchConfig.RemoteLogHeaderValue))
                    {
                        legacyHeaders[matchConfig.RemoteLogHeaderKey] = matchConfig.RemoteLogHeaderValue;
                    }

                    await PostToUrlAsync(remoteLogUrl, legacyJson, legacyHeaders);
                }

                // New portal endpoint with HMAC signature
                if (matchConfig.PortalEnabled && !string.IsNullOrEmpty(portalUrl))
                {
                    string signature = ComputeHmacSignature(portalJson, matchConfig.PortalSecret);
                    var portalHeaders = new Dictionary<string, string>
                    {
                        { "X-MatchZy-Event-Id", eventId },
                        { "X-MatchZy-Signature", signature }
                    };

                    if (!string.IsNullOrEmpty(matchConfig.PortalHeaderKey) && !string.IsNullOrEmpty(matchConfig.PortalHeaderValue))
                    {
                        portalHeaders[matchConfig.PortalHeaderKey] = matchConfig.PortalHeaderValue;
                    }

                    await PostToUrlAsync(portalUrl, portalJson, portalHeaders);
                }
            }
            catch (Exception e)
            {
                Log($"[SendEventAsync FATAL] An error occurred: {e.Message}");
            }
        }

        private async Task PostToUrlAsync(string url, string json, Dictionary<string, string> headers)
        {
            for (int attempt = 0; attempt < 3; attempt++)
            {
                HttpRequestMessage? request = null;
                try
                {
                    request = new HttpRequestMessage(HttpMethod.Post, url)
                    {
                        Content = new StringContent(json, Encoding.UTF8, "application/json")
                    };

                    foreach (var header in headers)
                    {
                        request.Headers.TryAddWithoutValidation(header.Key, header.Value);
                    }

                    var response = await s_httpClient.SendAsync(request);

                    if (response.IsSuccessStatusCode)
                    {
                        Log($"[PostToUrlAsync] POST to {url} succeeded: {response.StatusCode}");
                        return;
                    }

                    string responseBody = await response.Content.ReadAsStringAsync();
                    Log($"[PostToUrlAsync] POST to {url} failed: {response.StatusCode}, {responseBody}");

                    if (attempt < 2)
                    {
                        await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt)));
                    }
                }
                catch (Exception e)
                {
                    Log($"[PostToUrlAsync] Attempt {attempt + 1} to {url} failed: {e.Message}");

                    if (attempt < 2)
                    {
                        await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt)));
                    }
                }
                finally
                {
                    request?.Dispose();
                }
            }
        }

        private static string ComputeHmacSignature(string payload, string secret)
        {
            if (string.IsNullOrEmpty(secret)) return string.Empty;

            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
            byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
            return Convert.ToHexString(hash).ToLowerInvariant();
        }
    }
}
