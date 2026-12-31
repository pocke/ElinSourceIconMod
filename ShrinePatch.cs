using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace SourceIcon;

[HarmonyPatch]
public static class ShrinePatch
{
  private const string AttachId = ModInfo.Guid + "/shrine";

  // 32px, the size on an installed shrine, at the default ZoomRate of 0.6.
  private const float SymbolSize = 32f / 0.6f;

  // An installed shrine has the symbol 7px above the center of its picture.
  // That is 5.7px in the slot, where scaleIcon shrinks the picture to 82%.
  private const float SymbolOffsetY = 5f;

  // Lower than the others, so that the hammer sits in the hollow of its shrine.
  private const float HammerOffsetY = 3f;

  // The picture of the hammer shrine is 3px higher in its cell than the others and leaves room below it.
  private const float HammerShrineOffsetY = -4f;

  // The color RenderRow.SetImage uses for a picture without a material color.
  private static readonly Color NeutralColor = new(0.5f, 0.5f, 0.5f);

  private static readonly Dictionary<int, Sprite> sprites = new();

  [HarmonyPostfix, HarmonyPatch(typeof(Trait), nameof(Trait.OnSetCardGrid))]
  public static void Trait_OnSetCardGrid_Postfix(Trait __instance, ButtonGrid b)
  {
    if (!Settings.Shrine || __instance is not TraitShrine shrine)
    {
      return;
    }
    // isOn is false once the shrine has been used.
    if (!shrine.owner.isOn || !shrine.owner.IsIdentified)
    {
      return;
    }
    var data = shrine.Shrine;
    // The game has no picture for this shrine: its tile is blank.
    if (data.id == "item")
    {
      return;
    }

    // ButtonGrid.Attach would take the figure from the pool shared with the character icons,
    // and the layout set below would remain on them.
    var transform = PoolManager.Spawn<Transform>($"attach_{AttachId}", "UI/Element/Grid/Attach/figure", b.transform);
    transform.name = AttachId;
    b.listAttach.Add(transform);

    var image = transform.GetChild(0).GetComponent<Image>();
    image.sprite = GetSprite(data.tile);
    image.color = GetColor(shrine);

    var rect = image.rectTransform;
    rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
    rect.sizeDelta = new Vector2(SymbolSize, SymbolSize);
    rect.localScale = new Vector3(Settings.ZoomRate, Settings.ZoomRate, 1f);

    var icon = b.icon.rectTransform;
    var offsetY = SymbolOffsetY;
    if (data.id == "material")
    {
      offsetY = HammerOffsetY;
      // RenderRow.SetImage sets the pivot again for the next item in the slot, but not the position.
      icon.pivot -= new Vector2(0f, HammerShrineOffsetY / icon.rect.height);
    }
    rect.position = icon.TransformPoint(icon.rect.center + new Vector2(0f, offsetY));
  }

  // An installed shrine is drawn in the color of GetMaterial whatever its type is,
  // but the material changes the effect of these two only.
  private static Color GetColor(TraitShrine shrine)
  {
    if (shrine.Shrine.id is not ("material" or "armor"))
    {
      return NeutralColor;
    }
    var color = shrine.GetMaterial().matColor;
    color.a = 1f;
    return color;
  }

  private static Sprite GetSprite(int shrineTile)
  {
    if (!sprites.TryGetValue(shrineTile, out var sprite) || !sprite)
    {
      sprites[shrineTile] = sprite = CreateSprite(shrineTile);
    }
    return sprite;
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
