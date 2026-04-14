using System.Windows.Controls;

namespace SoftwarePackageFLOWMODEL
{
    /// <summary>
    /// <para> Класс, предназначенный для выполнения запросов на вытягивание данных из базы данных. (геттеры)</para>
    /// <para> Пример: Метод GetItemById - получение предмета по его id</para>
    /// </summary>
    public class ReceivingRequests
    {
        private readonly ApplicationContext _DataBase = new ApplicationContext();

        public User GetUserByName(string Name)
        {
            foreach (var User in _DataBase.User)
            {
                if (User.Name == Name)
                {
                    return User;
                }
            }
            return new User();
        }

        public T GetItemById<T>(int Id) where T : class, IEntityWithId
        {
            T NullItem = null;
            foreach (var Item in _DataBase.Set<T>())
            {
                if (Item.id == Id) return Item;
            }

            return NullItem;
        }

        public List<T> GetAllItems<T>() where T : class
        {
            List<T> Items = new List<T>();

            foreach (var Item in _DataBase.Set<T>())
            {
                if (!Items.Contains(Item))
                {
                    Items.Add(Item);
                }
            }

            return Items;
        }
    }

    public class SavingRequests
    {
        private readonly ApplicationContext _Database = new ApplicationContext();

        public void SaveItem<T>(T Item) where T : class
        {
            _Database.Set<T>().Update(Item);

            _Database.SaveChanges();
        }
    }

    class DeletingRequests
    {
        private readonly ApplicationContext _Database = new ApplicationContext();

        public T GetItemToDelete<T>(int SelectedRowNumber) where T : class, IEntityWithId => _Database.Set<T>().FirstOrDefault(S => S.id == SelectedRowNumber);

        public void DeleteItem<T>(T Item) where T : class
        {

            _Database.Set<T>().Remove(Item);
            _Database.SaveChanges();
        }
    }

    class DatabaseService
    {
        private readonly ApplicationContext _Database = new ApplicationContext();

        public void UpdateObjects<T>(List<T> List) where T : new()
        {
            foreach (var Item in List)
            {
                _Database.Update(Item);
            }

            _Database.SaveChanges();
        }

        public void AddNewUser()
        {
            var User = new User()
            {

            };

            _Database.Add(User);
            _Database.SaveChanges();
        }

        public List<User> GetListOfUsers()
        {
            List<User> Users = new List<User>();

            foreach (var User in _Database.User)
            {
                Users.Add(User);
            }

            return Users;
        }


        public User GetUser(string UserName)
        {
            foreach (var User in _Database.User)
            {
                if (User.Name == UserName) return User;
            }

            return null;
        }

        public bool IsUserExist(string UserName)
        {
            foreach (var User in _Database.User)
            {
                if (User.Name == UserName) return true;
            }

            return false;
        }

        public bool IsPasswordCorrect(string UserName, string Password)
        {
            User CurrentUser = GetUser(UserName);

            if (CurrentUser == null) return false;

            if (CurrentUser.Password == Password) return true;

            return false;
        }
    }


}
