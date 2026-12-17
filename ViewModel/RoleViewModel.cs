using System.IO;
using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using WpfApp.Helper;
using WpfApp.Model;
using WpfApp.View;

namespace WpfApp.ViewModel
{
    /// ViewModel для должностей
    public class RoleViewModel : INotifyPropertyChanged
    {
        
        /// Выбранная в списке должность
        
        private Role? selectedRole;

        public Role? SelectedRole
        {
            get { return selectedRole; }
            set
            {
                selectedRole = value;
                OnPropertyChanged("SelectedRole");
            }
        }

        
        /// Коллекция должностей сотрудников
        
        public ObservableCollection<Role> ListRole { get; set; } = new ObservableCollection<Role>();

        private readonly string path = Path.Combine(AppContext.BaseDirectory, "DataModels", "RoleData.json");
        private string _jsonRoles = string.Empty;
        public string Error { get; private set; } = string.Empty;

        public RoleViewModel()
        {
            ListRole = LoadRole();
        }

        public ObservableCollection<Role> LoadRole()
        {
            // Каждая запись RoleData.json становится объектом Role с кодом Id и названием NameRole.
            _jsonRoles = File.ReadAllText(path);
            return JsonConvert.DeserializeObject<ObservableCollection<Role>>(_jsonRoles)
                ?? throw new JsonSerializationException("Нет коллекции в файле " + path);
        }

        private bool SaveChanges(ObservableCollection<Role> listRole)
        {
            string temporaryPath = path + "." + Guid.NewGuid() + ".tmp";
            try
            {
                string json = JsonConvert.SerializeObject(listRole, Formatting.Indented);
                using (StreamWriter writer = File.CreateText(temporaryPath))
                {
                    writer.Write(json);
                }
                File.Move(temporaryPath, path, true);
                Error = string.Empty;
                return true;
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException)
            {
                Error = "Ошибка записи JSON-файла\n" + e.Message;
                MessageBox.Show(Error, "Ошибка сохранения");
                return false;
            }
        }

        
        /// Нахождение максимального Id в коллекции
       
        public int MaxId()
        {
            int max = 0;
            foreach (var r in this.ListRole)
            {
                if (max < r.Id) max = r.Id;
            }
            return max;
        }

        #region AddRole
        private RelayCommand? addRole;

        
        /// Команда добавления новой должности
        
        public RelayCommand AddRole
        {
            get
            {
                return addRole ?? (addRole = new RelayCommand(obj =>
                {
                    WindowNewRole wnRole = new WindowNewRole { Title = "Новая должность" };
                    int maxIdRole = MaxId() + 1;
                    Role role = new Role { Id = maxIdRole };
                    wnRole.DataContext = role;
                    if (wnRole.ShowDialog() == true)
                    {
                        var changes = new ObservableCollection<Role>(ListRole) { role };
                        if (SaveChanges(changes))
                        {
                            ListRole.Add(role);
                            SelectedRole = role;
                        }
                    }
                }));
            }
        }
        #endregion

        #region EditRole
        private RelayCommand? editRole;

        
        /// Команда редактирования должности
        
        public RelayCommand EditRole
        {
            get
            {
                return editRole ?? (editRole = new RelayCommand(obj =>
                {
                    WindowNewRole wnRole = new WindowNewRole { Title = "Редактирование должности" };
                    if (SelectedRole is not Role role) return;
                    Role tempRole = role.ShallowCopy();
                    wnRole.DataContext = tempRole;
                    if (wnRole.ShowDialog() == true)
                    {
                        var changes = new ObservableCollection<Role>(ListRole);
                        // При переименовании код должности сохраняется. При следующей загрузке сотрудники получат новое название.
                        changes[changes.IndexOf(role)] = tempRole;
                        if (SaveChanges(changes))
                            role.NameRole = tempRole.NameRole;
                    }
                }, (obj) => SelectedRole != null && ListRole.Count > 0));
            }
        }
        #endregion

        #region DeleteRole
        private RelayCommand? deleteRole;

        
        /// Команда удаления должности
        
        public RelayCommand DeleteRole
        {
            get
            {
                return deleteRole ?? (deleteRole = new RelayCommand(obj =>
                {
                    if (SelectedRole is not Role role) return;
                    MessageBoxResult result = MessageBox.Show(
                        "Удалить данные по должности: " + role.NameRole,
                        "Предупреждение",
                        MessageBoxButton.OKCancel,
                        MessageBoxImage.Warning);
                    if (result == MessageBoxResult.OK)
                    {
                        var employees = new PersonViewModel();
                        // Any ищет хотя бы одного сотрудника с этим RoleId. Так у сотрудника не останется ссылки на удалённую должность.
                        if (employees.ListPerson.Any(p => p.RoleId == role.Id))
                        {
                            MessageBox.Show("Сначала выберите другую должность у сотрудников с этой должностью.");
                            return;
                        }
                        var changes = new ObservableCollection<Role>(ListRole);
                        changes.Remove(role);
                        if (SaveChanges(changes))
                            ListRole.Remove(role);
                    }
                }, (obj) => SelectedRole != null && ListRole.Count > 0));
            }
        }
        #endregion

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
