using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SoftwarePackageFLOWMODEL
{
    /// <summary>
    /// Логика взаимодействия для AdminMenu.xaml
    /// </summary>
    public partial class AdminMenu : Window
    {
        private void ShowMessage(string Message, string Title, string ButtonText)
        {
            MessageCreator MessageCreator = new MessageCreator();
            Window MessageWindow = MessageCreator.CreateMessageWindow(Message, Title, ButtonText);
            MessageWindow.ShowDialog();
        }


        InformationMethods InformationMethods = new InformationMethods();

        DatabaseService DatabaseService = new DatabaseService();

        public AdminMenu()
        {
            InitializeComponent();

            DataContext = new AdminMenuViewModel();

            UserTable.ItemsSource = DatabaseService.GetListOfUsers();

            MenuTitle.Text = InformationMethods.GetGreetingText();

            /* -- Установка хендлеров для корректного 
             * улова событий-нажатий -- */
            UserTable.AddHandler(System.Windows.Controls.DataGrid.KeyDownEvent,
            new KeyEventHandler(UsersTableKeyDown),
            handledEventsToo: true);

            /* -- Установка хендлеров для корректного 
             * улова событий-нажатий -- */           
        }

        private void AddNewUserClick(object sender, RoutedEventArgs e)
        {
            DatabaseService.AddNewUser();

            UserTable.ItemsSource = DatabaseService.GetListOfUsers();
        }

        private void ExportDataClick(object sender, RoutedEventArgs e)
        {

        }

        /// <summary>
        /// <para>Вспомогательный шаблонный метод для вызова при нажатии Delete (удаление данных)</para>
        /// </summary>
        public void DeleteItems<T>(DataGrid Table) where T : class, IEntityWithId
        {
            var SelectedItem = Table.SelectedItem as T;

            bool Result = false;

            QuestionDialog QuestionDialog = new QuestionDialog($"Вы действительно хотите удалить \nвыбранную информацию?",
                                                               "Подтверждение удаления");
            QuestionDialog.OnResult += R => Result = R;

            QuestionDialog.ShowDialog();

            if (Result)
            {
                MessageCreator MessageCreator = new MessageCreator();

                var Message = new Window();

                MessageCreator.Window = Message;

                DeletingRequests DeletingRequests = new DeletingRequests();

                T ItemToDelete = DeletingRequests.GetItemToDelete<T>(SelectedItem.id);

                DeletingRequests.DeleteItem(ItemToDelete);

                Message = MessageCreator.CreateMessageWindow("Информация была успешно удалена!", "Уведомление", "Хорошо!");

                Message.ShowDialog();

                Message.Closed += (s, e) => { Table.Items.Refresh(); };
            }

        }

        /// <summary>
        /// <para>Вспомогательный шаблонный метод для вызова при нажатии Control+S (сохранение данных)</para>
        /// </summary>
        public void SaveItems<T>(DataGrid Table) where T : class
        {
            ReceivingRequests ReceivingRequests = new ReceivingRequests();

            SavingRequests SavingRequests = new SavingRequests();

            MessageCreator MessageCreator = new MessageCreator();

            Window Message = new Window();

            MessageCreator.Window = Message;

            var DataGridItems = Table.Items.Cast<T>().ToList();

            var DataBaseItems = ReceivingRequests.GetAllItems<T>();

            var Items = new List<T>();

            for (int i = 0; i < DataGridItems.Count; i++)
            {
                if (DataGridItems[i] != DataBaseItems[i])
                {
                    Items.Add(DataGridItems[i]);
                }
            }
            var BadItems = new List<T>();

            var StringProperties = typeof(T).GetProperties()
                .Where(P => P.PropertyType == typeof(string));

            foreach (var Item in Items)
            {
                bool HasEmptyFields = StringProperties
                    .Any(Property => string.IsNullOrWhiteSpace((string)Property.GetValue(Item)));

                if (HasEmptyFields)
                {
                    BadItems.Add(Item);
                }
            }

            if (BadItems.Any())
            {
                string BadItemsIds = string.Join(" ", BadItems.Select(Item =>
                    Item.GetType().GetProperty("id")?.GetValue(Item)?.ToString() ?? "N/A"));

                Message = MessageCreator.CreateMessageWindow($"Проверьте корректность данных. Пустые поля у элементов с id: {BadItemsIds}",
                                                    "Предупреждение", "Сейчас исправим!");

                Message.ShowDialog();
            }
            else
            {
                foreach (var Item in Items)
                {
                    SavingRequests.SaveItem(Item);
                }

                Message = MessageCreator.CreateMessageWindow($"Данные успешно сохранены!",
                                                    "Успешное сохранение", "Супер!");

                Message.ShowDialog();
            }

            DataContext = new AdminMenuViewModel();
        }

        private void UsersTableKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.S && Keyboard.Modifiers == ModifierKeys.Control)
            {
                SaveItems<User>(UserTable);
            }

            else if (e.Key == Key.Delete)
            {
                DeleteItems<User>(UserTable);

                UserTable.ItemsSource = DatabaseService.GetListOfUsers();
            }
        }
    }

    public class AdminMenuViewModel : INotifyPropertyChanged
    {
        DatabaseService _DatabaseService = new DatabaseService();

        public ObservableCollection<string> Rights { get; } = new ObservableCollection<string>();

        public AdminMenuViewModel()
        {
            LoadData();
        }

        private void LoadData()
        {
            // Загрузка прав пользователей
            Rights.Clear();

            Rights.Add("Исследователь");
            Rights.Add("Администратор");
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
