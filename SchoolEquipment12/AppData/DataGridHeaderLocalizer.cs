using System.Windows.Controls;

namespace SchoolEquipment12.AppData
{
    public static class DataGridHeaderLocalizer
    {
        public static void Localize(DataGridAutoGeneratingColumnEventArgs e)
        {
            switch (e.PropertyName)
            {
                // Общие ID
                case "InventoryID":
                    e.Column.Header = "№ записи";
                    break;
                case "EmployeeID":
                case "IDEmployee":
                    e.Column.Header = "Сотрудник";
                    break;
                case "DepartmentID":
                    e.Column.Header = "Подразделение";
                    break;
                case "CategoryID":
                    e.Column.Header = "Категория";
                    break;
                case "TypeID":
                    e.Column.Header = "Тип";
                    break;
                case "ManufacturerID":
                    e.Column.Header = "Производитель";
                    break;
                case "SupplierID":
                    e.Column.Header = "Поставщик";
                    break;
                case "LocationID":
                    e.Column.Header = "Локация";
                    break;
                case "MaintenanceID":
                    e.Column.Header = "№ обслуживания";
                    break;

                // Inventory
                case "InventoryNumber":
                    e.Column.Header = "Инвентарный номер";
                    break;
                case "Name":
                    e.Column.Header = "Название";
                    break;
                case "Model":
                    e.Column.Header = "Модель";
                    break;
                case "SerialNumber":
                    e.Column.Header = "Серийный номер";
                    break;
                case "PurchaseDate":
                    e.Column.Header = "Дата покупки";
                    break;
                case "InitialCost":
                    e.Column.Header = "Начальная стоимость";
                    break;
                case "Status":
                    e.Column.Header = "Статус";
                    break;

                // Employees
                case "FullName":
                    e.Column.Header = "ФИО сотрудника";
                    break;
                case "Position":
                    e.Column.Header = "Должность";
                    break;
                case "PhoneNumber":
                    e.Column.Header = "Телефон";
                    break;

                // Categories / Types
                case "CategoryName":
                    e.Column.Header = "Категория";
                    break;
                case "TypeName":
                    e.Column.Header = "Тип оборудования";
                    break;

                // Manufacturers
                case "ManufacturerName":
                    e.Column.Header = "Производитель";
                    break;

                // Suppliers
                case "SupplierName":
                    e.Column.Header = "Поставщик";
                    break;
                case "ContactInfo":
                    e.Column.Header = "Контактная информация";
                    break;

                // Office
                case "DepartmentName":
                    e.Column.Header = "Подразделение";
                    break;
                case "FloorNumber":
                    e.Column.Header = "Этаж";
                    break;

                // Locations
                case "MovedInDate":
                    e.Column.Header = "Дата перемещения";
                    break;
                case "MovedOutDate":
                    e.Column.Header = "Дата выбытия";
                    break;

                // MaintenanceLog
                case "MaintenanceDate":
                    e.Column.Header = "Дата обслуживания";
                    break;
                case "Description":
                    e.Column.Header = "Описание";
                    break;
                case "Cost":
                    e.Column.Header = "Стоимость";
                    break;
            }
        }
    }
}

