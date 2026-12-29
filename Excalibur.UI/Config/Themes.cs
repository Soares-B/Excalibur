using System.Collections.Generic;
using Avalonia.Styling;

namespace Excalibur.UI.Themes;

public class ThemeVariants
{
    public static readonly ThemeVariant Saber = new("Saber", ThemeVariant.Dark);
    public static readonly ThemeVariant Miku = new("Miku", ThemeVariant.Dark);
    public static readonly ThemeVariant Dreams = new("Dreams", ThemeVariant.Dark);
    public static readonly ThemeVariant Trials = new("Trials", ThemeVariant.Dark);
    public static readonly ThemeVariant Vampire = new("Vampire", ThemeVariant.Dark);
    public static readonly ThemeVariant Savant = new("Savant", ThemeVariant.Dark);
    public static readonly ThemeVariant Mist = new("Mist", ThemeVariant.Dark);
    public static readonly ThemeVariant Milk = new("Milk", ThemeVariant.Dark);
    public static readonly ThemeVariant Proxy = new("Proxy", ThemeVariant.Dark);
    public static readonly ThemeVariant Gem = new("Gem", ThemeVariant.Dark);
    public static readonly ThemeVariant Capuccino = new("Capuccino", ThemeVariant.Dark);
    public static readonly Dictionary<string, ThemeVariant> Themes = new()
    {
        ["Saber"] = Saber,
        ["Miku"] = Miku,
        ["Dreams"] = Dreams,
        ["Trials"] = Trials,
        ["Vampire"] = Vampire,
        ["Savant"] = Savant,
        ["Mist"] = Mist,
        ["Milk"] = Milk,
        ["Proxy"] = Proxy,
        ["Gem"] = Gem,
        ["Capuccino"] = Capuccino,
    };
}