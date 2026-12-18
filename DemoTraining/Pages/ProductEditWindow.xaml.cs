using System;
using System.Collections.Generic;
using System.IO;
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
using WSUniversalLib;

namespace DemoTraining.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductEditWindow.xaml
    /// </summary>
    public partial class ProductEditWindow : Window
    {
        private readonly Products_ _product;
        private readonly bool _isNewProduct;
        private readonly int _prodId;
        private readonly List<Manufacturers_> manufacturers = Core.Context.Manufacturers_.ToList();
        private readonly List<Suppliers_> sellers = Core.Context.Suppliers_.ToList();
        private readonly List<Categories_> productCategories = Core.Context.Categories_.ToList();
        private readonly List<Sizes_> productSizes = Core.Context.Sizes_.ToList();
        private bool saved = false;

        public ProductEditWindow(Products_ product)
        {
            InitializeComponent();
            _isNewProduct = product == null;

            ManufacturersCB.ItemsSource = manufacturers;
            SellersCB.ItemsSource = sellers;
            CategoriesCB.ItemsSource = productCategories;
            SizesCB.ItemsSource = productSizes;

            if (_isNewProduct)
            {
                _product = new Products_();
                _prodId = Core.Context.Products_.ToList().Last().ID + 1;
                DeleteBtn.Visibility = Visibility.Collapsed;
                saved = false;
            }
            else
            {
                _product = product;
                _prodId = product.ID;
                DataContext = product;
                ProdNameTB.Text = _product.Name;
                DescTB.Text = _product.Description;
                CategoriesCB.SelectedItem = _product.Categories_;
                ManufacturersCB.SelectedItem = _product.Manufacturers_;
                SellersCB.SelectedItem = _product.Suppliers_;
                SizesCB.SelectedItem = _product.ProductSizes_.First();
                PriceTB.Text = _product.Price.ToString();
                DiscountTB.Text = _product.Discount.ToString();
                MeasureTB.Text = _product.Measurement;
                AmountTB.Text = _product.AmountInStock.ToString();
                ImageTB.Text = _product.Photo == null ? "" : _product.Photo.ToString();
                saved = true;
                DeleteBtn.Visibility = Visibility.Visible;
            }
        }

        private void ProdNameTB_TextChanged(object sender, TextChangedEventArgs e)
        {
            DataChanged();
        }

        private void CategoriesCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            DataChanged();
        }

        private void DataChanged()
        {
            saved = false;
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {

            if (string.IsNullOrWhiteSpace(ProdNameTB.Text) ||
                string.IsNullOrWhiteSpace(DescTB.Text) ||
                string.IsNullOrWhiteSpace(PriceTB.Text) ||
                string.IsNullOrWhiteSpace(DiscountTB.Text) ||
                string.IsNullOrWhiteSpace(MeasureTB.Text) ||
                string.IsNullOrWhiteSpace(AmountTB.Text) ||
                ManufacturersCB.SelectedItem == null ||
                SellersCB.SelectedItem == null ||
                CategoriesCB.SelectedItem == null)
            {
                MessageBox.Show("Обнаружены пустые поля!");
                return;
            }

            double price, Discount;
            int amount;
            if (!int.TryParse(AmountTB.Text, out amount))
            {
                MessageBox.Show("Введено неправильное количество товара!");
                return;
            }

            if (!double.TryParse(PriceTB.Text, out price))
            {
                MessageBox.Show("Введена неправильная цена!");
                return;
            }

            if (!double.TryParse(DiscountTB.Text, out Discount))
            {
                MessageBox.Show("Введена неправильная скидка!");
                return;
            }

            if (price <= 0)
            {
                MessageBox.Show("Цена не может быть отрицательной или нулевой!");
                return;
            }

            if (Discount < 0 || Discount >= 100)
            {
                MessageBox.Show("Скидка не может быть отрицательной или больше 100%!");
                return;
            }

            _product.Article = "ABCDEF";
            _product.Name = ProdNameTB.Text;
            _product.Description = DescTB.Text;
            _product.ID = _prodId;
            _product.Measurement = MeasureTB.Text;
            _product.Price = price;
            _product.SupplierID = (SellersCB.SelectedItem as Suppliers_).ID;
            _product.ManufacturerID = (ManufacturersCB.SelectedItem as Manufacturers_).ID;
            _product.CategoryID = (CategoriesCB.SelectedItem as Categories_).ID;
            _product.Discount = Discount;
            _product.Photo = ImageTB.Text == "" ? null : ImageTB.Text;

            if (_isNewProduct)
            {
                Core.Context.Products_.Add(_product);

                var newSize = new ProductSizes_()
                {
                    ProductID = _product.ID,
                    SizeID = (SizesCB.SelectedItem as Sizes_).ID,
                    StockQuantity = amount
                };
                Core.Context.ProductSizes_.Add(newSize);
            }
            else
            {
                _product.ProductSizes_.FirstOrDefault(ps => ps.ProductID == _product.ID).StockQuantity = amount;
            }

            Core.Context.SaveChanges();
            MessageBox.Show("Изменения сохранены");
            saved = true;
            Close();
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!saved)
            {
                var response = MessageBox.Show("Несохраненные изменения будут отменены!", "Выйти из режима редактирования?", MessageBoxButton.OKCancel);
                if (response == MessageBoxResult.Cancel)
                {
                    e.Cancel = true;
                }
            }
        }

        private void ChangePhoto_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog()
            {
                Multiselect = false,
                Filter = "Файлы изображения|*.png;*.jpg"
            };

            if (dialog.ShowDialog() == true)
            {
                string name = dialog.SafeFileName;
                string folder = Path.GetDirectoryName(System.AppDomain.CurrentDomain.BaseDirectory) + "\\Images";
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }
                File.Copy(dialog.FileName, folder + name, true);
                _product.Photo = Path.GetFileName(name);
                ImageTB.Text = _product.Photo;
                Core.Context.SaveChanges();
                DataContext = _product;
            }
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            var response = MessageBox.Show("Вы точно хотите удалить товар?", "Удаление товара", MessageBoxButton.OKCancel);
            if (response == MessageBoxResult.Cancel)
            {
                return;
            }

            if (_product.OrderProducts_.ToList().Count > 0)
            {
                MessageBox.Show("Товар присутствует в заказах!", "Ошибка удаления");
                return;
            }

            foreach(var item in _product.ProductSizes_)
            {
                Core.Context.ProductSizes_.Remove(item);
            }
            Core.Context.Products_.Remove(_product);
            Core.Context.SaveChanges();
            MessageBox.Show("Товар удален");
            saved = true;
            Close();
        }

        private void CalculateBtn_Click(object sender, RoutedEventArgs e)
        {
            int categoryid = (CategoriesCB.SelectedItem as Categories_).ID;
            int supplierId = (SellersCB.SelectedItem as Suppliers_).ID;
            int amount;
            if (!int.TryParse(AmountTB.Text, out amount))
            {
                MessageBox.Show("Введено неправильное количество товара!");
                return;
            }
            double price, discount;
            if (!double.TryParse(PriceTB.Text, out price))
            {
                MessageBox.Show("Введена неправильная цена!");
                return;
            }

            if (!double.TryParse(DiscountTB.Text, out discount))
            {
                MessageBox.Show("Введена неправильная скидка!");
                return;
            }
            MessageBox.Show($"Стоимость заказа: {Calculation.GetQuantityForOrder(categoryid, supplierId, amount, price, discount/100)}");
        }
    }
}
