using BepInEx;
using HarmonyLib;

namespace SourceIcon;

internal static class ModInfo
{
  internal const string Guid = "me.pocke.source-icon";
  internal const string Name = "Source Icon";
  internal const string Version = "1.1.0";
}

[BepInPlugin(ModInfo.Guid, ModInfo.Name, ModInfo.Version)]
internal class SourceIcon : BaseUnityPlugin
{
  internal static SourceIcon Instance { get; private set; }

  public void Awake()
  {
    Instance = this;

    Settings.meat = Config.Bind("Enabled", "Meat", true, new BepInEx.Configuration.ConfigDescription("Show source icon on meats."));
    Settings.egg = Config.Bind("Enabled", "Egg", true, new BepInEx.Configuration.ConfigDescription("Show source icon on eggs."));
    Settings.milk = Config.Bind("Enabled", "Milk", true, new BepInEx.Configuration.ConfigDescription("Show source icon on milks."));
    Settings.naughtyBook = Config.Bind("Enabled", "NaughtyBook", true, new BepInEx.Configuration.ConfigDescription("Show source icon on naughty books."));
    Settings.gene = Config.Bind("Enabled", "Gene", true, new BepInEx.Configuration.ConfigDescription("Show source icon on genes."));
    Settings.shrine = Config.Bind("Enabled", "Shrine", true, new BepInEx.Configuration.ConfigDescription("Show the hammer in the color of the material on shrines that change the material of an item."));

    Settings.zoomRate = Config.Bind("Settings", "ZoomRate", 0.6f, new BepInEx.Configuration.ConfigDescription("Zoom rate of the source icon.", new BepInEx.Configuration.AcceptableValueRange<float>(0.1f, 2.0f)));

    var harmony = new Harmony(ModInfo.Guid);
    harmony.PatchAll();
  }

  public static void Log(object message)
  {
    Instance.Logger.LogInfo(message);
  }
}
