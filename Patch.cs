using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace SourceIcon;

[HarmonyPatch]
public static class FoodOriginPatch
{
  [HarmonyPostfix, HarmonyPatch(typeof(Trait), nameof(Trait.OnSetCardGrid))]
  public static void Trait_OnSetCardGrid_Postfix(Trait __instance, ButtonGrid b)
  {
    if (!(__instance is TraitFoodMeat && Settings.Meat || __instance is TraitFoodEgg && Settings.Egg || __instance is TraitDrinkMilkMother && Settings.Milk))
    {
      return;
    }

    var t = __instance;
    if (!t.owner.c_idRefCard.IsEmpty())
    {
      // ----------------------
      // Copied from TraitFigure.cs
      SourceChara.Row row = EClass.sources.charas.map.TryGetValue(t.owner.c_idRefCard);
      if (row == null)
        return;

      Transform transform = b.Attach<Transform>($"{ModInfo.Guid}/figure", rightAttach: false);
      int idSkin = ((EClass.core.config.game.antiSpider && row.skinAntiSpider != 0) ? row.skinAntiSpider : 0);
      var image = transform.GetChild(0).GetComponent<Image>();
      row.SetImage(image, null, 0, setNativeSize: false, 0, idSkin);
      // ----------------------

      image.transform.localScale = new Vector3(Settings.ZoomRate, Settings.ZoomRate, 1f);
    }
  }

  // HACK: It removes `ModInfo.Guid` from the path.
  //       This mod needs to specify a different id to `Attach` method
  //       to avoid name conflicts with figures provided by Elin original.
  //       But the path should be predefined. So we need to remove the id here.
  [HarmonyPrefix, HarmonyPatch(typeof(PoolManager), "_Spawn", new[] { typeof(string), typeof(string), typeof(Transform) })]
  public static void Prefix(ref string path)
  {
    if (path.Contains(ModInfo.Guid))
    {
      path = path.Replace($"{ModInfo.Guid}/", "");
    }
  }
}
