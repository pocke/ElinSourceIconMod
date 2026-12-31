using BepInEx.Configuration;

namespace SourceIcon;

public static class Settings
{
  public static ConfigEntry<bool> meat;
  public static ConfigEntry<bool> egg;
  public static ConfigEntry<bool> milk;
  public static ConfigEntry<bool> naughtyBook;
  public static ConfigEntry<bool> gene;
  public static ConfigEntry<bool> shrine;

  public static ConfigEntry<float> zoomRate;

  public static bool Meat
  {
    get { return meat.Value; }
    set { meat.Value = value; }
  }

  public static bool Egg
  {
    get { return egg.Value; }
    set { egg.Value = value; }
  }

  public static bool Milk
  {
    get { return milk.Value; }
    set { milk.Value = value; }
  }
  public static bool NaughtyBook
  {
    get { return naughtyBook.Value; }
    set { naughtyBook.Value = value; }
  }

  public static float ZoomRate
  {
    get { return zoomRate.Value; }
    set { zoomRate.Value = value; }
  }

  public static bool Gene
  {
    get { return gene.Value; }
    set { gene.Value = value; }
  }

  public static bool Shrine
  {
    get { return shrine.Value; }
    set { shrine.Value = value; }
  }
}
