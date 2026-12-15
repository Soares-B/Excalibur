using Avalonia.Controls;
using Excalibur.UI.ViewModels;

namespace Excalibur.UI.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private async void AddMedia_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is not MainViewModel viewModel)
            return;

        var vm = new AddMediaViewModel(viewModel.Library);
        var window = new AddMediaWindow(vm);
        await window.ShowDialog(this);
        viewModel.RefreshMedias();
    }
}
