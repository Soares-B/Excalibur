using Excalibur.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using Excalibur.Compositions;

namespace Excalibur.UI.ViewModels;

partial class MediaDetailsViewModel : ObservableObject
{
    [ObservableProperty]
    private string nameEdit = string.Empty;
    public MainViewModel MVM { get; private set; }
    public Media MediaInfos { get; private set; }
    public string DateTimeAdded { get; private set; }
    public string Category { get; private set; }
    public bool HasNoCover { get; private set; }
    public Cover Cover { get; private set; }

    public MediaDetailsViewModel(MainViewModel mvm, Media media)
    {
        MVM = mvm;
        MediaInfos = media;
        NameEdit = MediaInfos.Name;
        DateTimeAdded = MediaInfos.DateTimeAdded.ToString("dd/MM/yyyy");
        Category = MediaInfos.Category.ToString();
        HasNoCover = MediaInfos.HasNoCover;
        Cover = MediaInfos.Cover;
    }
}