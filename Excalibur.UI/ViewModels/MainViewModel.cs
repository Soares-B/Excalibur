using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using Excalibur.Models;
using System.Diagnostics;
using System.Linq;

namespace Excalibur.UI.ViewModels;

public partial class MainViewModel : ObservableObject

{
    public readonly Library library = new();

    [ObservableProperty]
    private IReadOnlyList<Media> medias = new List<Media>();

    public MainViewModel()
    {
        RefreshMedias();
    }
    
    public void RefreshMedias()
    {
        Medias = library.AllMedias().ToList();
    }
}