using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using WpfApp.ViewModel;

namespace WpfApp.Model
{
    /// Класс отображения данных по сотруднику (Data Presentation Object)
    public class PersonDpo : INotifyPropertyChanged
    {
        /// Код сотрудника
        public int Id { get; set; }

        /// Должность сотрудника (строка)
        private string _roleName = string.Empty;

        public string RoleName
        {
            get { return _roleName; }
            set
            {
                _roleName = value;
                OnPropertyChanged("RoleName");
            }
        }

        /// Имя сотрудника
        private string firstName = string.Empty;

        public string FirstName
        {
            get { return firstName; }
            set
            {
                firstName = value;
                OnPropertyChanged("FirstName");
            }
        }

        /// Фамилия сотрудника
        private string lastName = string.Empty;

        public string LastName
        {
            get { return lastName; }
            set
            {
                lastName = value;
                OnPropertyChanged("LastName");
            }
        }

        /// Дата рождения сотрудника
        private string birthday = string.Empty;

        public string Birthday
        {
            get { return birthday; }
            set
            {
                birthday = value;
                OnPropertyChanged("Birthday");
            }
        }

        public PersonDpo() { }

        public PersonDpo(int id, string roleName, string firstName, string lastName, string birthday)
        {
            this.Id = id;
            this.RoleName = roleName;
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Birthday = birthday;
        }

        /// Метод поверхностного копирования
        public PersonDpo ShallowCopy()
        {
            return (PersonDpo)this.MemberwiseClone();
        }

        /// Копирование данных из класса Person
        public PersonDpo CopyFromPerson(Person person, IEnumerable<Role> roles)
        {
            Id = person.Id;
            // Например, у Сидорова RoleId равен 3. Ищем Role с Id = 3 и выводим «Менеджер».
            RoleName = roles.FirstOrDefault(r => r.Id == person.RoleId)?.NameRole ?? "Не задано";
            FirstName = person.FirstName;
            LastName = person.LastName;
            Birthday = person.Birthday;
            return this;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            // Привязка WPF получает имя изменённого свойства и перечитывает его значение для отображения.
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
