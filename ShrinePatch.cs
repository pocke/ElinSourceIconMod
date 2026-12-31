using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace SourceIcon;

[HarmonyPatch]
public static class ShrinePatch
{
  private const string AttachId = ModInfo.Guid + "/shrine";

  // 32px, the size on an installed shrine, at the default ZoomRate of 0.6.
  private const float HammerSize = 32f / 0.6f;

  // An installed shrine has the hammer 7px above the center of its picture,
  // but there is not enough room for that in the slot.
  private const float HammerOffsetY = 3f;

  private const float ShrineOffsetY = -4f;

  private static Sprite hammerSprite;

  [HarmonyPostfix, HarmonyPatch(typeof(Trait), nameof(Trait.OnSetCardGrid))]
  public static void Trait_OnSetCardGrid_Postfix(Trait __instance, ButtonGrid b)
  {
    if (!Settings.Shrine || __instance is not TraitShrine shrine)
    {
      return;
    }
    // isOn is false once the shrine has been used.
    if (!shrine.owner.isOn || !shrine.owner.IsIdentified || shrine.Shrine.id != "material")
    {
      return;
    }

    // ButtonGrid.Attach would take the figure from the pool shared with the character icons,
    // and the layout set below would remain on them.
    var transform = PoolManager.Spawn<Transform>($"attach_{AttachId}", "UI/Element/Grid/Attach/figure", b.transform);
    transform.name = AttachId;
    b.listAttach.Add(transform);

    var image = transform.GetChild(0).GetComponent<Image>();
    if (!hammerSprite)
    {
      hammerSprite = CreateSprite(shrine.Shrine.tile);
    }
    image.sprite = hammerSprite;
    var color = shrine.GetMaterial().matColor;
    color.a = 1f;
    image.color = color;

    var rect = image.rectTransform;
    rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
    rect.sizeDelta = new Vector2(HammerSize, HammerSize);
    rect.localScale = new Vector3(Settings.ZoomRate, Settings.ZoomRate, 1f);

    var icon = b.icon.rectTransform;
    // RenderRow.SetImage sets the pivot again for the next item in the slot, but not the position.
    icon.pivot -= new Vector2(0f, ShrineOffsetY / icon.rect.height);
    rect.position = icon.TransformPoint(icon.rect.center + new Vector2(0f, HammerOffsetY));
  }

  // The picture that TraitShrine.OnRenderExtra draws on an installed shrine.
  // The sprite is cut out in the same way as RenderRow.GetSprite.
  private static Sprite CreateSprite(int shrineTile)
  {
    var renderer = EClass.core.refs.renderers.objs_shrine;
    var texture = (Texture2D)renderer.pass.mat.GetTexture("_MainTex");
    var tiling = renderer.pass.pmesh.tiling;
    var tile = renderer.ConvertTile(shrineTile);
    var width = (int)(texture.width / tiling.x);
    var height = (int)(texture.height / tiling.y);
    var column = tile % (int)tiling.x;
    var row = tile / (int)tiling.x;
    var area = new Rect(column * width, texture.height - (row + 1) * height, width, height);
    return Sprite.Create(texture, area, Vector2.zero, 100f, 0u, SpriteMeshType.FullRect);
  }
}
