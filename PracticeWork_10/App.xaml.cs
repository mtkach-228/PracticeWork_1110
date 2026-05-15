using Microsoft.UI.Xaml;
using PracticeWork_10.ViewModels;

namespace PracticeWork_10
{
    public partial class App : Application
    {
        public static MainViewModel ViewModel { get; } = new MainViewModel();

        public App()
        {
            this.InitializeComponent();
        }

        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            m_window = new MainWindow();
            m_window.Activate();
        }

        private Window m_window;
    }
}