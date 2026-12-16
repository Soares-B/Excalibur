using System.Collections.Generic;
using Avalonia.Styling;

namespace Excalibur.UI.Themes;

public class ThemeVariants
{
    public static readonly ThemeVariant Saber = new("Saber", ThemeVariant.Dark);

    public static readonly ThemeVariant Miku = new("Miku", ThemeVariant.Dark);

    public static readonly Dictionary<string, ThemeVariant> Themes = new()
{
    ["Saber"] = Saber,
    ["Miku"] = Miku,
};
}