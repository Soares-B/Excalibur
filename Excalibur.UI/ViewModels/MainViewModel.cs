using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using Excalibur.Models;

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

    public Theme Themes = new Theme();

    public MainViewModel()
    {
        RefreshMedias();
    }

    public void RefreshMedias()
    {
        Medias = library.AllMedias();
        OnPropertyChanged(nameof(Medias));
        OnPropertyChanged(nameof(HasMedia));
        OnPropertyChanged(nameof(HasNoMedia));
    }
}
