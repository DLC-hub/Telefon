using PhoneBookApp.ViewModels;
using System.Windows;
using System.Windows.Input; // Добавлена ссылка

namespace PhoneBookApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent(); // Теперь должен распознаваться
            DataContext = new MainViewModel(); // Теперь DataContext доступен
        }
    }
}



