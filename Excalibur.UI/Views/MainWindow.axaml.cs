using System.Collections.Generic;
using Avalonia.Controls;
using Excalibur.Models;
using Avalonia.Interactivity;
using Excalibur.UI.ViewModels;
using System;

namespace Excalibur.UI.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel vm;
    public Library library;

    public MainWindow()
    {
        InitializeComponent();
        vm = new MainViewModel();    
        DataContext = vm;        
        library = vm.library;
    }

    public void AddMediaWindow(object? sender, RoutedEventArgs e)
    {
        var add = new AddMediaWindow(library)
        {
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };
        add.MediaAdded += () => vm.RefreshMedias();     
        add.Show();
    }
}