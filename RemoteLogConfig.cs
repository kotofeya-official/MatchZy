using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Attributes.Registration;
using CounterStrikeSharp.API.Modules.Commands;

namespace MatchZy
{
    public partial class MatchZy
    {
        [ConsoleCommand("get5_remote_log_url", "If defined, all events are sent to this URL over HTTP. If no protocol is provided")]
        [ConsoleCommand("matchzy_remote_log_url", "If defined, all events are sent to this URL over HTTP. If no protocol is provided")]
        public void RemoteLogURLCommand(CCSPlayerController? player, CommandInfo command)
        {
            if (player != null) return;
            string url = command.ArgByIndex(1);

            if (!IsValidUrl(url))
            {
                Log($"[RemoteLogURLCommand] Invalid URL: {url}. Please provide a valid URL!");
                return;
            }

            matchConfig.RemoteLogURL = url;
        }

        [ConsoleCommand("get5_remote_log_header_key", "If defined, a custom HTTP header with this name is added to the HTTP requests for events")]
        [ConsoleCommand("matchzy_remote_log_header_key", "If defined, a custom HTTP header with this name is added to the HTTP requests for events")]
        public void RemoteLogHeaderKeyCommand(CCSPlayerController? player, CommandInfo command)
        {
            if (player != null) return;
            string header = command.ArgByIndex(1).Trim();

            if (header != "") matchConfig.RemoteLogHeaderKey = header;
        }

        [ConsoleCommand("get5_remote_log_header_value", "If defined, the value of the custom header added to the events sent over HTTP")]
        [ConsoleCommand("matchzy_remote_log_header_value", "If defined, the value of the custom header added to the events sent over HTTP")]
        public void RemoteLogHeaderValueCommand(CCSPlayerController? player, CommandInfo command)
        {
            if (player != null) return;
            string headerValue = command.ArgByIndex(1).Trim();

            if (headerValue != "") matchConfig.RemoteLogHeaderValue = headerValue;
        }

        [ConsoleCommand("matchzy_portal_url", "If defined, all events are sent to this URL over HTTP with HMAC signature.")]
        public void PortalURLCommand(CCSPlayerController? player, CommandInfo command)
        {
            if (player != null) return;
            string url = command.ArgByIndex(1);

            if (!IsValidUrl(url))
            {
                Log($"[PortalURLCommand] Invalid URL: {url}. Please provide a valid URL!");
                return;
            }

            matchConfig.PortalURL = url;
        }

        [ConsoleCommand("matchzy_portal_secret", "Secret used to sign webhook payloads to the portal.")]
        public void PortalSecretCommand(CCSPlayerController? player, CommandInfo command)
        {
            if (player != null) return;
            string secret = command.ArgByIndex(1).Trim();

            if (secret != "") matchConfig.PortalSecret = secret;
        }

        [ConsoleCommand("matchzy_portal_header_key", "If defined, a custom HTTP header with this name is added to the portal requests.")]
        public void PortalHeaderKeyCommand(CCSPlayerController? player, CommandInfo command)
        {
            if (player != null) return;
            string header = command.ArgByIndex(1).Trim();

            if (header != "") matchConfig.PortalHeaderKey = header;
        }

        [ConsoleCommand("matchzy_portal_header_value", "If defined, the value of the custom header added to the portal requests.")]
        public void PortalHeaderValueCommand(CCSPlayerController? player, CommandInfo command)
        {
            if (player != null) return;
            string headerValue = command.ArgByIndex(1).Trim();

            if (headerValue != "") matchConfig.PortalHeaderValue = headerValue;
        }

        [ConsoleCommand("matchzy_portal_full_telemetry", "If set to 1, MatchZy sends kill/hurt/plant/defuse/chat events to the portal.")]
        public void PortalFullTelemetryCommand(CCSPlayerController? player, CommandInfo command)
        {
            if (player != null) return;
            string args = command.ArgString;

            matchConfig.PortalFullTelemetry = bool.TryParse(args, out bool value) ? value : args != "0";
        }
    }
}
