using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Admin;
using CounterStrikeSharp.API.Core.Attributes.Registration;
using CounterStrikeSharp.API.Modules.Commands;
using System.Linq;
using TomerCore;

public class AdminToolsPlugin : BasePlugin
{
  public override string ModuleName => "AdminTools";
  public override string ModuleVersion => "0.1.0";

  private HashSet<ulong> _mutedPlayers = new();


  [GameEventHandler]
  public HookResult OnPlayerConnect(EventPlayerConnectFull @event, GameEventInfo info)
  {
    var player = @event.Userid;
    if (player != null && player.IsValid && _mutedPlayers.Contains(player.SteamID))
    {
      player.VoiceFlags = VoiceFlags.Muted;
    }
    return HookResult.Continue;
  }

  [ConsoleCommand("css_mute", "Mutes a player by name")]
  [CommandHelper(minArgs: 1, usage: "<name>")]
  [RequiresPermissionsOr(Consts.ADMIN_FLAG, Consts.CHAT_FLAG)]
  public void MutePlayer(CCSPlayerController? caller, CommandInfo info)
  {
    string targetName = info.GetArg(1);
    var target = Utilities.GetPlayers().FirstOrDefault(p =>
        p.PlayerName.Contains(targetName, StringComparison.OrdinalIgnoreCase));

    if (target == null || !target.IsValid)
    {
      info.ReplyToCommand($"{Consts.PREFIX} Player '{targetName}' not found.");
      return;
    }

    _mutedPlayers.Add(target.SteamID);

    target.VoiceFlags = VoiceFlags.Muted;

    info.ReplyToCommand($"{Consts.PREFIX} Player {target.PlayerName} has been muted.");
    target.PrintToCenterAlert($"{Consts.PREFIX} You have been muted by an admin.");
  }

  [ConsoleCommand("css_unmute", "Unmutes a player by name")]
  [CommandHelper(minArgs: 1, usage: "<name>")]
  [RequiresPermissionsOr(Consts.ADMIN_FLAG, Consts.CHAT_FLAG)]
  public void UnmutePlayer(CCSPlayerController? caller, CommandInfo info)
  {
    string targetName = info.GetArg(1);
    var target = Utilities.GetPlayers().FirstOrDefault(p =>
        p.PlayerName.Contains(targetName, StringComparison.OrdinalIgnoreCase));

    if (target == null || !target.IsValid)
    {
      info.ReplyToCommand($"{Consts.PREFIX} Player '{targetName}' not found.");
      return;
    }

    bool wasInList = _mutedPlayers.Remove(target.SteamID);

    target.VoiceFlags = VoiceFlags.Normal;

    info.ReplyToCommand($"{Consts.PREFIX} Player {target.PlayerName} has been unmuted.");
    target.PrintToCenterAlert($"{Consts.PREFIX} You have been unmuted by an admin.");
  }


  [ConsoleCommand("css_muteall", "Mutes all players")]
  [CommandHelper(minArgs: 0, usage: "")]
  [RequiresPermissionsOr(Consts.ADMIN_FLAG, Consts.CHAT_FLAG)]
  public void MuteAllPlayers(CCSPlayerController? caller, CommandInfo info)
  {
    var players = Utilities.GetPlayers();
    foreach (var player in players)
    {
      if (player.IsValid)
      {
        _mutedPlayers.Add(player.SteamID);
        player.VoiceFlags = VoiceFlags.Muted;
      }
    }
    Server.PrintToChatAll($"{Consts.PREFIX} All players have been muted by an admin.");
  }

  [ConsoleCommand("css_unmuteall", "Unmutes all players")]
  [CommandHelper(minArgs: 0, usage: "")]
  [RequiresPermissionsOr(Consts.ADMIN_FLAG, Consts.CHAT_FLAG)]
  public void UnmuteAllPlayers(CCSPlayerController? caller, CommandInfo info)
  {
    var players = Utilities.GetPlayers();
    foreach (var player in players)
    {
      if (player.IsValid)
      {
        _mutedPlayers.Remove(player.SteamID);
        player.VoiceFlags = VoiceFlags.Normal;
      }
    }
    Server.PrintToChatAll($"{Consts.PREFIX} All players have been unmuted by an admin.");
  }

  public override void Load(bool hotReload)
  {
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("AdminToolsPlugin loaded.");
    Console.ResetColor();
  }
}
