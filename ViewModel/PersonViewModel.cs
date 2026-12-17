using System.IO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using WpfApp.Helper;
using WpfApp.Model;
using WpfApp.View;

namespace WpfApp.ViewModel
{
    
    /// ViewModel для сотрудников
    
    public class PersonViewModel : INotifyPropertyChanged
    {
        private PersonDpo? selectedPersonDpo;

        
        /// Выделенные в списке данные по сотруднику
        
        public PersonDpo? SelectedPersonDpo
        {
            get { return selectedPersonDpo; }
            set
            {
                selectedPersonDpo = value;
                OnPropertyChanged("SelectedPersonDpo");
            }
        }

        
        /// Коллекция данных по сотрудникам (сырые данные)
        
        public ObservableCollection<Person> ListPerson { get; set; } = new ObservableCollection<Person>();

        
        /// Коллекция данных по сотрудникам (для отображения, с наименованием должности)
        
        public ObservableCollection<PersonDpo> ListPersonDpo { get; set; } = new ObservableCollection<PersonDpo>();

        // Рабочая копия JSON лежит в DataModels рядом с запущенной программой.
        private readonly string path = Path.Combine(AppContext.BaseDirectory, "DataModels", "PersonData.json");
        private string _jsonPersons = string.Empty;
        public string Error { get; private set; } = string.Empty;

        public PersonViewModel()
        {
            // Сначала получаем модели с RoleId, затем готовим строки таблицы с названием должности.
            ListPerson = LoadPerson();
            ListPersonDpo = GetListPersonDpo();
        }

        public ObservableCollection<Person> LoadPerson()
        {
            // ReadAllText возвращает текст файла. Десериализация создаёт объект Person для каждой записи массива.
            _jsonPersons = File.ReadAllText(path);
            return JsonConvert.DeserializeObject<ObservableCollection<Person>>(_jsonPersons)
                ?? throw new JsonSerializationException("Нет коллекции в файле " + path);
        }

