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
using System.Windows.Shapes;

namespace RestoranWPF.MainWindow
{
    /// <summary>
    /// Логика взаимодействия для Main.xaml
    /// </summary>
    public partial class Main : Window
    {
        string? _access;
        public Main(string access)
        {
            InitializeComponent();
            _access = access;
            if (access == null)
            {
                Close();
            }
            else if (access.Trim() == "cashier")
            {
                BtnEmployees.Visibility = Visibility.Collapsed;
                BtnUsers.Visibility = Visibility.Collapsed;
                BtnReports.Visibility = Visibility.Collapsed;
                MainFrame.Content = new Dishes();
            }
            else if (access.Trim() == "cook")
            {
                BtnEmployees.Visibility = Visibility.Collapsed;
                BtnDishes.Visibility = Visibility.Collapsed;
                BtnUsers.Visibility = Visibility.Collapsed;
                BtnReports.Visibility = Visibility.Collapsed;
                MainFrame.Content = new Orders(access);
            }
            else
            {
                MainFrame.Content = new Dishes();
            }           
        }


        private void BtnDishes_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Content = new Dishes();
        }

        private void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            if (_access != null)
            {
                MainFrame.Content = new Orders(_access);
            }
        }

        private void BtnUsers_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Content = new Users();
        }

        private void BtnReports_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Content = new Reports();
        }

        private void BtnEmployees_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Content = new Employees();
        }

        private void BtnAbout_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Content = new About();
        }
    }
}
