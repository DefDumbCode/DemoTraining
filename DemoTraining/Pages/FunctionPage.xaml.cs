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

namespace DemoTraining.Pages
{
    /// <summary>
    /// Логика взаимодействия для FunctionPage.xaml
    /// </summary>
    public partial class FunctionPage : Page
    {
        public string Username;
        public FunctionPage()
        {
            InitializeComponent();
            MainFunctionFrame.NavigationService.Navigate(new CatalogPage());
            Application.Current.MainWindow.Title = "Каталог товаров";

        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (MainWindow.user != null)
            {
                Username = MainWindow.user.FullName;
                if(MainWindow.user.RoleID == 1)
                {
                    OrdersBtn.Visibility = Visibility.Visible;
                }
                else if(MainWindow.user.RoleID == 2)
                {
                    OrdersBtn.Visibility = Visibility.Visible;
                }
                else
                {
                    OrdersBtn.Visibility = Visibility.Collapsed;
                }
                
            }
            else
            {
                Username = "Гость";
                OrdersBtn.Visibility = Visibility.Collapsed;

            }

            UsernameTB.Text = Username;
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthPage());
        }

        private void ProductsBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFunctionFrame.Navigate(new CatalogPage());
            Application.Current.MainWindow.Title = "Каталог товаров";
        }

        private void OrdersBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFunctionFrame.Navigate(new OrdersPage());
            Application.Current.MainWindow.Title = "Страница заказов";
        }
    }
}
