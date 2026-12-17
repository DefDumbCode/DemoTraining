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
    /// Логика взаимодействия для CatalogPage.xaml
    /// </summary>
    public partial class CatalogPage : Page
    {
        private static List<Products_> products = Core.Context.Products_.ToList();
        private static List<string> suppliersFilter = new List<string>() { "Все поставщики" };
        private static List<string> sortOptions = new List<string>() { "Количеству на складе (убыв.)", "Количеству на складе (возр.)" };
        private bool productEditing = false;
        public CatalogPage()
        {
            InitializeComponent();
            if (MainWindow.user == null)
            {
                SearchPanel.Visibility = Visibility.Collapsed;
            }
            else if (MainWindow.user.RoleID == 3)
            {
                SearchPanel.Visibility = Visibility.Collapsed;
            }
            else if (MainWindow.user.RoleID == 2)
            {
                CreateProductBtn.Visibility = Visibility.Collapsed;
            }
            ProductsLB.ItemsSource = products;
            suppliersFilter.AddRange(Core.Context.Suppliers_.Select(s => s.SupplierName));
            SuppliersFilterCB.ItemsSource = suppliersFilter;
            SuppliersFilterCB.SelectedIndex = 0;
            SortCb.ItemsSource = sortOptions;
            SortCb.SelectedIndex = 0;
        }

        private void SortCb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Search();
        }

        private void SearchTB_TextChanged(object sender, TextChangedEventArgs e)
        {
            Search();
        }

        public void Search()
        {
            var filteredProducts = products;
            if (SuppliersFilterCB != null)
            {
                if(SuppliersFilterCB.SelectedIndex != 0)
                {
                    filteredProducts = filteredProducts.Where(p => p.Suppliers_.SupplierName == 
                        SuppliersFilterCB.SelectedItem.ToString()).ToList();
                }
            }

            if (!string.IsNullOrWhiteSpace(SearchTB.Text))
            {
                string search = SearchTB.Text.ToLower();
                filteredProducts = filteredProducts.Where(p => p.Article.ToLower().Contains(search) ||
                    p.Categories_.CategoryName.ToLower().Contains(search) ||
                    p.Measurement.ToLower().Contains(search) ||
                    p.Suppliers_.SupplierName.ToLower().Contains(search) ||
                    p.Manufacturers_.Name.ToLower().Contains(search) ||
                    p.Name.ToLower().Contains(search) ||
                    p.Description.ToLower().Contains(search) ||
                    p.PicturePath.ToLower().Contains(search)
                    ).ToList();
            }

            if (SortCb != null)
            {
                switch (SortCb.SelectedItem)
                {
                    case "Количеству на складе (убыв.)":
                        filteredProducts = filteredProducts.OrderByDescending(p => p.AmountInStock).ToList();
                        break;
                    case "Количеству на складе (возр.)":
                        filteredProducts = filteredProducts.OrderBy(p => p.FinalPrice).ToList();
                        break;
                }
            }

            ProductsLB.ItemsSource = filteredProducts;
        }

        public void UpdateItems()
        {
            products = Core.Context.Products_.ToList();
            Search();
        }

        private void ProductsLB_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (MainWindow.user.RoleID == 1)
            {
                CreateProductWindow(ProductsLB.SelectedItem as Products_);
            }
        }

        private void CreateProductBtn_Click(object sender, RoutedEventArgs e)
        {
            CreateProductWindow();
        }

        public void CreateProductWindow(Products_ product = null)
        {
            if (productEditing)
            {
                return;
            }

            productEditing = true;
            var window = new ProductEditWindow(product);

            if (window.ShowDialog() == true)
            {
                UpdateItems();
            }
            UpdateItems();
            productEditing = false;
        }

        private void SuppliersFilterCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Search();
        }
    }
}
