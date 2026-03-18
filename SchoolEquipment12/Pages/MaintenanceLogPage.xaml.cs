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
    /// Логика взаимодействия для MaintenanceLogPage.xaml
    /// </summary>
    public partial class MaintenanceLogPage : Page
    {
        private readonly SchoolEquipmentEntities _context = new SchoolEquipmentEntities();

        public MaintenanceLogPage()
        {
            InitializeComponent();
            _context.MaintenanceLog.Load();
            MaintenanceLogGrid.ItemsSource = _context.MaintenanceLog.Local.ToBindingList();
            ApplyPermissions();
        }

        private void ApplyPermissions()
        {
            if (UserContext.IsGuest)
            {
                MaintenanceLogGrid.IsReadOnly = true;
                MaintenanceLogGrid.CanUserAddRows = false;
                MaintenanceLogGrid.CanUserDeleteRows = false;

                AddButton.IsEnabled = false;
                EditButton.IsEnabled = false;
                SaveButton.IsEnabled = false;
                DeleteButton.IsEnabled = false;
                if (ExportMaintenanceExcelButton != null)
                {
                    ExportMaintenanceExcelButton.IsEnabled = false;
                }
                return;
            }

            // Учитель: может полностью работать только с журналом обслуживания
            if (UserContext.IsTeacher)
            {
                MaintenanceLogGrid.IsReadOnly = false;
                MaintenanceLogGrid.CanUserAddRows = true;
                MaintenanceLogGrid.CanUserDeleteRows = true;

                AddButton.IsEnabled = true;
                EditButton.IsEnabled = true;
                SaveButton.IsEnabled = true;
                DeleteButton.IsEnabled = true;
                if (ExportMaintenanceExcelButton != null)
                {
                    ExportMaintenanceExcelButton.IsEnabled = false; // отчёт только для завхоза
                }
                return;
            }

            // Завхоз: добавление/изменение без удаления
            if (UserContext.IsZavhoz)
            {
                MaintenanceLogGrid.IsReadOnly = false;
                MaintenanceLogGrid.CanUserAddRows = true;
                MaintenanceLogGrid.CanUserDeleteRows = false;

                AddButton.IsEnabled = true;
                EditButton.IsEnabled = true;
                SaveButton.IsEnabled = true;
                DeleteButton.IsEnabled = false;

                if (ExportMaintenanceExcelButton != null)
                {
                    ExportMaintenanceExcelButton.IsEnabled = true;
                }
            }
            // Админ – полный доступ без ограничений
        }

        private void MaintenanceLogGrid_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            DataGridHeaderLocalizer.Localize(e);
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var item = new MaintenanceLog();
            _context.MaintenanceLog.Add(item);
            MaintenanceLogGrid.Items.Refresh();
            MaintenanceLogGrid.SelectedItem = item;
            MaintenanceLogGrid.ScrollIntoView(item);
            MaintenanceLogGrid.BeginEdit();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (MaintenanceLogGrid.SelectedItem != null)
            {
                MaintenanceLogGrid.BeginEdit();
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var item = MaintenanceLogGrid.SelectedItem as MaintenanceLog;
            if (item == null)
                return;

            var result = MessageBox.Show("Удалить выбранную запись?", "Подтверждение",
                                         MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes)
                return;

            _context.MaintenanceLog.Remove(item);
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

        private void MaintenanceLogGrid_RowEditEnding(object sender, DataGridRowEditEndingEventArgs e)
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
                MaintenanceLogGrid.Items.Refresh();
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

        private void ExportMaintenanceExcelButton_Click(object sender, RoutedEventArgs e)
        {
            if (!UserContext.IsZavhoz)
            {
                MessageBox.Show("Экспорт доступен только пользователям с ролью завхоза.",
                                "Недостаточно прав",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);
                return;
            }

            var items = MaintenanceLogGrid.Items
                .OfType<MaintenanceLog>()
                .ToList();

            if (items.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта.", "Экспорт в Excel",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Title = "Сохранение отчёта журнала обслуживания",
                FileName = $"Журнал_обслуживания_{DateTime.Now:yyyyMMdd}.csv",
                Filter = "Файл Excel (CSV)|*.csv|Все файлы (*.*)|*.*"
            };

            if (dialog.ShowDialog() != true)
                return;

            var sb = new StringBuilder();

            sb.AppendLine(string.Join(";", new[]
            {
                "№",
                "Дата обслуживания",
                "Описание",
                "Стоимость",
                "Инвентарь",
                "Поставщик"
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
                    item.MaintenanceID.ToString(),
                    item.MaintenanceDate.ToString("dd.MM.yyyy"),
                    Escape(item.Description),
                    item.Cost.ToString("F2"),
                    Escape(item.Inventory?.Name),
                    Escape(item.Suppliers?.SupplierName)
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
