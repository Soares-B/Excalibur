using System.Collections.Generic;
using Excalibur.Models;

namespace Excalibur.UI.ViewModels;

public partial class MainViewModel
{
    public readonly Library library = new();

    public IReadOnlyList<Media> Medias => library.AllMedias();

}