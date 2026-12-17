using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Styling;

namespace Excalibur.UI.Controls;

public partial class ThemeCard : UserControl
{
    private string tn = "";
    public ThemeCard()
    {
        InitializeComponent();
        DataContextChanged += (_, _) => LoadColors();
    }

    private static IBrush? Get(string key, ThemeVariant theme) =>
        Application.Current!.TryGetResource(key, theme, out var v) ? v as IBrush : null;

    private void LoadColors()
    {
        if (DataContext is not KeyValuePair<string, ThemeVariant> kv) return;
        tn = kv.Key;
        var t = kv.Value;

        Card.Background = Get("Color4", t);
        Card.BorderBrush = Get("Color3", t);
        Title.Foreground = Get("Color1", t);

        Sw1.Background = Get("Color1", t);
        Sw2.Background = Get("Color2", t);
        Sw3.Background = Get("Color3", t);
        Sw4.Background = Get("Color4", t);
        Sw4.BorderBrush = Get("Color1", t);
        Sw5.Background = Get("Color5", t);
        Bttn.Background = Get("Color5", t);
        Bttn.Foreground = Get("Color1", t);
    }

    public void SelectTheme(object? sender, RoutedEventArgs e)
    {
        var app = (App)Application.Current!;
        app.ChangeTheme(tn);
    }
}