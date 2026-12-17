using System.IO;
using Newtonsoft.Json;
using System.Windows;
using WpfApp.Helper;
using WpfApp.View;

namespace WpfApp.ViewModel
{
    /// ViewModel главного окна (команды открытия окон)
    public class MainWindowViewModel
    {
        /// Команда открытия окна "Сотрудники"
       
        private RelayCommand? openEmployee;

        public RelayCommand OpenEmployee
        {
            get
            {
                return openEmployee ?? (openEmployee = new RelayCommand(obj =>
                {
                    try
                    {
                        WindowEmployee wnEmployee = new WindowEmployee { Title = "Сотрудники" };
                        wnEmployee.ShowDialog();
                    }
                    catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException)
                    {
                        MessageBox.Show("Ошибка чтения данных\n" + e.Message);
                    }
                }));
            }
        }

        
        /// Команда открытия окна "Должности"
        
        private RelayCommand? openRole;

        public RelayCommand OpenRole
        {
            get
            {
                return openRole ?? (openRole = new RelayCommand(obj =>
                {
                    try
                    {
                        WindowRole wnRole = new WindowRole { Title = "Должности" };
                        wnRole.ShowDialog();
                    }
                    catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException)
                    {
                        MessageBox.Show("Ошибка чтения данных\n" + e.Message);
                    }
                }));
            }
        }

        
        /// Команда выхода из приложения
        
        private RelayCommand? exitApp;

        public RelayCommand ExitApp
        {
            get
            {
                return exitApp ?? (exitApp = new RelayCommand(obj =>
                {
                    Application.Current.Shutdown();
                }));
            }
        }
    }
}
