using System.Text.Json.Serialization;

namespace MatchZy;
public class MatchZyEvent
{
    public MatchZyEvent(string eventName)
    {
        EventName = eventName;
    }

    [JsonPropertyName("event")]
    public string EventName { get; }
}

public class MatchZyMatchEvent : MatchZyEvent
{
    [JsonPropertyName("matchid")]
    public required long MatchId { get; init; }

    protected MatchZyMatchEvent(string eventName) : base(eventName)
    {
    }
}

public class MatchZyMatchTeamEvent : MatchZyMatchEvent
{
    [JsonPropertyName("team")]
    public required string Team { get; init; }

    protected MatchZyMatchTeamEvent(string eventName) : base(eventName)
    {
    }
}

public class MatchZyMapEvent : MatchZyMatchEvent
{
    [JsonPropertyName("map_number")]
    public required int MapNumber { get; init; }

    protected MatchZyMapEvent(string eventName) : base(eventName)
    {
    }
}

public class MatchZyMapTeamEvent : MatchZyMapEvent
{
    [JsonPropertyName("team_int")]
    public required int TeamNumber { get; init; }

    protected MatchZyMapTeamEvent(string eventName) : base(eventName)
    {
    }
}

public class MatchZyRoundEvent : MatchZyMapEvent
{
    [JsonPropertyName("round_number")]
    public required int RoundNumber { get; init; }

    protected MatchZyRoundEvent(string eventName) : base(eventName)
    {
    }
}

public class MatchZyTimedRoundEvent : MatchZyRoundEvent
{
    [JsonPropertyName("round_time")]
    public required int RoundTime { get; init; }

    protected MatchZyTimedRoundEvent(string eventName) : base(eventName)
    {
    }
}

public class MatchZyPlayerRoundEvent : MatchZyRoundEvent
{

    [JsonPropertyName("player")]
    public required int Player { get; init; }

    protected MatchZyPlayerRoundEvent(string eventName) : base(eventName)
    {
    }
}

public class MatchZyPlayerTimedRoundEvent : MatchZyTimedRoundEvent
{
    [JsonPropertyName("player")]
    public required int Player { get; init; }

    protected MatchZyPlayerTimedRoundEvent(string eventName) : base(eventName)
    {
    }
}

public class MatchZyPlayerDisconnectedEvent : MatchZyMatchEvent
{
    [JsonPropertyName("player")]
    public required int Player { get; init; }

    public MatchZyPlayerDisconnectedEvent() : base("player_disconnect")
    {
    }
}

public class MatchZySeriesStartedEvent : MatchZyMatchEvent
{
    [JsonPropertyName("team1")]
    public required MatchZyTeamWrapper Team1 { get; init; }

    [JsonPropertyName("team2")]
    public required MatchZyTeamWrapper Team2 { get; init; }

    [JsonPropertyName("num_maps")]
    public required int NumberOfMaps { get; init; }

    public MatchZySeriesStartedEvent() : base("series_start")
    {
    }
}

public class MatchZySeriesResultEvent : MatchZyMatchEvent
{
    [JsonPropertyName("time_until_restore")]
    public required int TimeUntilRestore { get; init; }

    [JsonPropertyName("winner")]
    public required Winner Winner { get; init; }

    [JsonPropertyName("team1_series_score")]
    public required int Team1SeriesScore { get; init; }

    [JsonPropertyName("team2_series_score")]
    public required int Team2SeriesScore { get; init; }

    public MatchZySeriesResultEvent() : base("series_end")
    {
    }
}

public class GoingLiveEvent : MatchZyMapEvent
{
    public GoingLiveEvent() : base("going_live")
    {
    }
}

public class MatchZyRoundEndedEvent : MatchZyTimedRoundEvent
{

    [JsonPropertyName("reason")]
    public required int Reason { get; init; }

    [JsonPropertyName("winner")]
    public required Winner Winner { get; init; }

    [JsonPropertyName("team1")]
    public required MatchZyStatsTeam StatsTeam1 { get; init; }

    [JsonPropertyName("team2")]
    public required MatchZyStatsTeam StatsTeam2 { get; init; }

    public MatchZyRoundEndedEvent() : base("round_end")
    {
    }
}

public class MapResultEvent : MatchZyMapEvent
{
    [JsonPropertyName("winner")]
    public required Winner Winner { get; init; }

    [JsonPropertyName("team1")]
    public required MatchZyStatsTeam StatsTeam1 { get; init; }

    [JsonPropertyName("team2")]
    public required MatchZyStatsTeam StatsTeam2 { get; init; }

    public MapResultEvent() : base("map_result")
    {
    }
}

