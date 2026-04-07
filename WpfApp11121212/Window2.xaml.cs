using System.Windows;
using System.Windows.Controls;
using System.Text.RegularExpressions;

namespace WpfLibrary1
{
    public partial class Window2 : Window
    {
        public Window2()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text;
            string email = EmailTextBox.Text;
            string password = PasswordBox.Password;
            string confirmPassword = ConfirmPasswordBox.Password;

            // Валидация имени (не менее 3 символов)
            if (string.IsNullOrEmpty(username) || username.Length < 3)
            {
                MessageBox.Show("Имя должно содержать не менее трех символов", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Валидация email
            if (string.IsNullOrEmpty(email) || !IsValidEmail(email))
            {
                MessageBox.Show("Введите корректный email (формат: example@domain.com)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Валидация пароля (не менее 6 символов)
            if (string.IsNullOrEmpty(password) || password.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать не менее 6 символов", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка совпадения паролей
            if (password != confirmPassword)
            {
                MessageBox.Show("Пароли не совпадают", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Если все проверки пройдены - переход на Window3
            Window3 window3 = new Window3();
            window3.Show();
            this.Close();
        }

        private bool IsValidEmail(string email)
        {
            string pattern = @"^.+@.+\..+$";
            return Regex.IsMatch(email, pattern);
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            // Возврат к окну входа
            Window7 loginWindow = new Window7();
            loginWindow.Show();
            this.Close();
        }
    }
}