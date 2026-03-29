using System.Windows;

namespace ivaadg.Pages
{
    /// <summary>
    /// Диалоговое окно для ввода кода двухфакторной аутентификации.
    /// Отображается после успешного ввода логина/пароля, если у пользователя включен 2FA.
    /// </summary>
    public partial class TwoFactorDialog : Window
    {
        private string _expectedCode;

        /// <summary>
        /// Инициализирует диалоговое окно с ожидаемым кодом подтверждения.
        /// </summary>
        /// <param name="expectedCode">Код, который был отправлен на email пользователя</param>
        public TwoFactorDialog(string expectedCode)
        {
            InitializeComponent();
            _expectedCode = expectedCode;
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки подтверждения кода.
        /// Проверяет соответствие введенного кода с отправленным.
        /// </summary>
        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            string enteredCode = txtCode.Text.Trim();

            if (string.IsNullOrEmpty(enteredCode))
            {
                MessageBox.Show("Введите код!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (enteredCode == _expectedCode)
            {
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Неверный код!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtCode.Clear();
            }
        }

        /// <summary>
        /// Обрабатывает отмену ввода кода. Вход в систему будет отклонен.
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
