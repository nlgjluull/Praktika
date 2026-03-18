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
using System.IO;

namespace SchoolEquipment12.Pages
{
    /// <summary>
    /// Логика взаимодействия для LocationsPage.xaml
    /// </summary>
    public partial class LocationsPage : Page
    {
        private readonly SchoolEquipmentEntities _context = new SchoolEquipmentEntities();

        public LocationsPage()
        {
            InitializeComponent();
            _context.Locations.Load();
            LocationsGrid.ItemsSource = _context.Locations.Local.ToBindingList();
            ApplyPermissions();
        }

        private void ApplyPermissions()
        {
            if (UserContext.IsGuest || UserContext.IsTeacher)
            {
                LocationsGrid.IsReadOnly = true;
                LocationsGrid.CanUserAddRows = false;
                LocationsGrid.CanUserDeleteRows = false;

                AddButton.IsEnabled = false;
                EditButton.IsEnabled = false;
                SaveButton.IsEnabled = false;
                DeleteButton.IsEnabled = false;
                if (ExportLocationsExcelButton != null)
                {
                    ExportLocationsExcelButton.IsEnabled = false;
                }
                return;
            }

            if (UserContext.IsZavhoz)
            {
                LocationsGrid.IsReadOnly = false;
                LocationsGrid.CanUserAddRows = true;
                LocationsGrid.CanUserDeleteRows = false;

                AddButton.IsEnabled = true;
                EditButton.IsEnabled = true;
                SaveButton.IsEnabled = true;
                DeleteButton.IsEnabled = false;

                if (ExportLocationsExcelButton != null)
                {
                    ExportLocationsExcelButton.IsEnabled = true;
                }
            }
        }

        private void LocationsGrid_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            DataGridHeaderLocalizer.Localize(e);
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var item = new Locations();
            _context.Locations.Add(item);
            LocationsGrid.Items.Refresh();
            LocationsGrid.SelectedItem = item;
            LocationsGrid.ScrollIntoView(item);
            LocationsGrid.BeginEdit();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (LocationsGrid.SelectedItem != null)
            {
                LocationsGrid.BeginEdit();
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var item = LocationsGrid.SelectedItem as Locations;
            if (item == null)
                return;

            var result = MessageBox.Show("Удалить выбранную запись?", "Подтверждение",
                                         MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes)
                return;

            _context.Locations.Remove(item);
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

        private void LocationsGrid_RowEditEnding(object sender, DataGridRowEditEndingEventArgs e)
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
                LocationsGrid.Items.Refresh();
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

        private void ExportLocationsExcelButton_Click(object sender, RoutedEventArgs e)
        {
            if (!UserContext.IsZavhoz)
            {
                MessageBox.Show("Экспорт доступен только пользователям с ролью завхоза.",
                                "Недостаточно прав",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);
                return;
            }

            var items = LocationsGrid.Items
                .OfType<Locations>()
                .ToList();

            if (items.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта.", "Экспорт в Excel",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Title = "Сохранение отчёта о перемещениях",
                FileName = $"Журнал_перемещений_{DateTime.Now:yyyyMMdd}.csv",
                Filter = "Файл Excel (CSV)|*.csv|Все файлы (*.*)|*.*"
            };

            if (dialog.ShowDialog() != true)
                return;

            var sb = new StringBuilder();

            sb.AppendLine(string.Join(";", new[]
            {
                "№",
                "Инвентарный номер",
                "Наименование оборудования",
                "Дата поступления",
                "Дата выбытия",
                "Сотрудник",
                "Кабинет / подразделение"
            }));

            foreach (var item in items)
            {
                string Escape(string value)
                {
                    if (string.IsNullOrEmpty(value))
                        return "";
                    value = value.Replace("\"", "\"\"");
                    return $"\"{value}\"";
                }

                var line = new[]
                {
                    item.LocationID.ToString(),
                    Escape(item.Inventory?.InventoryNumber),
                    Escape(item.Inventory?.Name),
                    item.MovedInDate.ToString("dd.MM.yyyy"),
                    item.MovedOutDate.ToString("dd.MM.yyyy"),
                    Escape(item.Employees?.FullName),
                    Escape(item.Office?.DepartmentName)
                };

                sb.AppendLine(string.Join(";", line));
            }

            try
            {
                File.WriteAllText(dialog.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Отчёт успешно сохранён. Файл можно открыть в Excel.",
                                "Экспорт завершён",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении файла: " + ex.Message,
                                "Ошибка экспорта",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }
    }
}
