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
using WPFAPP6.Pages;

namespace WPFAPP6
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            fr_content.Content = new Autho();
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            if (fr_content == null)
            {
                return;
            }

            while (fr_content.CanGoBack)
            {
                fr_content.RemoveBackEntry();
            }

            fr_content.Navigate(new Autho());
        }

        private void frame_Content(object sender, EventArgs e)
        {
            if (fr_content.CanGoBack)
            {
                btnBack.Visibility = Visibility.Visible;
            }
            else
            {
                btnBack.Visibility = Visibility.Hidden;
            }
        }
    }
}
