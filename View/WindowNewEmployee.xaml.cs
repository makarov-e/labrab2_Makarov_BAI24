using System.Globalization;
using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;
using WpfApp.Model;
using WpfApp.ViewModel;

namespace WpfApp.View
{
    
    /// Логика взаимодействия для WindowNewEmployee.xaml
   
    public partial class WindowNewEmployee : Window
    {
        public WindowNewEmployee()
        {
            InitializeComponent();

            // Заполняем ComboBox списком должностей
            RoleViewModel vmRole = new RoleViewModel();
            CbRole.ItemsSource = vmRole.ListRole;
            CbRole.SelectedIndex = 0;
        }

        private void ShowCalendar(object sender, KeyboardFocusChangedEventArgs e)
        {
            var person = (PersonDpo)DataContext;
            // Birthday хранится строкой, а календарю нужен DateTime. Разбираем день, месяц и год по заданному формату.
            if (DateTime.TryParseExact(person.Birthday, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var birthday))
                ClBirthday.SelectedDate = birthday;

            ClBirthday.Visibility = Visibility.Visible;
            tbBirthday.Visibility = Visibility.Hidden;
            ClBirthday.Focus();
            ClBirthday.IsDropDownOpen = true;
        }

        private void BirthdayChanged(object sender, SelectionChangedEventArgs e)
        {
            // Выбранный день возвращаем в объект формы строкой. В JSON дата попадёт после подтверждения.
            if (ClBirthday.SelectedDate is DateTime birthday)
                ((PersonDpo)DataContext).Birthday = birthday.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
        }

        private void HideCalendar(object sender, RoutedEventArgs e)
        {
            tbBirthday.Visibility = Visibility.Visible;
            ClBirthday.Visibility = Visibility.Hidden;
        }

        private void CalendarLostFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (ClBirthday.IsVisible && !ClBirthday.IsKeyboardFocusWithin && !ClBirthday.IsDropDownOpen)
                HideCalendar(sender, e);
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (CbRole.SelectedItem == null)
            {
                MessageBox.Show("Выберите должность сотрудника.");
                return;
            }
            // ShowDialog вернёт true. Вызвавшая окно команда сможет записать изменения в JSON.
            DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}

