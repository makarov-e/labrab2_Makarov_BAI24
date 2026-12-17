using System;

namespace WpfApp.Model
{
    /// Класс сотрудника
    public class Person
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Birthday { get; set; } = string.Empty;

        public Person() { }

        public Person(int id, int roleId, string firstName, string lastName, string birthday)
        {
            this.Id = id;
            this.RoleId = roleId;
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Birthday = birthday;
        }

        /// Копирование данных из класса PersonDpo
        public Person CopyFromPersonDPO(PersonDpo personDpo)
        {
            this.Id = personDpo.Id;
            this.FirstName = personDpo.FirstName;
            this.LastName = personDpo.LastName;
            this.Birthday = personDpo.Birthday;
            // RoleId сохраняется отдельно
            return this;
        }
    }
}
