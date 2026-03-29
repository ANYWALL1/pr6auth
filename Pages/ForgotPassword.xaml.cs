using ivaadg.Models;
using ivaadg.Services;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ivaadg.Pages
{
    /// <summary>
    /// Страница восстановления пароля через email.
    /// Реализует трехэтапный процесс: ввод email → подтверждение кода → установка нового пароля.
    /// </summary>
    public partial class ForgotPassword : Page
    {
        private string _generatedCode;
        private string _userEmail;

        public ForgotPassword()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Обрабатывает отправку кода восстановления на email пользователя.
        /// Проверяет существование email в БД и генерирует 4-значный код подтверждения.
        /// </summary>
        private async void btnSendCode_Click(object sender, RoutedEventArgs e)
        {
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Введите email!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var context = RullEntities.GetContext();
                var user = context.User.FirstOrDefault(u => u.UserEmail == email);

                if (user == null)
                {
                    MessageBox.Show("Пользователь с таким email не найден!", "Ошибка", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Генерируем случайный 4-значный код для безопасности
                _generatedCode = Random.Shared.Next(1000, 9999).ToString();
                _userEmail = email;

                var emailService = new EmailService();
                await emailService.SendEmailAsync(
                    email,
                    "Код восстановления пароля",
                    $"Ваш код для восстановления пароля: {_generatedCode}\n\nЕсли вы не запрашивали восстановление пароля, проигнорируйте это письмо.");

                txtStatus.Text = "Код отправлен на вашу почту";
                
                pnlEmailStep.Visibility = Visibility.Collapsed;
                pnlCodeStep.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при отправке кода: {ex.Message}", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Проверяет правильность введенного кода подтверждения.
        /// При успехе открывает форму для установки нового пароля.
        /// </summary>
        private void btnVerifyCode_Click(object sender, RoutedEventArgs e)
        {
            string enteredCode = txtCode.Text.Trim();

            if (string.IsNullOrEmpty(enteredCode))
            {
                MessageBox.Show("Введите код!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (enteredCode != _generatedCode)
            {
                MessageBox.Show("Неверный код!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            txtStatus.Text = "Код подтвержден. Введите новый пароль";
            pnlCodeStep.Visibility = Visibility.Collapsed;
            pnlPasswordStep.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Сохраняет новый пароль пользователя в БД после успешной верификации.
        /// Пароль хешируется перед сохранением для обеспечения безопасности.
        /// </summary>
        private void btnSavePassword_Click(object sender, RoutedEventArgs e)
        {
            string newPassword = txtNewPassword.Password;
            string confirmPassword = txtConfirmPassword.Password;

            if (string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("Заполните оба поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Пароли не совпадают!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (newPassword.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать минимум 6 символов!", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var context = RullEntities.GetContext();
                var user = context.User.FirstOrDefault(u => u.UserEmail == _userEmail);

                if (user != null)
                {
                    // Хешируем пароль перед сохранением
                    user.UserPassword = Hash.HashPassword(newPassword);
                    context.SaveChanges();

                    MessageBox.Show("Пароль успешно изменен!", "Успех", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    
                    NavigationService?.Navigate(new Autho());
                }
            }
            catch (Exception)
            {
                // Не показываем детали ошибки БД пользователю из соображений безопасности
                MessageBox.Show("Ошибка базы данных", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
