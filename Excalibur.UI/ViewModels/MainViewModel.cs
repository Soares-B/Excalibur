using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using Excalibur.Models;

namespace Excalibur.UI.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private Library library = new Library();
    public bool HasMedia {get; set;}
    public bool HasNoMedia {get; set;}
    public IReadOnlyList<Media> Medias {get; set;}

    public MainViewModel()
    {
        Medias = library.AllMedias();
        HasMedia = Medias.Count > 0;
        HasNoMedia = !HasMedia;
    }
}
