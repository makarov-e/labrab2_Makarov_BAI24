using WpfApp.Model;

namespace WpfApp.Helper
{
    /// Класс для поиска сотрудника по Id (предикат)
    public class FindPerson
    {
        int id;

        public FindPerson(int id)
        {
            this.id = id;
        }

        public bool PersonPredicate(Person person)
        {
            return person.Id == id;
        }
    }
}