public class MatchZyMapSelectionEvent : MatchZyMatchTeamEvent
{
    [JsonPropertyName("map_name")]
    public required string MapName { get; init; }

    protected MatchZyMapSelectionEvent(string eventName) : base(eventName)
    {
    }
}

public class MatchZyMapPickedEvent : MatchZyMapSelectionEvent
{
    [JsonPropertyName("map_number")]
    public required int MapNumber { get; init; }

    public MatchZyMapPickedEvent() : base("map_picked")
    {
    }
}

public class MatchZyMapVetoedEvent : MatchZyMapSelectionEvent
{
    public MatchZyMapVetoedEvent() : base("map_vetoed")
    {
    }
}

public class MatchZySidePickedEvent : MatchZyMapSelectionEvent
{
    [JsonPropertyName("map_number")]
    public required int MapNumber { get; init; }

    [JsonPropertyName("side")]
    public required string Side { get; init; }

    public MatchZySidePickedEvent() : base("side_picked")
    {
    }
}

public class MatchZyDemoUploadedEvent : MatchZyMatchEvent
{
    [JsonPropertyName("map_number")]
    public required int MapNumber { get; init; }

    [JsonPropertyName("filename")]
    public required string FileName { get; init; }

    [JsonPropertyName("success")]
    public bool Success { get; set; }

    public MatchZyDemoUploadedEvent() : base("demo_upload_ended")
    {
    }
}

public class MatchZyPlayerConnectEvent : MatchZyMatchEvent
{
    [JsonPropertyName("player")]
    public required int Player { get; init; }

    [JsonPropertyName("steamid")]
    public required string SteamId { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    public MatchZyPlayerConnectEvent() : base("player_connect")
    {
    }
}

public class MatchZyPlayerDeathEvent : MatchZyRoundEvent
{
    [JsonPropertyName("victim")]
    public required int Victim { get; init; }

    [JsonPropertyName("victim_steamid")]
    public required string VictimSteamId { get; init; }

    [JsonPropertyName("attacker")]
    public int Attacker { get; init; }

    [JsonPropertyName("attacker_steamid")]
    public string AttackerSteamId { get; init; } = "";

    [JsonPropertyName("assister")]
    public int Assister { get; init; }

    [JsonPropertyName("weapon")]
    public string Weapon { get; init; } = "";

    [JsonPropertyName("headshot")]
    public bool Headshot { get; init; }

    public MatchZyPlayerDeathEvent() : base("player_death")
    {
    }
}

public class MatchZyPlayerHurtEvent : MatchZyRoundEvent
{
    [JsonPropertyName("victim")]
    public required int Victim { get; init; }

    [JsonPropertyName("attacker")]
    public int Attacker { get; init; }

    [JsonPropertyName("dmg_health")]
    public int DmgHealth { get; init; }

    [JsonPropertyName("dmg_armor")]
    public int DmgArmor { get; init; }

    [JsonPropertyName("health")]
    public int Health { get; init; }

    [JsonPropertyName("weapon")]
    public string Weapon { get; init; } = "";

    public MatchZyPlayerHurtEvent() : base("player_hurt")
    {
    }
}

public class MatchZyBombPlantedEvent : MatchZyPlayerRoundEvent
{
    [JsonPropertyName("site")]
    public int Site { get; init; }

    public MatchZyBombPlantedEvent() : base("bomb_planted")
    {
    }
}

public class MatchZyBombDefusedEvent : MatchZyPlayerRoundEvent
{
    [JsonPropertyName("site")]
    public int Site { get; init; }

    public MatchZyBombDefusedEvent() : base("bomb_defused")
    {
    }
}

public class MatchZyRoundStartEvent : MatchZyMapEvent
{
    [JsonPropertyName("round_number")]
    public int RoundNumber { get; init; }

    public MatchZyRoundStartEvent() : base("round_start")
    {
    }
}

public class MatchZyPauseEvent : MatchZyMatchEvent
{
    [JsonPropertyName("team")]
    public required string Team { get; init; }

    [JsonPropertyName("type")]
    public required string Type { get; init; }

    public MatchZyPauseEvent() : base("pause")
    {
    }
}

public class MatchZyUnpauseEvent : MatchZyMatchEvent
{
    [JsonPropertyName("team")]
    public required string Team { get; init; }

    public MatchZyUnpauseEvent() : base("unpause")
    {
    }
}

public class MatchZyChatEvent : MatchZyMatchEvent
{
    [JsonPropertyName("player")]
    public int Player { get; init; }

    [JsonPropertyName("message")]
    public required string Message { get; init; }

    public MatchZyChatEvent() : base("player_chat")
    {
    }
}