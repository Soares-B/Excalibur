using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Excalibur.Models;
using System.IO;
using System;
using System.IO;
using Lnk;

namespace Excalibur.UI.ViewModels;

public partial class AddMediaViewModel : ObservableValidator
{
    private Library library;

    public event Action? MediaAdded;

    [ObservableProperty]
    [Required(ErrorMessage = "Invalid media name.")]
    [NotifyDataErrorInfo]
    [NotifyCanExecuteChangedFor(nameof(AddMediaCommand))]
    private string mediaName = string.Empty;
    
    [ObservableProperty]
    private string mediaYear = string.Empty;

    [ObservableProperty]
    [Required(ErrorMessage = "Invalid media file.")]
    [NotifyDataErrorInfo]
    [NotifyCanExecuteChangedFor(nameof(AddMediaCommand))]
    private string mediaPath = string.Empty;

    [ObservableProperty]
    private string coverPath = string.Empty;

    public AddMediaViewModel(Library lib)
    {
        ValidateAllProperties();
        library = lib;
    }

    [RelayCommand(CanExecute = nameof(CanAddMedia))]
    private void AddMedia()
    {
        ValidateAllProperties();
        if(HasErrors) return;

        string extension = Path.GetExtension(MediaPath).TrimStart('.');

        int insertYear = int.TryParse(MediaYear, out int year) ? year : 0;
        string? insertCover = CoverPath != string.Empty ? CoverPath : null;

        if (extension.ToLowerInvariant() == "lnk")
        {
            LnkFile shortcutFile = Lnk.Lnk.LoadFile(MediaPath);
            var target = Path.Combine(
                shortcutFile.LocalPath ?? "",
                shortcutFile.CommonPath ?? ""
            );
            extension = Path.GetExtension(target).TrimStart('.');
        }

        switch (extension.ToLowerInvariant())
        {
            // Books
            case "pdf":
            case "epub":
                library.AddMedia(new Book(MediaName, insertYear, coverPath: insertCover), MediaPath);
                MediaAdded?.Invoke();
                break;
            // Games        
            case "exe":
                library.AddMedia(new Game(MediaName, insertYear, coverPath: insertCover), MediaPath);
                MediaAdded?.Invoke();
                break;
        }
    }

    private bool CanAddMedia()
    {
        return !HasErrors;
    }
}