using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WpfApp.Model
{
    /// Класс должность сотрудника
    public class Role : INotifyPropertyChanged
    {
        /// Код должности
        public int Id { get; set; }

        /// Наименование должности
        private string nameRole = string.Empty;

        public string NameRole
        {
            get { return nameRole; }
            set
            {
                nameRole = value;
                OnPropertyChanged("NameRole");
            }
        }

        public Role() { }

        public Role(int id, string nameRole)
        {
            this.Id = id;
            this.NameRole = nameRole;
        }

        /// Метод поверхностного копирования
        public Role ShallowCopy()
        {
            return (Role)this.MemberwiseClone();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
