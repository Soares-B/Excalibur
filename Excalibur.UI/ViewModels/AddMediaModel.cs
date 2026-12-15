using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Excalibur.Models;
using System.ComponentModel.DataAnnotations;

namespace Excalibur.UI.ViewModels;

public partial class AddMediaViewModel : ObservableValidator{

    private readonly Library library;

    public AddMediaViewModel(Library library)
    {
        this.library = library;
    }

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Media name is required.")]
    private string mediaName = string.Empty;

    [ObservableProperty]
    private string mediaYear;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Media file path is required.")]
    private string mediaPath = string.Empty;

    [ObservableProperty]
    private string mediaExtension = string.Empty;

    [ObservableProperty]
    private string? coverPath = string.Empty;

    [RelayCommand]
    private void AddMedia()
    {
        ValidateAllProperties();

        if (HasErrors) return;

        int MediaYear = int.TryParse(mediaYear, out int year) ? year : 0;

        bool added = false;

        switch (mediaExtension)
        {
            case ".epub":
                break;
        }

    }
}