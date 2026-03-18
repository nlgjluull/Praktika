using SchoolEquipment12.AppData;
using System;
using System.Linq;
using System.Windows;

namespace SchoolEquipment12
{
    /// <summary>
    /// Окно авторизации пользователей.
    /// </summary>
    public partial class LoginWindow : Window
    {
        private readonly SchoolEquipmentEntities _context = new SchoolEquipmentEntities();

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var login = LoginTextBox.Text?.Trim();
            var passwordText = PasswordBox.Password?.Trim();

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(passwordText))
            {
                MessageBox.Show("Введите логин и пароль.", "Авторизация",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(passwordText, out int passwordValue))
            {
                MessageBox.Show("Пароль должен быть числом (как в БД).", "Авторизация",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Фильтрация в памяти: в БД поля Login/Role могут быть ntext, сравнение в SQL даёт ошибку
            Users user;
            try
            {
                var allUsers = _context.Users.ToList();
                user = allUsers.FirstOrDefault(u => u.Login == login && u.Password == passwordValue);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при проверке пользователя: " + ex.Message, "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль.", "Авторизация",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            UserContext.SetUser(user);
            OpenMainWindow();
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            UserContext.SetGuest();
            OpenMainWindow();
        }

        private void OpenMainWindow()
        {
            var main = new MainWindow();
            main.Show();
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            _context.Dispose();
        }
    }
}

