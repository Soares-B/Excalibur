using System.Collections.Generic;
using Avalonia.Controls;
using Excalibur.Models;
using Avalonia.Interactivity;
using Excalibur.UI.ViewModels;

namespace Excalibur.UI.Views;

public partial class MainWindow : Window
{    
    public IReadOnlyList<Media> Medias;
    public Library library;
    public MainWindow()
    {
        InitializeComponent();
        var vm = new MainViewModel();    
        DataContext = vm;
        Medias = vm.Medias;
        library = vm.library;
    }

    public void AddMediaWindow(object? sender, RoutedEventArgs e)
    {
        var add = new AddMediaWindow(library)
        {
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };
        add.Show();
    }
}