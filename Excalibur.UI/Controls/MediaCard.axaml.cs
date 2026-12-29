using Avalonia.Controls;
using Avalonia.Input;
using Excalibur.Models;
using Excalibur.UI.ViewModels;
using Excalibur.UI.Views;
using Avalonia.Interactivity;

namespace Excalibur.UI.Controls;

public partial class MediaCard : UserControl
{
    public MediaCard()
    {
        InitializeComponent();
    }

    public void SelectMedia(object? sender, PointerPressedEventArgs e)
    {
        var media = DataContext as Media;

        var mainWindow = TopLevel.GetTopLevel(this) as MainWindow;
        var mainViewModel = mainWindow?.DataContext as MainViewModel;

        mainViewModel.MediaDetailsOpen(media);
    }
}