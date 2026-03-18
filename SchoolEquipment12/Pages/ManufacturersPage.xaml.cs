using SchoolEquipment12.AppData;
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
using System.Data.Entity;

namespace SchoolEquipment12.Pages
{
    /// <summary>
    /// Логика взаимодействия для ManufacturersPage.xaml
    /// </summary>
    public partial class ManufacturersPage : Page
    {
        private readonly SchoolEquipmentEntities _context = new SchoolEquipmentEntities();

        public ManufacturersPage()
        {
            InitializeComponent();
            _context.Manufacturers.Load();
            ManufacturersGrid.ItemsSource = _context.Manufacturers.Local.ToBindingList();
            ApplyPermissions();
        }

        private void ApplyPermissions()
        {
            if (UserContext.IsGuest || UserContext.IsTeacher)
            {
                ManufacturersGrid.IsReadOnly = true;
                ManufacturersGrid.CanUserAddRows = false;
                ManufacturersGrid.CanUserDeleteRows = false;

                AddButton.IsEnabled = false;
                EditButton.IsEnabled = false;
                SaveButton.IsEnabled = false;
                DeleteButton.IsEnabled = false;
                return;
            }

            if (UserContext.IsZavhoz)
            {
                ManufacturersGrid.IsReadOnly = false;
                ManufacturersGrid.CanUserAddRows = true;
                ManufacturersGrid.CanUserDeleteRows = false;

                AddButton.IsEnabled = true;
                EditButton.IsEnabled = true;
                SaveButton.IsEnabled = true;
                DeleteButton.IsEnabled = false;
            }
        }

        private void ManufacturersGrid_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            DataGridHeaderLocalizer.Localize(e);
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var item = new Manufacturers();
            _context.Manufacturers.Add(item);
            ManufacturersGrid.Items.Refresh();
            ManufacturersGrid.SelectedItem = item;
            ManufacturersGrid.ScrollIntoView(item);
            ManufacturersGrid.BeginEdit();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (ManufacturersGrid.SelectedItem != null)
            {
                ManufacturersGrid.BeginEdit();
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var item = ManufacturersGrid.SelectedItem as Manufacturers;
            if (item == null)
                return;

            var result = MessageBox.Show("Удалить выбранную запись?", "Подтверждение",
                                         MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes)
                return;

            _context.Manufacturers.Remove(item);
            try
            {
                _context.SaveChanges();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                var msg = string.Join("\n",
                    ex.EntityValidationErrors
                      .SelectMany(ev => ev.ValidationErrors)
                      .Select(err => $"{err.PropertyName}: {err.ErrorMessage}"));

                MessageBox.Show("Ошибка удаления:\n" + msg,
                                "Ошибка валидации",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }

        private void ManufacturersGrid_RowEditEnding(object sender, DataGridRowEditEndingEventArgs e)
        {
            if (e.EditAction == DataGridEditAction.Commit)
            {
                try
                {
                    _context.SaveChanges();
                }
                catch (System.Data.Entity.Validation.DbEntityValidationException ex)
                {
                    var msg = string.Join("\n",
                        ex.EntityValidationErrors
                          .SelectMany(ev => ev.ValidationErrors)
                          .Select(err => $"{err.PropertyName}: {err.ErrorMessage}"));

                    MessageBox.Show("Ошибка сохранения:\n" + msg,
                                    "Ошибка валидации",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error);
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _context.SaveChanges();
                ManufacturersGrid.Items.Refresh();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                var msg = string.Join("\n",
                    ex.EntityValidationErrors
                      .SelectMany(ev => ev.ValidationErrors)
                      .Select(err => $"{err.PropertyName}: {err.ErrorMessage}"));

                MessageBox.Show("Ошибка сохранения:\n" + msg,
                                "Ошибка валидации",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (Nav.MainFrame != null && Nav.MainFrame.CanGoBack)
            {
                Nav.MainFrame.GoBack();
            }
        }
    }
}
