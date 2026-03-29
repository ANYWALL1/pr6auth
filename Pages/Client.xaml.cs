using ivaadg.Models;
using ivaadg.Services;
using System.Windows.Controls;

namespace ivaadg.Pages
{
    /// <summary>
    /// Логика взаимодействия для Client.xaml
    /// </summary>
    public partial class Client : Page
    {
        public Client(User? user, string? role)
        {
            InitializeComponent();
            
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
            }
            else
            {
                tbGreeting.Text = "Добро пожаловать, гость!";
            }
        }
    }
}