        private bool SaveChanges(ObservableCollection<Person> listPerson)
        {
            string temporaryPath = path + "." + Guid.NewGuid() + ".tmp";
            try
            {
                // Сериализация превращает весь список в JSON. Indented добавляет отступы для чтения файла вручную.
                string json = JsonConvert.SerializeObject(listPerson, Formatting.Indented);
                using (StreamWriter writer = File.CreateText(temporaryPath))
                {
                    writer.Write(json);
                }
                // Здесь using уже закрыл поток. Полностью записанный временный файл заменяет рабочий.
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

        
        /// Формирование коллекции PersonDpo из ListPerson
        
        public ObservableCollection<PersonDpo> GetListPersonDpo()
        {
            // Загружаем справочник один раз и используем его для всех сотрудников в цикле.
            var roles = new RoleViewModel().ListRole;
            ListPersonDpo.Clear();
            foreach (var person in ListPerson)
            {
                PersonDpo p = new PersonDpo();
                p = p.CopyFromPerson(person, roles);
                ListPersonDpo.Add(p);
            }
            return ListPersonDpo;
        }

        
        /// Нахождение максимального Id в коллекции
        
        public int MaxId()
        {
            int max = 0;
            foreach (var r in this.ListPerson)
            {
                if (max < r.Id) max = r.Id;
            }
            return max;
        }

        #region AddPerson
        private RelayCommand? addPerson;

        /// Команда добавления нового сотрудника
        public RelayCommand AddPerson
        {
            get
            {
                return addPerson ?? (addPerson = new RelayCommand(obj =>
                {
                    WindowNewEmployee wnPerson = new WindowNewEmployee { Title = "Новый сотрудник" };
                    // После удаления в кодах могут быть пропуски. Максимальный Id плюс один даёт свободный код.
                    int maxIdPerson = MaxId() + 1;
                    PersonDpo per = new PersonDpo { Id = maxIdPerson, Birthday = DateTime.Today.ToString("dd.MM.yyyy") };
                    wnPerson.DataContext = per;
                    if (wnPerson.ShowDialog() == true)
                    {
                        if (wnPerson.CbRole.SelectedItem is not Role r) return;
                        per.RoleName = r.NameRole;

                        // Добавление нового сотрудника в коллекцию ListPerson
                        Person p = new Person
                        {
                            Id = per.Id,
                            RoleId = r.Id,
                            FirstName = per.FirstName,
                            LastName = per.LastName,
                            Birthday = per.Birthday
                        };
                        // Пробуем сохранить список с новым сотрудником. Строка появится в таблице только при успехе.
                        var changes = new ObservableCollection<Person>(ListPerson) { p };
                        if (SaveChanges(changes))
                        {
                            ListPerson.Add(p);
                            ListPersonDpo.Add(per);
                            SelectedPersonDpo = per;
                        }
                    }
                }, (obj) => true));
            }
        }
        #endregion

        #region EditPerson
        private RelayCommand? editPerson;

       
        /// Команда редактирования данных по сотруднику
        public RelayCommand EditPerson
        {
            get
            {
                return editPerson ?? (editPerson = new RelayCommand(obj =>
                {
                    WindowNewEmployee wnPerson = new WindowNewEmployee { Title = "Редактирование данных сотрудника" };
                    if (SelectedPersonDpo is not PersonDpo personDpo) return;
                    // Поля формы меняют копию. При отмене правки исходная строка сохраняет прежние значения.
                    PersonDpo tempPerson = personDpo.ShallowCopy();
                    wnPerson.DataContext = tempPerson;
                    // По Id сотрудника находим запись для файла. По её RoleId заранее выбираем должность в форме.
                    Person original = ListPerson.First(p => p.Id == personDpo.Id);
                    wnPerson.CbRole.SelectedValue = original.RoleId;

                    if (wnPerson.ShowDialog() == true)
                    {
                        if (wnPerson.CbRole.SelectedItem is not Role r) return;
                        tempPerson.RoleName = r.NameRole;
                        Person updated = new Person().CopyFromPersonDPO(tempPerson);
                        // В таблице показываем r.NameRole, а в JSON сохраняем r.Id для связи со справочником.
                        updated.RoleId = r.Id;
                        var changes = new ObservableCollection<Person>(ListPerson);
                        int index = changes.IndexOf(original);
                        changes[index] = updated;
                        if (SaveChanges(changes))
                        {
                            ListPerson[index] = updated;
                            ListPersonDpo[ListPersonDpo.IndexOf(personDpo)] = tempPerson;
                            SelectedPersonDpo = tempPerson;
                        }
                    }
                }, (obj) => SelectedPersonDpo != null && ListPersonDpo.Count > 0));
            }
        }
        #endregion

        #region DeletePerson
        private RelayCommand? deletePerson;

        /// Команда удаления данных по сотруднику
        public RelayCommand DeletePerson
        {
            get
            {
                return deletePerson ?? (deletePerson = new RelayCommand(obj =>
                {
                    if (SelectedPersonDpo is not PersonDpo person) return;
                    MessageBoxResult result = MessageBox.Show(
                        "Удалить данные по сотруднику:\n" + person.LastName + " " + person.FirstName,
                        "Предупреждение",
                        MessageBoxButton.OKCancel,
                        MessageBoxImage.Warning);
                    if (result == MessageBoxResult.OK)
                    {
                        Person original = ListPerson.First(p => p.Id == person.Id);
                        var changes = new ObservableCollection<Person>(ListPerson);
                        // Готовим список без выбранного сотрудника. Обе коллекции окна обновим после записи файла.
                        changes.Remove(original);
                        if (SaveChanges(changes))
                        {
                            ListPerson.Remove(original);
                            ListPersonDpo.Remove(person);
                        }
                    }
                }, (obj) => SelectedPersonDpo != null && ListPersonDpo.Count > 0));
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
