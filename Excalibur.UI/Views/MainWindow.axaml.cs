using Avalonia.Controls;

namespace Excalibur.UI.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void AddMedia_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var window = new AddMediaWindow();
        window.ShowDialog(this);
    }
}