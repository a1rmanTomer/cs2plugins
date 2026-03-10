using TomerCore;
using CounterStrikeSharp.API.Core;
using Microsoft.VisualBasic;
using System.IO.IsolatedStorage;
using System.ComponentModel;

namespace a1rUtilsPlugin;

public class a1rUtilsPlugin : BasePlugin
{
  public override string ModuleName => "a1rUtils";
  public override string ModuleVersion => "0.1.0";

  [ConsoleCommand("css_rs", "Reset your score")]
  public void ResetScore(CCSPlayerController? caller, CommandInfo info)
  {
    if (caller == null || !caller.IsValid)
    {
        info.ReplyToCommand($"{Consts.PREFIX} This command can only be used by a player.");
        return;
    }

    if (info.ArgCount > 1)
    {
        info.ReplyToCommand($"{Consts.PREFIX} Usage: !rs");
        return;
    }

    caller.Score = 0;
    caller.Frags = 0;
    caller.Deaths = 0;
    caller.Assists = 0;
    caller.MVPs = 0;
    Utilities.SetModel(caller, "");
    
    info.ReplyToCommand($"{Consts.PREFIX} Your score has been reset.");
  }

  public override void Load(bool hotReload)
  {
    Console.WriteLine($"{Consts.PREFIX} a1rUtilsPlugin loaded.");
  }
}
