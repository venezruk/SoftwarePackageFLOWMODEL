namespace SoftwarePackageFLOWMODEL
{
    

    class DatabaseService
    {
        private readonly ApplicationContext _Database = new ApplicationContext();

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
