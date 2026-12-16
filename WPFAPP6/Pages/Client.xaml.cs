using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WPFAPP6.Models;

namespace WPFAPP6.Pages
{
    /// <summary>
    /// Логика взаимодействия для Client.xaml
    /// </summary>
    public partial class Client : Page
    {
        public Client(users user, string role)
        {
            InitializeComponent();

            if (user == null)
            {
                txtWelcome.Text = "Добро пожаловать! Вы вошли как гость.";
            }
            else
            {
                txtWelcome.Text = $"Добро пожаловать, {user.login}! Роль: {role}";
            }
        }
    }
}
