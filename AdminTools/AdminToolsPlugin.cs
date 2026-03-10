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
    var target = Funcs.FindTarget(targetName);

    if (target == null || !target.IsValid)
    {
      info.ReplyToCommand(Consts.PrefixedMessage($"Player '{targetName}' not found."));
      return;
    }

    _mutedPlayers.Add(target.SteamID);

    target.VoiceFlags = VoiceFlags.Muted;

    info.ReplyToCommand(Consts.PrefixedMessage($"Player {target.PlayerName} has been muted."));
    target.PrintToCenterAlert(Consts.PrefixedMessage("You have been muted by an admin."));
  }

  [ConsoleCommand("css_unmute", "Unmutes a player by name")]
  [CommandHelper(minArgs: 1, usage: "<name>")]
  [RequiresPermissionsOr(Consts.ADMIN_FLAG, Consts.CHAT_FLAG)]
  public void UnmutePlayer(CCSPlayerController? caller, CommandInfo info)
  {
    string targetName = info.GetArg(1);
    var target = Funcs.FindTarget(targetName);

    if (target == null || !target.IsValid)
    {
      info.ReplyToCommand(Consts.PrefixedMessage($"Player '{targetName}' not found."));
      return;
    }

    _mutedPlayers.Remove(target.SteamID);

    target.VoiceFlags = VoiceFlags.Normal;

    info.ReplyToCommand(Consts.PrefixedMessage($"Player {target.PlayerName} has been unmuted."));
    target.PrintToCenterAlert(Consts.PrefixedMessage("You have been unmuted by an admin."));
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
    Server.PrintToChatAll(Consts.PrefixedMessage("All players have been muted by an admin."));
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
    Server.PrintToChatAll(Consts.PrefixedMessage("All players have been unmuted by an admin."));
  }

  [RequiresPermissions("@css/chat", "@css/generic")]
    [ConsoleCommand("css_bc", "Broadcast a message to the center of everyone's screen")]
    [CommandHelper(minArgs: 1, usage: "<message>")]
    public void OnBroadcastCommand(CCSPlayerController? admin, CommandInfo info)
    {
        string message = info.ArgString.Trim();

        if (string.IsNullOrEmpty(message)) return;

        Funcs.BroadcastAll(message);

        admin?.PrintToChat(Consts.PrefixedMessage("Broadcast sent successfully!"));
    }

  public override void Load(bool hotReload)
  {
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(Consts.PrefixedMessage("AdminToolsPlugin loaded."));
    Console.ResetColor();
  }

  public override void Unload(bool hotReload)
    {
        Console.WriteLine(Consts.PrefixedMessage("AdminToolsPlugin unloaded."));
    }
}
