    using Excalibur.UI.Views;
    using Excalibur.UI.ViewModels;
    using Excalibur.Models;
    using Avalonia.Controls;
    using Avalonia.Interactivity;

    namespace Excalibur.UI.Controls;

    public partial class MediaDetails : UserControl
    {

        MainWindow mainWindow;
        MainViewModel mvm;
        MediaDetailsViewModel mdvm;

        public MediaDetails()
        {
            InitializeComponent();        

            AttachedToVisualTree += (_, _) =>
            {
                mainWindow = TopLevel.GetTopLevel(this) as MainWindow;
                mvm = mainWindow?.DataContext as MainViewModel;

                if(mvm != null)
                {
                    mvm.OpenDetails += OnOpenDetails;
                    mdvm = new MediaDetailsViewModel(mvm, (Media)DataContext);
                    DataContext = mdvm;
                }                
            };
        
        }

        private void OnOpenDetails()
        {
            ShadowBG.Classes.Clear();
            MainContent.Classes.Clear();
            ShadowBG.Classes.Add("Start");
            MainContent.Classes.Add("Start");
        }

        public void Close(object? sender, RoutedEventArgs e)
        {        
            mvm.MediaDetailsClose();
        }
    }