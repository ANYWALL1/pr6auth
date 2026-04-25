/*
 * ВАЖНО: Для работы с Word документами необходимо установить NuGet пакет:
 * Install-Package DocX (Xceed.Words.NET)
 * 
 * В Package Manager Console выполните:
 * Install-Package DocX
 * 
 * Или через UI: Проект -> Управление пакетами NuGet -> Найти "DocX" -> Установить
 */

using ivaadg.Models;
using ivaadg.Services;
using ivaadg.Validators;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Xceed.Words.NET;

namespace ivaadg.Pages
{
    /// <summary>
    /// Страница добавления/редактирования сотрудника с генерацией трудового договора.
    /// </summary>
    public partial class EmployeeEdit : Page
    {
        private User? _editingUser;
        private User? _currentUser;
        private string? _selectedPhotoPath;

        // Данные компании для трудового договора
        private readonly Dictionary<string, string> companyData = new Dictionary<string, string>
        {
            { "EmployerName", "ООО \"Рога и Копыта\"" },
            { "DirectorName", "Иванов Иван Иванович" },
            { "CompanyAddress", "г. Москва, ул. Примерная, д. 1" },
            { "CompanyINN", "1234567890" },
            { "CompanyKPP", "123456789" }
        };

        public EmployeeEdit(User? userToEdit, User? currentUser)
        {
            InitializeComponent();
            _editingUser = userToEdit;
            _currentUser = currentUser;
            LoadRoles();
            LoadDefaultPhoto();
            InitializeContractFields();

            if (_editingUser != null)
            {
                LoadUserData();
            }
        }

        /// <summary>
        /// Инициализирует поля для трудового договора значениями по умолчанию.
        /// </summary>
        private void InitializeContractFields()
        {
            // Генерируем номер договора
            txtContractNumber.Text = $"ТД-{DateTime.Now:yyyyMMdd}-{new Random().Next(100, 999)}";
            
            // Устанавливаем текущую дату
            txtDay.Text = DateTime.Now.Day.ToString("D2");
            txtMonth.Text = DateTime.Now.Month.ToString("D2");
            txtYear.Text = DateTime.Now.Year.ToString();
        }

        private void LoadRoles()
        {
            var roles = RullEntities.GetContext().Role.ToList();
            cmbRole.ItemsSource = roles;
            cmbRole.DisplayMemberPath = "RoleName";
            cmbRole.SelectedValuePath = "RoleId";
            if (roles.Any())
                cmbRole.SelectedIndex = 0;
        }

        private void LoadDefaultPhoto()
        {
            try
            {
                var uri = new Uri("pack://application:,,,/Resources/default_user.png", UriKind.Absolute);
                imgPhoto.Source = new BitmapImage(uri);
            }
            catch
            {
                
            }
        }

