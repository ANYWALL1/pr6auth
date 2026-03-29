using ivaadg.Models;
using ivaadg.Services;
using ivaadg.Validators;
using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace ivaadg.Pages
{
    public partial class EmployeeEdit : Page
    {
        private User? _editingUser;
        private User? _currentUser;
        private string? _selectedPhotoPath;

        public EmployeeEdit(User? userToEdit, User? currentUser)
        {
            InitializeComponent();
            _editingUser = userToEdit;
            _currentUser = currentUser;
            LoadRoles();
            LoadDefaultPhoto();

            if (_editingUser != null)
            {
                LoadUserData();
            }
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
                    var newUser = new User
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
    }
}
