using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using Excalibur.Models;
using Excalibur.Icons;

namespace Excalibur.UI.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly Library library = new();
    private IReadOnlyList<Media> medias = [];

    public Library Library => library;

    public IReadOnlyList<Media> Medias
    {
        get => medias;
        private set => SetProperty(ref medias, value);
    }

    public bool HasMedia => Medias.Count > 0;
    public bool HasNoMedia => !HasMedia;

    public Dictionary<string, string> configs = new();
    public Theme Themes = new();
    private string[] themePallete = [];
    public string[] ThemePallete
    {
        get => themePallete;
        private set => SetProperty(ref themePallete, value);
    }

    public Dictionary<string, string> Icons {get;} = new()
    {
        ["Library"] = Excalibur.Icons.Icons.LibraryIcon,
        ["InProgress"] = Excalibur.Icons.Icons.InProgress,
        ["Collections"] = Excalibur.Icons.Icons.Collections,
        ["Options"] = Excalibur.Icons.Icons.Options
    };
   

    public MainViewModel()
    {
        RefreshMedias();
        configs = library.GetConfig();
        ThemePallete = Themes.GetPallete(configs["CurrentTheme"]);
    }

    public void RefreshMedias()
    {
        Medias = library.AllMedias();
        OnPropertyChanged(nameof(Medias));
        OnPropertyChanged(nameof(HasMedia));
        OnPropertyChanged(nameof(HasNoMedia));
    }
}