        private void LoadUserData()
        {
            if (_editingUser == null) return;

            txtSurname.Text = _editingUser.UserSurname;
            txtName.Text = _editingUser.UserName;
            txtPatronymic.Text = _editingUser.UserPatronymic;
            txtEmail.Text = _editingUser.UserEmail;
            txtLogin.Text = _editingUser.UserLogin;
            txtPassword.Text = _editingUser.UserPassword;
            cmbRole.SelectedValue = _editingUser.RoleId;

            if (!string.IsNullOrEmpty(_editingUser.UserPhoto))
            {
                try
                {
                    imgPhoto.Source = new BitmapImage(new Uri(_editingUser.UserPhoto, UriKind.RelativeOrAbsolute));
                }
                catch { LoadDefaultPhoto(); }
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var context = RullEntities.GetContext();
                User userToValidate;
                User? newUser = null; // Объявляем переменную заранее

                if (_editingUser == null)
                {
                    // Создаем нового пользователя для валидации
                    userToValidate = new User
                    {
                        UserSurname = txtSurname.Text.Trim(),
                        UserName = txtName.Text.Trim(),
                        UserPatronymic = txtPatronymic.Text.Trim(),
                        UserEmail = txtEmail.Text.Trim(),
                        UserLogin = txtLogin.Text.Trim(),
                        UserPassword = txtPassword.Text,
                        RoleId = cmbRole.SelectedValue != null ? (int)cmbRole.SelectedValue : 0,
                        UserPhoto = _selectedPhotoPath
                    };
                }
                else
                {
                    // Используем существующего пользователя
                    userToValidate = new User
                    {
                        UserId = _editingUser.UserId,
                        UserSurname = txtSurname.Text.Trim(),
                        UserName = txtName.Text.Trim(),
                        UserPatronymic = txtPatronymic.Text.Trim(),
                        UserEmail = txtEmail.Text.Trim(),
                        UserLogin = txtLogin.Text.Trim(),
                        UserPassword = !string.IsNullOrEmpty(txtPassword.Text) ? txtPassword.Text : _editingUser.UserPassword,
                        RoleId = cmbRole.SelectedValue != null ? (int)cmbRole.SelectedValue : 0,
                        UserPhoto = !string.IsNullOrEmpty(_selectedPhotoPath) ? _selectedPhotoPath : _editingUser.UserPhoto
                    };
                }

                // Валидация
                var validator = new UserValidator();
                if (!validator.IsValid(userToValidate, out var errors))
                {
                    string errorMessage = validator.GetErrorMessages(userToValidate);
                    MessageBox.Show(errorMessage, "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Сохранение
                if (_editingUser == null)
                {
                    // Добавление нового сотрудника
                    newUser = new User
                    {
                        UserSurname = userToValidate.UserSurname,
                        UserName = userToValidate.UserName,
                        UserPatronymic = userToValidate.UserPatronymic,
                        UserEmail = userToValidate.UserEmail,
                        UserLogin = userToValidate.UserLogin,
                        UserPassword = Hash.HashPassword(userToValidate.UserPassword),
                        RoleId = userToValidate.RoleId,
                        UserPhoto = userToValidate.UserPhoto
                    };
                    context.User.Add(newUser);
                }
                else
                {
                    // Редактирование существующего
                    _editingUser.UserSurname = userToValidate.UserSurname;
                    _editingUser.UserName = userToValidate.UserName;
                    _editingUser.UserPatronymic = userToValidate.UserPatronymic;
                    _editingUser.UserEmail = userToValidate.UserEmail;
                    _editingUser.UserLogin = userToValidate.UserLogin;
                    
                    // Обновляем пароль только если он изменен
                    if (!string.IsNullOrEmpty(txtPassword.Text) && txtPassword.Text != _editingUser.UserPassword)
                    {
                        _editingUser.UserPassword = Hash.HashPassword(txtPassword.Text);
                    }
                    
                    _editingUser.RoleId = userToValidate.RoleId;
                    
                    if (!string.IsNullOrEmpty(_selectedPhotoPath))
                    {
                        _editingUser.UserPhoto = _selectedPhotoPath;
                    }
                }

                context.SaveChanges();
                
                // Генерируем трудовой договор только для новых сотрудников
                if (_editingUser == null && newUser != null)
                {
                    try
                    {
                        // Загружаем роль для нового пользователя
                        newUser.Role = context.Role.Find(newUser.RoleId);
                        GenerateEmploymentContract(newUser);
                    }
                    catch (Exception contractEx)
                    {
                        // Не прерываем процесс, если договор не создался
                        MessageBox.Show($"Сотрудник добавлен, но не удалось создать договор:\n{contractEx.Message}", 
                            "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
                
                MessageBox.Show("Данные успешно сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService?.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            txtSurname.Text = "";
            txtName.Text = "";
            txtPatronymic.Text = "";
            txtEmail.Text = "";
            txtLogin.Text = "";
            txtPassword.Text = "";
            cmbRole.SelectedIndex = 0;
            _selectedPhotoPath = null;
            LoadDefaultPhoto();
            
            // Очищаем поля договора
            InitializeContractFields();
            txtCity.Text = "Москва";
            txtSalary.Text = "";
            txtProbationPeriod.Text = "3";
        }

        private void btnAddPhoto_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp|Все файлы|*.*",
                Title = "Выберите фото сотрудника"
            };

            if (dialog.ShowDialog() == true)
            {
                _selectedPhotoPath = dialog.FileName;
                try
                {
                    imgPhoto.Source = new BitmapImage(new Uri(_selectedPhotoPath));
                }
                catch
                {
                    MessageBox.Show("Не удалось загрузить изображение", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        /// <summary>
        /// Генерирует трудовой договор на основе шаблона Word.
        /// Заменяет метки в шаблоне на реальные данные сотрудника и компании.
        /// </summary>
        /// <param name="employee">Объект сотрудника с заполненными данными</param>
        private void GenerateEmploymentContract(User employee)
        {
            try
            {
                // Путь к шаблону договора
                string templatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "blank-trudovogo-dogovora.docx");

                if (!File.Exists(templatePath))
                {
                    MessageBox.Show($"Шаблон договора не найден по пути:\n{templatePath}", 
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Загружаем шаблон
                using (DocX document = DocX.Load(templatePath))
                {
                    // Заменяем метки на данные компании
                    document.ReplaceText("{{EmployerName}}", companyData["EmployerName"]);
                    document.ReplaceText("{{DirectorName}}", companyData["DirectorName"]);
                    document.ReplaceText("{{CompanyAddress}}", companyData["CompanyAddress"]);
                    document.ReplaceText("{{CompanyINN}}", companyData["CompanyINN"]);
                    document.ReplaceText("{{CompanyKPP}}", companyData["CompanyKPP"]);

                    // Заменяем метки на данные сотрудника
                    document.ReplaceText("{{EmployeeSurname}}", employee.UserSurname ?? "");
                    document.ReplaceText("{{EmployeeName}}", employee.UserName ?? "");
                    document.ReplaceText("{{EmployeePatronymic}}", employee.UserPatronymic ?? "");
                    document.ReplaceText("{{EmployeeFullName}}", employee.FullName);
                    document.ReplaceText("{{Position}}", employee.Role?.RoleName ?? "Сотрудник");
                    document.ReplaceText("{{Email}}", employee.UserEmail ?? "");

                    // Заменяем метки на данные из формы
                    document.ReplaceText("{{ContractNumber}}", txtContractNumber.Text);
                    document.ReplaceText("{{City}}", txtCity.Text);
                    document.ReplaceText("{{Day}}", txtDay.Text);
                    document.ReplaceText("{{Month}}", txtMonth.Text);
                    document.ReplaceText("{{Year}}", txtYear.Text);
                    document.ReplaceText("{{Salary}}", txtSalary.Text);
                    document.ReplaceText("{{ProbationPeriod}}", txtProbationPeriod.Text);
                    document.ReplaceText("{{PassportSeries}}", txtPassportSeries.Text);
                    document.ReplaceText("{{PassportNumber}}", txtPassportNumber.Text);
                    document.ReplaceText("{{PassportIssuedBy}}", txtPassportIssuedBy.Text);

                    // Формируем полную дату
                    string fullDate = $"{txtDay.Text}.{txtMonth.Text}.{txtYear.Text}";
                    document.ReplaceText("{{Date}}", fullDate);

                    // Путь для сохранения на Рабочий стол
                    string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                    string fileName = $"Трудовой_договор_{employee.FullName.Replace(" ", "_")}.docx";
                    string savePath = Path.Combine(desktopPath, fileName);

                    // Сохраняем документ
                    document.SaveAs(savePath);

                    MessageBox.Show($"Трудовой договор успешно создан!\n\nФайл сохранен:\n{savePath}", 
                        "Договор создан", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show("Шаблон трудового договора не найден в папке Resources!", 
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании договора:\n{ex.Message}", 
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
