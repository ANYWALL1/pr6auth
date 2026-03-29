using ivaadg.Models;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Data.Entity;
using System.Windows.Documents;

namespace ivaadg.Pages
{
    /// <summary>
    /// Страница управления списком сотрудников с возможностью экспорта в PDF.
    /// </summary>
    public partial class EmployeeList : Page
    {
        private User? _currentUser;

        public EmployeeList(User? user)
        {
            InitializeComponent();
            _currentUser = user;
            LoadRoles();
            LoadEmployees();
        }

        private void LoadRoles()
        {
            var roles = RullEntities.GetContext().Role.ToList();
            roles.Insert(0, new Role { RoleId = 0, RoleName = "Все роли" });
            cmbRoleFilter.ItemsSource = roles;
            cmbRoleFilter.DisplayMemberPath = "RoleName";
            cmbRoleFilter.SelectedValuePath = "RoleId";
            cmbRoleFilter.SelectedIndex = 0;
        }

        private void LoadEmployees()
        {
            var employees = RullEntities.GetContext().User.Include(u => u.Role).ToList();

            // Фильтр по роли
            if (cmbRoleFilter.SelectedValue != null && (int)cmbRoleFilter.SelectedValue != 0)
            {
                int roleId = (int)cmbRoleFilter.SelectedValue;
                employees = employees.Where(e => e.RoleId == roleId).ToList();
            }

            // Поиск по ФИО
            string searchText = txtSearch.Text.ToLower().Trim();
            if (!string.IsNullOrEmpty(searchText))
            {
                employees = employees.Where(e => 
                    e.FullName.ToLower().Contains(searchText)).ToList();
            }

            lvEmployees.ItemsSource = employees;
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadEmployees();
        }

        private void cmbRoleFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
                LoadEmployees();
        }

        private void btnAddEmployee_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new EmployeeEdit(null, _currentUser));
        }

        private void lvEmployees_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (lvEmployees.SelectedItem is User selectedUser)
            {
                NavigationService?.Navigate(new EmployeeEdit(selectedUser, _currentUser));
            }
        }

        private void MenuEdit_Click(object sender, RoutedEventArgs e)
        {
            if (lvEmployees.SelectedItem is User selectedUser)
            {
                NavigationService?.Navigate(new EmployeeEdit(selectedUser, _currentUser));
            }
        }

        private void MenuDelete_Click(object sender, RoutedEventArgs e)
        {
            if (lvEmployees.SelectedItem is User selectedUser)
            {
                var result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить сотрудника {selectedUser.FullName}?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var context = RullEntities.GetContext();
                        context.User.Remove(selectedUser);
                        context.SaveChanges();
                        LoadEmployees();
                        MessageBox.Show("Сотрудник успешно удален!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        /// <summary>
        /// Обрабатывает экспорт списка сотрудников в PDF через диалог печати.
        /// Извлекает FlowDocument и отправляет его на печать/сохранение в PDF.
        /// </summary>
        private void btnPrintList_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Извлекаем FlowDocument из FlowDocumentReader
                FlowDocument document = flowDocumentReader.Document;
               
                // Проверка документа на существование
                if (document == null)
                {
                    MessageBox.Show("Не удалось получить документ для печати!", 
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                
                PrintDialog printDialog = new PrintDialog();

                
                if (printDialog.ShowDialog() == true)
                {
                    // Приводим FlowDocument к интерфейсу IDocumentPaginatorSource
                    // для корректной разбивки на страницы при печати
                     
                    IDocumentPaginatorSource idpSource = document;

                    // Отправка на печать
                    printDialog.PrintDocument(idpSource.DocumentPaginator, "Список сотрудников");

                    MessageBox.Show("Документ отправлен на печать!", 
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка при печати: {ex.Message}", 
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
