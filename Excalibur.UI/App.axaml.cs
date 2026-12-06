using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Excalibur.UI.ViewModels;
using Excalibur.UI.Views;
using System;

namespace Excalibur.UI;

public partial class App : Application
{
    public override void Initialize()
    {
        Console.WriteLine("1 - Inicializando App");

        AvaloniaXamlLoader.Load(this);

        Console.WriteLine("2 - App carregado");
    }

    public override void OnFrameworkInitializationCompleted()
    {
        Console.WriteLine("3 - Inicializando janela");

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            Console.WriteLine("4 - Criando MainWindow");

            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainViewModel(),
            };
        }

        base.OnFrameworkInitializationCompleted();

        Console.WriteLine("5 - Inicialização concluída");
    }
}