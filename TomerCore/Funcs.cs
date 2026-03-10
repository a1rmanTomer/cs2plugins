namespace TomerCore;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;

public static class Funcs
{
    public static void SayAll(string message)
    {
        Server.PrintToChatAll($"{Consts.PREFIX} {message}");
    }
    public static void BroadcastAll(string message)
{    foreach (var player in Utilities.GetPlayers().Where(p => p.IsValid && !p.IsBot))
     {
        player.PrintToCenter($"{Consts.PREFIX} {message}");
     }
}

    public static CCSPlayerController? FindTarget(string input)
{
    var players = Utilities.GetPlayers().Where(p => p.IsValid && !p.IsBot).ToList();

    // SteamID64 (ulong)
    if (ulong.TryParse(input, out ulong sid) && sid > 76561197960265728)
    {
        return players.FirstOrDefault(p => p.SteamID == sid);
    }

    // Exact Name Match
    var exactName = players.FirstOrDefault(p => 
        p.PlayerName.Equals(input, StringComparison.OrdinalIgnoreCase));
    if (exactName != null) return exactName;

    // Try Partial Name Match
    return players.FirstOrDefault(p => 
        p.PlayerName.Contains(input, StringComparison.OrdinalIgnoreCase));
}
}

