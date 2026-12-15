using System.Collections.Generic;
using Avalonia.Controls;
using Excalibur.Models;

namespace Excalibur.UI;

public partial class MainWindow : Window
{
    private readonly Library library = new Library();

    public IReadOnlyList<Media> Medias => library.AllMedias();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;
    }
}