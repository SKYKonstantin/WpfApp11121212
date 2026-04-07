using System.Windows;
using System.Windows.Controls;
using System.Text.RegularExpressions;

namespace WpfLibrary1
{
    public partial class Window7 : Window
    {
        public Window7()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string email = EmailTextBox.Text;
            string password = PasswordBox.Password;

            // Проверка email
            if (string.IsNullOrEmpty(email) || !IsValidEmail(email))
            {
                MessageBox.Show("Введите корректный email (формат: example@domain.com)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка пароля
            if (string.IsNullOrEmpty(password) || password.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать не менее 6 символов", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Если все ок - переходим
            Window3 window3 = new Window3();
            window3.Show();
            this.Close();
        }

        private bool IsValidEmail(string email)
        {
            string pattern = @"^.+@.+\..+$";
            return Regex.IsMatch(email, pattern);
        }

        private void RegistrationButton_Click(object sender, RoutedEventArgs e)
        {
            Window2 window2 = new Window2();
            window2.Show();
            this.Close();
        }
    }
}