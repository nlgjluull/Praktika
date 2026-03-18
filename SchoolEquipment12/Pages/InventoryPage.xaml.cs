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
    /// Логика взаимодействия для InventoryPage.xaml
    /// </summary>
    public partial class InventoryPage : Page
    {
        private readonly SchoolEquipmentEntities _context = new SchoolEquipmentEntities();

        public InventoryPage()
        {
            InitializeComponent();
            _context.Inventory.Load();
            InventoryGrid.ItemsSource = _context.Inventory.Local.ToBindingList();
            ApplyPermissions();
        }

        private void ApplyPermissions()
        {
            if (UserContext.IsGuest || UserContext.IsTeacher)
            {
                InventoryGrid.IsReadOnly = true;
                InventoryGrid.CanUserAddRows = false;
                InventoryGrid.CanUserDeleteRows = false;

                AddButton.IsEnabled = false;
                EditButton.IsEnabled = false;
                SaveButton.IsEnabled = false;
                DeleteButton.IsEnabled = false;
                if (ExportExcelButton != null)
                {
                    ExportExcelButton.IsEnabled = false;
                }
                return;
            }

            if (UserContext.IsZavhoz)
            {
                InventoryGrid.IsReadOnly = false;
                InventoryGrid.CanUserAddRows = true;
                InventoryGrid.CanUserDeleteRows = false;

                AddButton.IsEnabled = true;
                EditButton.IsEnabled = true;
                SaveButton.IsEnabled = true;
                DeleteButton.IsEnabled = false;

                if (ExportExcelButton != null)
                {
                    ExportExcelButton.IsEnabled = true;
                }
            }
        }

        private void InventoryGrid_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            DataGridHeaderLocalizer.Localize(e);
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var item = new Inventory();
            _context.Inventory.Add(item);
            InventoryGrid.Items.Refresh();
            InventoryGrid.SelectedItem = item;
            InventoryGrid.ScrollIntoView(item);
            InventoryGrid.BeginEdit();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (InventoryGrid.SelectedItem != null)
            {
                InventoryGrid.BeginEdit();
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var item = InventoryGrid.SelectedItem as Inventory;
            if (item == null)
                return;

            var result = MessageBox.Show("Удалить выбранную запись?", "Подтверждение",
                                         MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes)
                return;

            _context.Inventory.Remove(item);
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

        private void InventoryGrid_RowEditEnding(object sender, DataGridRowEditEndingEventArgs e)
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
                InventoryGrid.Items.Refresh();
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

        private void ExportExcelButton_Click(object sender, RoutedEventArgs e)
        {
            // Разрешаем выгрузку только завхозу
            if (!UserContext.IsZavhoz)
            {
                MessageBox.Show("Экспорт доступен только пользователям с ролью завхоза.",
                                "Недостаточно прав",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);
                return;
            }

            var items = InventoryGrid.Items
                .OfType<Inventory>()
                .ToList();

            if (items.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта.", "Экспорт в Excel",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Title = "Сохранение отчёта об инвентаре",
                FileName = $"Инвентарь_{DateTime.Now:yyyyMMdd}.csv",
                Filter = "Файл Excel (CSV)|*.csv|Все файлы (*.*)|*.*"
            };

            if (dialog.ShowDialog() != true)
                return;

            var sb = new StringBuilder();

            // Заголовки
            sb.AppendLine(string.Join(";", new[]
            {
                "№",
                "Инвентарный номер",
                "Наименование",
                "Модель",
                "Серийный номер",
                "Дата покупки",
                "Стоимость",
                "Статус",
                "Производитель",
                "Тип",
                "Кол-во размещений",
                "Кол-во логов обслуживания"
            }));

            foreach (var item in items)
            {
                string Escape(string value)
                {
                    if (string.IsNullOrEmpty(value))
                        return "";

                    // Экранируем кавычки и оборачиваем в кавычки,
                    // чтобы Excel корректно прочитал текст с разделителями
                    value = value.Replace("\"", "\"\"");
                    return $"\"{value}\"";
                }

                var line = new[]
                {
                    item.InventoryID.ToString(),
                    Escape(item.InventoryNumber),
                    Escape(item.Name),
                    Escape(item.Model),
                    Escape(item.SerialNumber),
                    item.PurchaseDate.ToString("dd.MM.yyyy"),
                    item.InitialCost.ToString("F2"),
                    Escape(item.Status),
                    Escape(item.Manufacturers?.ManufacturerName),
                    Escape(item.Types?.TypeName),
                    item.Locations?.Count.ToString() ?? "0",
                    item.MaintenanceLog?.Count.ToString() ?? "0"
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
