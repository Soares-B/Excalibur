using Avalonia.Controls;
using Excalibur.Models;
using Avalonia.Interactivity;
using Excalibur.UI.ViewModels;

namespace Excalibur.UI.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel vm;
    public Library library;

    public MainWindow()
    {
        InitializeComponent();
        vm = new MainViewModel();    
        DataContext = vm;        
        library = vm.library;
    }

    public async void AddMediaWindow(object? sender, RoutedEventArgs e)
    {
        var add = new AddMediaWindow(library)
        {
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };

        add.MediaAdded += () => vm.RefreshMedias();

        await add.ShowDialog(this);
    }

    public void SortSelect(object? sender, RoutedEventArgs e)
    {
        if (sender is MenuItem menuItem)
        {
            string selected = menuItem.Name?.ToString();

            if(!string.IsNullOrWhiteSpace(selected))
            {
                vm.SetSort(selected);
            }
        }
    }
}