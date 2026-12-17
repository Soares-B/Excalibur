using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Excalibur.UI.Views;
using Excalibur.Models;
using System.Collections.Generic;
using Excalibur.UI.Themes;

namespace Excalibur.UI;

public partial class App : Application
{
    public override void Initialize()
    {
        Library library = new();
        Dictionary<string, string> config = library.GetConfig();
        string theme = config["CurrentTheme"];        
        AvaloniaXamlLoader.Load(this);
        RequestedThemeVariant = ThemeVariants.Themes[theme];
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }

    public void ChangeTheme(string theme)
    {
        Library library = new();
        library.ConfigChange("SelectedTheme", theme);
        RequestedThemeVariant = ThemeVariants.Themes[theme];        
    }
}