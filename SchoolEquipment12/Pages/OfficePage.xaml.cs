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
    /// Логика взаимодействия для OfficePage.xaml
    /// </summary>
    public partial class OfficePage : Page
    {
        private readonly SchoolEquipmentEntities _context = new SchoolEquipmentEntities();

        public OfficePage()
        {
            InitializeComponent();
            _context.Office.Load();
            OfficeGrid.ItemsSource = _context.Office.Local.ToBindingList();
            ApplyPermissions();
        }

        private void ApplyPermissions()
        {
            if (UserContext.IsGuest || UserContext.IsTeacher)
            {
                OfficeGrid.IsReadOnly = true;
                OfficeGrid.CanUserAddRows = false;
                OfficeGrid.CanUserDeleteRows = false;

                AddButton.IsEnabled = false;
                EditButton.IsEnabled = false;
                SaveButton.IsEnabled = false;
                DeleteButton.IsEnabled = false;
                return;
            }

            if (UserContext.IsZavhoz)
            {
                OfficeGrid.IsReadOnly = false;
                OfficeGrid.CanUserAddRows = true;
                OfficeGrid.CanUserDeleteRows = false;

                AddButton.IsEnabled = true;
                EditButton.IsEnabled = true;
                SaveButton.IsEnabled = true;
                DeleteButton.IsEnabled = false;
            }
        }

        private void OfficeGrid_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            DataGridHeaderLocalizer.Localize(e);
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var item = new Office();
            _context.Office.Add(item);
            OfficeGrid.Items.Refresh();
            OfficeGrid.SelectedItem = item;
            OfficeGrid.ScrollIntoView(item);
            OfficeGrid.BeginEdit();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (OfficeGrid.SelectedItem != null)
            {
                OfficeGrid.BeginEdit();
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var item = OfficeGrid.SelectedItem as Office;
            if (item == null)
                return;

            var result = MessageBox.Show("Удалить выбранную запись?", "Подтверждение",
                                         MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes)
                return;

            _context.Office.Remove(item);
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

        private void OfficeGrid_RowEditEnding(object sender, DataGridRowEditEndingEventArgs e)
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
                OfficeGrid.Items.Refresh();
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
