using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace SoftwarePackageFLOWMODEL
{
    /// <summary>
    /// Логика взаимодействия для AdminMenu.xaml
    /// </summary>
    public partial class AdminMenu : Window
    {
        InformationMethods InformationMethods = new InformationMethods();

        DatabaseService DatabaseService = new DatabaseService();

        public AdminMenu()
        {
            InitializeComponent();

            UsersTable.ItemsSource = DatabaseService.GetListOfUsers();

            MenuTitle.Text = InformationMethods.GetGreetingText();
        }
    }
}
