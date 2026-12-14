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
    private readonly Library library;

    public string MediaName { get; set; } = string.Empty;
    public int MediaYear { get; set; }
    public IReadOnlyList<IStorageFile>? MediaFiles { get; set; }
    public string MediaExtension { get; set; } = string.Empty;
    public IReadOnlyList<IStorageFile>? CoverFiles { get; set; }

    private readonly AddMediaViewModel addViewModel;

    public AddMediaWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        library = viewModel.Library;
        DataContext = viewModel;
    }

    private async void MediaOpenStorage(object? sender, RoutedEventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions());
        MediaFiles = files;

        if (files.Count > 0)
        {
            LocationButton.Content = files[0].Path.LocalPath;
            addViewModel.MediaPath = files[0].Path.LocalPath;
            MediaExtension = Path.GetExtension(files[0].Path.LocalPath);
        }
    }

    private async void CoverOpenStorage(object? sender, RoutedEventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions());
        CoverFiles = files;

        if (files.Count > 0)
            CoverButton.Content = files[0].Path.LocalPath;
            addViewModel.CoverPath = files[0].Path.LocalPath;
    }

    private void Cancel(object? sender, RoutedEventArgs e) => Close();

    private void AddMedia(object? sender, RoutedEventArgs e)
    {
        MediaName = NameBox.Text ?? string.Empty;
        if (string.IsNullOrWhiteSpace(YearBox.Text))
        {
            MediaYear = 0;
        }
        else
        {
            MediaYear = int.TryParse(YearBox.Text, out int year) ? year : 0;
        }

        if (string.IsNullOrWhiteSpace(MediaName) ||
            MediaFiles == null || MediaFiles.Count == 0)
            return;

        string mediaPath = MediaFiles[0].Path.LocalPath;
        string? coverPath = CoverFiles is { Count: > 0 }
            ? CoverFiles[0].Path.LocalPath
            : null;

        bool added = false;
        switch (MediaExtension)
        {
            case ".epub":
                added = library.AddMedia(new Book(MediaName, MediaYear, coverPath), mediaPath);
                break;
        }

        if (added)
            Close();
    }
}
