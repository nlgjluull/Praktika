using SchoolEquipment12.AppData;
using SchoolEquipment12.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SchoolEquipment12
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Nav.MainFrame = MFrame;
        }

        private void EmployeesButton_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new EmployersPage());
        }

        private void UsersButton_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new UsersPage());
        }

        private void InventoryButton_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new InventoryPage());
        }

        private void CategoriesButton_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new CategoriesPage());
        }

        private void SuppliersButton_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new SuppliersPage());
        }

        private void ManufacturersButton_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new ManufacturersPage());
        }

        private void LocationsButton_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new LocationsPage());
        }

        private void OfficeButton_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new OfficePage());
        }

        private void MaintenanceLogButton_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new MaintenanceLogPage());
        }

        private void TypesButton_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new TypesPage1());
        }
    }
}
