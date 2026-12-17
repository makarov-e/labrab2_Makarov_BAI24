using WpfApp.Model;

namespace WpfApp.Helper
{
    /// Класс для поиска должности по Id (предикат)
    public class FindRole
    {
        int id;

        public FindRole(int id)
        {
            this.id = id;
        }

        public bool RolePredicate(Role role)
        {
            return role.Id == id;
        }
    }
}
