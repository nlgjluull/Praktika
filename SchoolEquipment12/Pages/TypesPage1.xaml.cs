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
    /// Логика взаимодействия для TypesPage1.xaml
    /// </summary>
    public partial class TypesPage1 : Page
    {
        private readonly SchoolEquipmentEntities _context = new SchoolEquipmentEntities();

        public TypesPage1()
        {
            InitializeComponent();
            _context.Types.Load();
            TypesGrid.ItemsSource = _context.Types.Local.ToBindingList();
            ApplyPermissions();
        }

        private void ApplyPermissions()
        {
            if (UserContext.IsGuest || UserContext.IsTeacher)
            {
                TypesGrid.IsReadOnly = true;
                TypesGrid.CanUserAddRows = false;
                TypesGrid.CanUserDeleteRows = false;

                AddButton.IsEnabled = false;
                EditButton.IsEnabled = false;
                SaveButton.IsEnabled = false;
                DeleteButton.IsEnabled = false;
                return;
            }

            if (UserContext.IsZavhoz)
            {
                TypesGrid.IsReadOnly = false;
                TypesGrid.CanUserAddRows = true;
                TypesGrid.CanUserDeleteRows = false;

                AddButton.IsEnabled = true;
                EditButton.IsEnabled = true;
                SaveButton.IsEnabled = true;
                DeleteButton.IsEnabled = false;
            }
        }

        private void TypesGrid_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            DataGridHeaderLocalizer.Localize(e);
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var item = new Types();
            _context.Types.Add(item);
            TypesGrid.Items.Refresh();
            TypesGrid.SelectedItem = item;
            TypesGrid.ScrollIntoView(item);
            TypesGrid.BeginEdit();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (TypesGrid.SelectedItem != null)
            {
                TypesGrid.BeginEdit();
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var item = TypesGrid.SelectedItem as Types;
            if (item == null)
                return;

            var result = MessageBox.Show("Удалить выбранную запись?", "Подтверждение",
                                         MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes)
                return;

            _context.Types.Remove(item);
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

        private void TypesGrid_RowEditEnding(object sender, DataGridRowEditEndingEventArgs e)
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
                TypesGrid.Items.Refresh();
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
