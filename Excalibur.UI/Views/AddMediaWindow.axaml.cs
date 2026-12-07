using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.Controls;
using System.IO;
using System.Collections.Generic;
using Excalibur.Models;

namespace Excalibur.UI.Views;

public partial class AddMediaWindow : Window
{

    Library library = new Library();

    public string MediaName {get; set;}
    public int MediaYear {get; set;}
    public IReadOnlyList<IStorageFile> MediaFiles {get; set;}
    public string MediaExtension {get; set;}
    public IReadOnlyList<IStorageFile> CoverFiles {get; set;}
    public string CoverExtension {get; set;}
    
    public AddMediaWindow()
    {
        InitializeComponent();
    }

   private async void MediaOpenStorage(object? sender, RoutedEventArgs e)
    {
        MediaFiles = await StorageProvider.OpenFilePickerAsync(
            new FilePickerOpenOptions()
        );

        if (MediaFiles.Count > 0)
        {
            LocationButton.Content = MediaFiles[0].Path.LocalPath;
            MediaExtension = Path.GetExtension(MediaFiles[0].Path.LocalPath);
        }
    }

    private async void CoverOpenStorage(object? sender, RoutedEventArgs e)
    {
        CoverFiles = await StorageProvider.OpenFilePickerAsync(
            new FilePickerOpenOptions()
        );

        if (CoverFiles.Count > 0)
        {
            CoverButton.Content = CoverFiles[0].Path.LocalPath;
        }
    }

    private void Cancel(object? sender, RoutedEventArgs e)
    {
        this.Close();
    }

    private void AddMedia(object? sender, RoutedEventArgs e)
    {
        MediaName = NameBox.Text ?? string.Empty;
        MediaYear = int.TryParse(YearBox.Text, out int year) ? year : 0;

        if (string.IsNullOrWhiteSpace(MediaName) || 
            MediaYear <= 0 ||
            MediaFiles == null || MediaFiles.Count == 0)
        {
            return;
        }

        switch (MediaExtension)
        {
            case ".epub":
                {
                    library.AddMedia(new Book(MediaName, MediaYear, CoverFiles[0].Path.LocalPath), MediaFiles[0].Path.LocalPath);
                    break;
                }
        }
    }

}