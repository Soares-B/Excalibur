using System.Collections.Generic;
using System.Linq;
using Avalonia.Styling;

namespace Excalibur.UI.Themes;

public class ThemeVariants
{
    public static readonly ThemeVariant ExcaliburNoir = new("Excalibur Noir", ThemeVariant.Dark);
    public static readonly ThemeVariant ExcaliburMagma = new("Excalibur Magma", ThemeVariant.Dark);
    public static readonly ThemeVariant ExcaliburPumpkin = new("Excalibur Pumpkin", ThemeVariant.Dark);
    public static readonly ThemeVariant ExcaliburGold = new("Excalibur Gold", ThemeVariant.Dark);
    public static readonly ThemeVariant ExcaliburForest = new("Excalibur Forest", ThemeVariant.Dark);
    public static readonly ThemeVariant ExcaliburOcean = new("Excalibur Ocean", ThemeVariant.Dark);
    public static readonly ThemeVariant ExcaliburIris = new("Excalibur Iris", ThemeVariant.Dark);
    public static readonly ThemeVariant ExcaliburSakura = new("Excalibur Sakura", ThemeVariant.Dark);
    public static readonly ThemeVariant ExcaliburCookies = new("Excalibur Cookies", ThemeVariant.Dark);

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
    public static readonly ThemeVariant Cappucino = new("Capucino", ThemeVariant.Dark);
    public static readonly Dictionary<string, ThemeVariant> Themes = new()
    {
        ["Excalibur Noir"] = ExcaliburNoir,
        ["Excalibur Magma"] = ExcaliburMagma,
        ["Excalibur Pumpkin"] = ExcaliburPumpkin,
        ["Excalibur Gold"] = ExcaliburGold,
        ["Excalibur Forest"] = ExcaliburForest,
        ["Excalibur Ocean"] = ExcaliburOcean,
        ["Excalibur Iris"] = ExcaliburIris,
        ["Excalibur Sakura"] = ExcaliburSakura,
        ["Excalibur Cookies"] = ExcaliburCookies,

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
        ["Cappucino"] = Cappucino,
    };
}

public class ThemeGroup
{
    public string Name {get; set;}
    public List<KeyValuePair<string, ThemeVariant>> ThemeList { get; set; }

    public ThemeGroup(string name, params string[] themes)
    {
        Name = name;

        ThemeList = themes
            .Where(t => ThemeVariants.Themes.ContainsKey(t))
            .Select(t => new KeyValuePair<string, ThemeVariant>(
                t,
                ThemeVariants.Themes[t]
            ))
            .ToList();
    }
}