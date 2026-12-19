using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;

using Excalibur.UI.ViewModels;

namespace Excalibur.UI.Controls;

public partial class LibraryButtons : UserControl
{
    public LibraryButtons()
    {
        InitializeComponent();
    }

    public void SortSelect(object? sender, RoutedEventArgs e)
    {
        if (sender is MenuItem menuItem)
        {
            string selected = menuItem.Name?.ToString();

            if (!string.IsNullOrWhiteSpace(selected))
            {
                if (DataContext is MainViewModel vm)
                {
                    vm.SetSort(selected);
                    vm.RefreshMedias();
                }
            }
        }
    }
}