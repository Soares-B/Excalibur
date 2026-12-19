using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using Excalibur.Models;
using System.Linq;
using Excalibur.UI.Config;
using Avalonia.Styling;
using Excalibur.UI.Themes;

namespace Excalibur.UI.ViewModels;

public partial class MainViewModel : ObservableObject

{
    public readonly Library library = new();
    public Icons Icons {get;} = new();

    [ObservableProperty]
    private IReadOnlyList<Media> medias = new List<Media>();

    public List<KeyValuePair<string, ThemeVariant>> Themes { get; } = ThemeVariants.Themes.ToList();

    public Dictionary<string, string> Configs = new();

    public Dictionary<string, bool> SortTypes { get; } = new();

    [ObservableProperty]
    private string queryMedia = "";

    [ObservableProperty]
    private string currentSort = "Name_Ascending";

    public MainViewModel()
    {
        Configs = library.GetConfig();
        CurrentSort = Configs["CurrentSort"];

        RefreshMedias();
    }

    public void RefreshMedias()
    {
        Medias = library.RefreshMedias().ToList();
    }

    partial void OnQueryMediaChanged(string value)
    {
        Medias = library.QuerySearch(value);
    }

    public void SetSort(string sort)
    {
        library.ConfigChange("SortSelected", sort);
        CurrentSort = sort;
    }
}