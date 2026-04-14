using System.Windows;

namespace SoftwarePackageFLOWMODEL
{
    /// <summary>
    /// Интерактивная логика для AuthorisationWindow.xaml
    /// </summary>
    public partial class AuthorisationWindow : Window
    {
        DatabaseService _DatabaseService = new DatabaseService();

        MessageCreator _MessageCreator = new MessageCreator();

        public AuthorisationWindow()
        {
            InitializeComponent();
        }

        private void ShowMessage(string Message, string Title, string ButtonText)
        {
            MessageCreator MessageCreator = new MessageCreator();
            Window MessageWindow = MessageCreator.CreateMessageWindow(Message, Title, ButtonText);
            MessageWindow.ShowDialog();
        }

        private void LoginButtonClick(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(UserNameTextBox.Text) || string.IsNullOrEmpty(UserPasswordBox.Password))
            {
                return;
            }
            else if (!_DatabaseService.IsUserExist(UserNameTextBox.Text) || !_DatabaseService.IsPasswordCorrect(UserNameTextBox.Text, UserPasswordBox.Password))
            {
                ShowMessage($"Неверный логин или пароль :(", "Ошибка авторизации", "Очень жаль!");
                return;    
            }
            else
            {
                var UserStatus = _DatabaseService.GetUser(UserNameTextBox.Text).Rights;

                ShowMessage($"Вход выполнен успешно :)\nДолжность: {UserStatus}", "Успешная авторизация", "Ура!");              
                switch(UserStatus)
                {
                    case "Администратор":
                        Information.SetName(UserNameTextBox.Text);
                        AdminMenu AdminMenu = new AdminMenu();
                        AdminMenu.Show();                      
                        this.Close();
                        break;
                    case "Исследователь":
                        this.Close();
                        break;
                }
            }
        }
    }
}