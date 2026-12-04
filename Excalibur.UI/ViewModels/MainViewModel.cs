using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using Excalibur.Models;
namespace Excalibur.UI.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private Library library = new Library();
    public IReadOnlyList<Media> Medias { get; private set; } = [];

    public MainViewModel()
    {
        Medias = library.AllMedias();
    }

    [ObservableProperty]
    public partial string Greeting { get; set; } = "Welcome to Avalonia!";

    [ObservableProperty]

    public partial Media? SelectedMedia {get; set;}

    [ObservableProperty]

    public partial string? SelectionMessage {get; set;} = "None";

    partial void OnSelectedMediaChanged(Media? value)
    {
        SelectionMessage = value?.Name ?? "None";
    }
}
