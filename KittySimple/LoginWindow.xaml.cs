using System;
using System.Windows;
using KittySimple.Models;

namespace KittySimple
{
    public partial class LoginWindow : Window
    {
        private DatabaseHelper dbHelper;

        public LoginWindow()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                bool isValid = dbHelper.ValidateUser(login, password);

                if (isValid)
                {
                    AppUserInfo userInfo = dbHelper.GetUserInfo(login);

                    if (userInfo != null)
                    {
                        App.CurrentUser = userInfo;

                        MessageBox.Show($"Добро пожаловать, {userInfo.FullName}!", "Успешный вход",
                                      MessageBoxButton.OK, MessageBoxImage.Information);

                        ProductsWindow mainWindow = new ProductsWindow();
                        mainWindow.Show();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось получить информацию о пользователе", "Ошибка",
                                      MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при входе: {ex.Message}\n\n" +
                              "Возможно, проблема с подключением к базе данных.",
                              "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}