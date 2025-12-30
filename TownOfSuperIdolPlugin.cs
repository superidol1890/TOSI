using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using MiraAPI.PluginLoading;
using Reactor;
using Reactor.Networking;
using Reactor.Networking.Attributes;
using Reactor.Utilities;

namespace TownOfSuperIdol;

[BepInAutoPlugin("TownOfSuperIdol", "TownOfSuperIdol", "1.0.0")]
[BepInProcess("Among Us.exe")]
[BepInDependency(ReactorPlugin.Id)]
[ReactorModFlags(ModFlags.RequireOnAllClients)]
public partial class TownOfSuperIdolPlugin : BasePlugin, IMiraPlugin
{
    public Harmony Harmony { get; } = new(Id);
    public const string VersionString = "1.0.0";
    public string OptionsTitleText => "TownOfSuperIdol";
    public ConfigFile GetConfigFile() => Config;
    public override void Load()
    {
        ReactorCredits.Register("TownOfSuperIdol", VersionString, false, ReactorCredits.AlwaysShow);
        Harmony.PatchAll();
    }
}