using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PracticeWork_10.ViewModels; // <-- Додали цей рядок і сюди

namespace PracticeWork_10
{
    public sealed partial class MainWindow : Window
    {
        // Підтягуємо нашу ViewModel з App
        public MainViewModel ViewModel => App.ViewModel;

        public MainWindow()
        {
            this.InitializeComponent();
        }

        // Обробка кліку по кнопці збереження
        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            await ViewModel.SaveNewPlant();
        }
    }
}