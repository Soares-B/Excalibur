using CommunityToolkit.Mvvm.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Excalibur.UI.ViewModels;

public partial class AddMediaViewModel : ObservableValidator{

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Media name is required.")]
    private string mediaName = string.Empty;

    [ObservableProperty]
    private int mediaYear = 0;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Media file path is required.")]

    private string mediaPath = string.Empty;
    
    [ObservableProperty]
    private string? coverPath = string.Empty;

    [RelayCommand]
    private void AddMedia()
    {
        ValidateAllProperties();

        if (HasErrors) return;

        int MediaYear = int.TryParse(mediaYear, out int year) ? year : 0;

    }
}