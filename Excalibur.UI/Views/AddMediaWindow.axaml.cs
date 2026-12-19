using Avalonia.Controls;
using Excalibur.UI.ViewModels;
using Avalonia.Platform.Storage;
using Avalonia.Interactivity;
using System.IO;
using Excalibur.Models;
using System;

namespace Excalibur.UI.Views;

public partial class AddMediaWindow : Window
{
    public event Action? MediaAdded;

    public AddMediaWindow(Library lib)
    {
        InitializeComponent();
        var vm = new AddMediaViewModel(lib);
        vm.MediaAdded += () =>
        {
            MediaAdded?.Invoke();
            Close();
        };
        DataContext = vm;
    }

    public void CloseWindow(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    private async void OpenStorage(object? sender, RoutedEventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(
            new FilePickerOpenOptions
            {
                AllowMultiple = false
            });

        if (files.Count == 0)
            return; 

        if (DataContext is AddMediaViewModel vm)
        {
            string chosenPath = files[0].Path.LocalPath;
            if (sender is Button button)
            {
                switch(button.Tag?.ToString())
                {
                    case "File":
                        vm.MediaPath = chosenPath;
                        break;
                    case "Cover":
                        string extension = Path.GetExtension(chosenPath).TrimStart('.');
                        switch (extension.ToLowerInvariant())
                        {
                            case "webp":
                            case "gif":
                            case "bmp":
                            case "pjp":
                            case "pjpeg":
                            case "jfif":
                            case "jpeg":
                            case "jpg":
                            case "png":
                                vm.CoverPath = chosenPath;
                                break;
                            default:                            
                                break;
                        }
                        break;
                    default:
                        break;
                }                                                                    
            }
            
        }
    }
}