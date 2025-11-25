using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace SourceIcon;

[HarmonyPatch]
public static class SourceIconPatch
{
  // This method is copied from TraitFigure.cs and modified
  [HarmonyPostfix, HarmonyPatch(typeof(Trait), nameof(Trait.OnSetCardGrid))]
  public static void Trait_OnSetCardGrid_Postfix(Trait __instance, ButtonGrid b)
  {
    var t = __instance;
    if (!(t is TraitFoodMeat && Settings.Meat || t is TraitFoodEgg && Settings.Egg || t is TraitDrinkMilkMother && Settings.Milk || t is TraitErohon && Settings.NaughtyBook || t is TraitGene && Settings.Gene))
    {
      return;
    }
    if (!t.owner.IsIdentified)
    {
      return;
    }

    var row = GetRow(t);
    if (row != null)
    {
      Transform transform = b.Attach<Transform>($"{ModInfo.Guid}/figure", rightAttach: false);
      int idSkin = ((EClass.core.config.game.antiSpider && row.skinAntiSpider != 0) ? row.skinAntiSpider : 0);
      var image = transform.GetChild(0).GetComponent<Image>();
      row.SetImage(image, null, 0, setNativeSize: false, 0, idSkin);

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

  private static SourceChara.Row GetRow(Trait t)
  {
    if (!t.owner.c_idRefCard.IsEmpty())
      return EClass.sources.charas.map.TryGetValue(t.owner.c_idRefCard);

    if (!t.owner.c_idRefName.IsEmpty())
      return EClass.sources.charas.map.TryGetValue(t.owner.c_idRefName);

    return null;
  }
}
