using System.Windows;
using WpfApp.ViewModel;

namespace WpfApp
{
    /// Логика взаимодействия для MainWindow.xaml
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel();
        }
    }
}