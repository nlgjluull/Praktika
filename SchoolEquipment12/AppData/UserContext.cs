using System;
using System.Linq;

namespace SchoolEquipment12.AppData
{
    /// <summary>
    /// Глобальная информация о текущем пользователе и его правах.
    /// </summary>
    public static class UserContext
    {
        public static int? UserId { get; private set; }
        public static string Login { get; private set; }
        public static string Role { get; private set; }

        public static void SetUser(Users user)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));

            UserId = user.IDUser;
            Login = user.Login;
            Role = user.Role;
        }

        public static void SetGuest()
        {
            UserId = null;
            Login = "Гость";
            Role = "Guest";
        }

        private static bool RoleEquals(params string[] candidates)
        {
            if (string.IsNullOrWhiteSpace(Role))
                return false;

            return candidates.Any(c =>
                string.Equals(Role, c, StringComparison.OrdinalIgnoreCase));
        }

        // Роли
        public static bool IsAdmin => RoleEquals("Admin", "Админ", "Administrator");
        public static bool IsTeacher => RoleEquals("Teacher", "Учитель");
        public static bool IsZavhoz => RoleEquals("Завхоз", "Manager", "Zavhoz");
        public static bool IsGuest => string.IsNullOrWhiteSpace(Role) || RoleEquals("Guest", "Гость");

        // Права на изменение данных
        public static bool CanEditMaintenanceLog =>
            IsAdmin || IsTeacher || IsZavhoz;

        public static bool CanDeleteFromMaintenanceLog =>
            IsAdmin || IsTeacher; // завхоз только добавляет/изменяет

        public static bool CanEditOtherTables =>
            IsAdmin || IsZavhoz; // учитель только в журнале обслуживания

        public static bool CanDeleteFromOtherTables =>
            IsAdmin; // завхоз без удаления, учитель без прав
    }
}

