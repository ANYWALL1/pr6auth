using ivaadg.Models;
using ivaadg.Services;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ivaadg.Pages
{
    /// <summary>
    /// Страница администратора с управлением сотрудниками и настройками безопасности.
    /// Предоставляет доступ к списку сотрудников и настройке двухфакторной аутентификации.
    /// </summary>
    public partial class Admin : Page
    {
        private User? _currentUser;

        /// <summary>
        /// Инициализирует страницу администратора с персонализированным приветствием.
        /// </summary>
        /// <param name="user">Текущий авторизованный пользователь</param>
        /// <param name="role">Роль пользователя (не используется, оставлено для совместимости)</param>
        public Admin(User? user, string? role)
        {
            InitializeComponent();
            _currentUser = user;
            
            if (user != null)
            {
                string fullName = user.GetFullName();
                if (!string.IsNullOrEmpty(fullName))
                {
                    tbGreeting.Text = UserGreetingService.GetFullGreeting(fullName);
                }
                else
                {
                    tbGreeting.Text = UserGreetingService.GetTimeOfDayGreeting() + "!";
                }
                
                chk2FA.IsChecked = user.IsTwoFactorEnabled;
            }
        }

        /// <summary>
        /// Открывает страницу управления списком сотрудников.
        /// </summary>
        private void btnEmployeeList_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new EmployeeList(_currentUser));
        }

        /// <summary>
        /// Обрабатывает изменение настройки двухфакторной аутентификации.
        /// Сохраняет изменения в БД и обновляет состояние текущего пользователя.
        /// </summary>
        private void chk2FA_Changed(object sender, RoutedEventArgs e)
        {
            if (_currentUser == null) return;

            try
            {
                var context = RullEntities.GetContext();
                var user = context.User.FirstOrDefault(u => u.UserId == _currentUser.UserId);
                
                if (user != null)
                {
                    user.IsTwoFactorEnabled = chk2FA.IsChecked == true;
                    context.SaveChanges();
                    
                    // Синхронизируем состояние с объектом в памяти
                    _currentUser.IsTwoFactorEnabled = user.IsTwoFactorEnabled;
                    
                    string status = user.IsTwoFactorEnabled ? "включена" : "отключена";
                    MessageBox.Show($"Двухфакторная аутентификация {status}", "Настройки", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (System.Exception)
            {
                // Не показываем детали ошибки БД пользователю
                MessageBox.Show("Ошибка при сохранении настроек", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                
                // Откатываем изменение чекбокса при ошибке
                chk2FA.IsChecked = _currentUser.IsTwoFactorEnabled;
            }
        }
    }
}

