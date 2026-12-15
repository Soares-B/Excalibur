using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.Controls;
using System.IO;
using System.Collections.Generic;
using Excalibur.Models;
using Excalibur.UI.ViewModels;

namespace Excalibur.UI.Views;

public partial class AddMediaWindow : Window
{

    public string MediaName { get; set; } = string.Empty;
    public int MediaYear { get; set; }
    public IReadOnlyList<IStorageFile>? MediaFiles { get; set; }
    public string MediaExtension { get; set; } = string.Empty;
    public IReadOnlyList<IStorageFile>? CoverFiles { get; set; }

    private readonly AddMediaViewModel addViewModel;

    public AddMediaWindow(AddMediaViewModel addViewModel)
    {
        InitializeComponent();
        addViewModel = addViewModel;
        DataContext = addViewModel;
    }

    private async void MediaOpenStorage(object? sender, RoutedEventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions());
        MediaFiles = files;

        if (files.Count > 0)
        {
            LocationButton.Content = files[0].Path.LocalPath;
            addViewModel.MediaPath = files[0].Path.LocalPath;
            addViewModel.MediaExtension = Path.GetExtension(files[0].Path.LocalPath);
        }
    }

    private async void CoverOpenStorage(object? sender, RoutedEventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions());
        CoverFiles = files;

        if (files.Count > 0)
        {
            CoverButton.Content = files[0].Path.LocalPath;
            addViewModel.CoverPath = files[0].Path.LocalPath;
        }            
    }

    private void Cancel(object? sender, RoutedEventArgs e) => Close();
}
