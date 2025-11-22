using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace SourceIcon;

internal static class ModInfo
{
  internal const string Guid = "me.pocke.source-icon";
  internal const string Name = "Source Icon";
  internal const string Version = "1.0.0";
}

[BepInPlugin(ModInfo.Guid, ModInfo.Name, ModInfo.Version)]
internal class SourceIcon : BaseUnityPlugin
{
  internal static SourceIcon Instance { get; private set; }

  public void Awake()
  {
    Instance = this;

    var harmony = new Harmony(ModInfo.Guid);
    harmony.PatchAll();
  }

  public static void Log(object message)
  {
    Instance.Logger.LogInfo(message);
  }
}
