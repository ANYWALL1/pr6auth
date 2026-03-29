using ivaadg.Models;
using ivaadg.Services;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using System.Windows.Threading;

namespace ivaadg.Pages
{

    public partial class Autho : Page
    {
        int click;
        int failedAttempts;
        DispatcherTimer lockTimer;
        int remainingSeconds;
        
        public Autho()
        {
            InitializeComponent();
            click = 0;
            failedAttempts = 0;
            ClearFields();
        }

        private void btnEnterGuest_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Client(null, null));
        }

        private void GenerateCapctcha()
        {
            tbCaptcha.Visibility = Visibility.Visible;
            tblCaptcha.Visibility = Visibility.Visible;
            
            string capctchaText = CaptchaGenerator.GenerateCaptchaText(6);
            tblCaptcha.Text = capctchaText;
            tblCaptcha.TextDecorations = System.Windows.TextDecorations.Strikethrough;
        }

        private void HideCaptcha()
        {
            tbCaptcha.Visibility = Visibility.Hidden;
            tblCaptcha.Visibility = Visibility.Hidden;
            tbCaptcha.Clear();
            tblCaptcha.Text = "Капча";
        }

        private void ClearFields()
        {
            tbLogin.Clear();
            tbPassword.Clear();
            tbCaptcha.Clear();
            HideCaptcha();
            click = 0;
        }

        private void LockInterface()
        {
            tbLogin.IsEnabled = false;
            tbPassword.IsEnabled = false;
            tbCaptcha.IsEnabled = false;
            btnEnter.IsEnabled = false;
            btnEnterGuest.IsEnabled = false;
            
            remainingSeconds = 10;
            tbTimer.Visibility = Visibility.Visible;
            tbTimer.Text = $"Окно заблокировано. Осталось: {remainingSeconds} сек.";
            
            lockTimer = new DispatcherTimer();
            lockTimer.Interval = System.TimeSpan.FromSeconds(1);
            lockTimer.Tick += LockTimer_Tick;
            lockTimer.Start();
        }

        private void LockTimer_Tick(object sender, System.EventArgs e)
        {
            remainingSeconds--;
            
            if (remainingSeconds > 0)
            {
                tbTimer.Text = $"Окно заблокировано. Осталось: {remainingSeconds} сек.";
            }
            else
            {
                lockTimer.Stop();
                UnlockInterface();
            }
        }

        private void UnlockInterface()
        {
            tbLogin.IsEnabled = true;
            tbPassword.IsEnabled = true;
            tbCaptcha.IsEnabled = true;
            btnEnter.IsEnabled = true;
            btnEnterGuest.IsEnabled = true;
            
            tbTimer.Visibility = Visibility.Collapsed;
            tbTimer.Text = "";
            
            failedAttempts = 0;
            ClearFields();
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            click += 1;
            string login = tbLogin.Text.Trim();
            string password = tbPassword.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            try
            {
                
                string hashedPassword = Hash.HashPassword(password);
                
                RullEntities db = RullEntities.GetContext();

                

                
                var user = db.User.Where(x => x.UserLogin == login && x.UserPassword == hashedPassword).FirstOrDefault();

                // Проверка рабочего времени для сотрудников
                if (user != null && user.Role != null && user.Role.RoleName != "клиент")
                {
                    if (!UserGreetingService.IsWorkingHours())
                    {
                        MessageBox.Show("Доступ запрещен!\n\nРабочее время: с 10:00 до 19:00.\nВы можете войти в систему только в рабочее время.", 
                            "Вне рабочего времени", MessageBoxButton.OK, MessageBoxImage.Warning);
                        ClearFields();
                        return;
                    }
                }

                if (click == 1)
                {
                    if (user != null && user.Role != null)
                    {
                        failedAttempts = 0;
                        ClearFields();
                        HideCaptcha();
                        
                        // Проверяем 2FA
                        Check2FA(user);
                    }
                    else
                    {
                        failedAttempts++;
                        
                        if (failedAttempts >= 3)
                        {
                            MessageBox.Show("Превышено количество попыток входа. Окно будет заблокировано на 10 секунд.");
                            LockInterface();
                            return;
                        }
                        
                        
                        tbPassword.Clear();
                        GenerateCapctcha();
                    }
                }
                else if (click > 1)
                {
                    string captchaInput = tbCaptcha.Text.Trim();
                    string captchaExpected = tblCaptcha.Text;

                    if (user != null && user.Role != null && captchaInput == captchaExpected)
                    {
                        failedAttempts = 0;
                        ClearFields();
                        HideCaptcha();
                        
                        // Проверяем 2FA
                        Check2FA(user);
                    }
                    else
                    {
                        failedAttempts++;
                        
                        if (failedAttempts >= 3)
                        {
                            MessageBox.Show("Превышено количество попыток входа. Окно будет заблокировано на 10 секунд.");
                            LockInterface();
                            return;
                        }
                        
                        if (user == null)
                        {
                            MessageBox.Show("Неверный логин или пароль!");
                        }
                        else if (captchaInput != captchaExpected)
                        {
                            MessageBox.Show("Неверная капча!");
                        }
                        ClearFields();
                        GenerateCapctcha();
                    }
                }
            }
            catch (System.Data.Entity.Core.EntityException ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных!\n\n{ex.Message}\n\nПроверьте:\n1. Запущен ли SQL Server\n2. Создана ли база данных RullDB\n3. Правильность строки подключения в App.config");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}");
            }
        }

        private void LoadPage(string _role, User user)
        {
            click = 0;
            switch (_role)
            {
                case "клиент":
                    NavigationService.Navigate(new Client(user, _role));
                    break;
                case "админ":
                    NavigationService.Navigate(new Admin(user, _role));
                    break;
                case "Менеджер":
                    NavigationService.Navigate(new Manager(user, _role));
                    break;
                default:
                    MessageBox.Show($"Роль '{_role}' не найдена. Переход на страницу клиента.");
                    NavigationService.Navigate(new Client(user, _role));
                    break;
            }
        }

        private void btnForgotPassword_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ForgotPassword());
        }

        private async void Check2FA(User user)
        {
            if (!user.IsTwoFactorEnabled)
            {
                // 2FA отключен, сразу пускаем
                LoadPage(user.Role?.RoleName ?? "", user);
                return;
            }

            if (string.IsNullOrEmpty(user.UserEmail))
            {
                MessageBox.Show("У пользователя не указан email. Двухфакторная аутентификация недоступна.", 
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                LoadPage(user.Role?.RoleName ?? "", user);
                return;
            }

            try
            {
                // Генерируем код
                string code = Random.Shared.Next(1000, 9999).ToString();

                // Отправляем на почту
                var emailService = new EmailService();
                await emailService.SendEmailAsync(
                    user.UserEmail,
                    "Код двухфакторной аутентификации",
                    $"Ваш код для входа: {code}\n\nЕсли это были не вы, немедленно смените пароль.");

                // Запрашиваем ввод кода
                var inputDialog = new TwoFactorDialog(code);
                if (inputDialog.ShowDialog() == true)
                {
                    // Код верный
                    LoadPage(user.Role?.RoleName ?? "", user);
                }
                else
                {
                    MessageBox.Show("Неверный код. Вход отменен.", "Ошибка", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    ClearFields();
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка при отправке кода: {ex.Message}", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                // В случае ошибки пускаем без 2FA
                LoadPage(user.Role?.RoleName ?? "", user);
            }
        }
    }
}
