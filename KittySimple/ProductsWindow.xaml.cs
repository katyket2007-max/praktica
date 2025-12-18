using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using KittySimple.Models;

namespace KittySimple
{
    public partial class ProductsWindow : Window
    {
        private DatabaseHelper dbHelper;
        private List<ProductModel> allProducts;
        private ProductModel selectedProduct;

        public ProductsWindow()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                allProducts = dbHelper.GetProducts();
                dgProducts.ItemsSource = allProducts;
                UpdateStatusBar();

                if (allProducts.Count > 0)
                {
                    dgProducts.SelectedIndex = 0;
                }

                if (lblStatus != null)
                {
                    lblStatus.Text = "Данные загружены";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateStatusBar()
        {
            if (lblProductCount != null && allProducts != null)
            {
                lblProductCount.Text = $"Продуктов: {allProducts.Count}";

                int lowStockCount = allProducts.Count(p => p.IsLowStock);
                lblLowStockCount.Text = $"С низким запасом: {lowStockCount}";

                if (lowStockCount > 0 && lblLowStockCount != null)
                {
                    lblLowStockCount.Foreground = Brushes.Red;
                    lblLowStockCount.FontWeight = FontWeights.Bold;
                }
            }
        }

        private void dgProducts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedProduct = dgProducts.SelectedItem as ProductModel;

            if (selectedProduct != null)
            {
                ShowProductDetails(selectedProduct);
            }
            else
            {
                ClearProductDetails();
            }
        }

        private void ShowProductDetails(ProductModel product)
        {
            if (txtProductName == null) return;

            txtProductName.Text = product.Name;
            txtProductCode.Text = product.Code;
            txtProductStock.Text = $"{product.Stock} {product.Unit}";
            txtProductMinStock.Text = $"{product.MinStock} {product.Unit}";
            txtProductUnit.Text = product.Unit;
            txtProductPrice.Text = $"{product.UnitPrice:N2} ₽";

            // Статус в деталях
            if (product.IsLowStock)
            {
                txtProductStatus.Text = "НИЗКИЙ ЗАПАС";
                txtProductStatus.Foreground = Brushes.Red;
                lowStockWarning.Visibility = Visibility.Visible;
                decimal needed = product.MinStock - product.Stock;
                if (needed < 0) needed = 0;
                txtWarningMessage.Text = $"Низкий запас! Необходимо заказать минимум {needed} {product.Unit}";
                txtProductStock.Foreground = Brushes.Red;
                txtProductStock.FontWeight = FontWeights.Bold;
            }
            else
            {
                txtProductStatus.Text = "НОРМА";
                txtProductStatus.Foreground = Brushes.Green;
                lowStockWarning.Visibility = Visibility.Collapsed;
                txtProductStock.Foreground = Brushes.Black;
                txtProductStock.FontWeight = FontWeights.Normal;
            }

            txtSupplierName.Text = product.SupplierName;
            txtSupplierPhone.Text = $"Тел: {product.SupplierPhone}";
            txtSupplierEmail.Text = $"Email: {product.SupplierEmail}";

            btnUseProduct.IsEnabled = true;
            btnOrderProduct.IsEnabled = true;
        }

        private void ClearProductDetails()
        {
            if (txtProductName == null) return;

            txtProductName.Text = "Выберите продукт из списка";
            txtProductCode.Text = "";
            txtProductStock.Text = "";
            txtProductMinStock.Text = "";
            txtProductUnit.Text = "";
            txtProductPrice.Text = "";
            txtProductStatus.Text = "";

            txtSupplierName.Text = "";
            txtSupplierPhone.Text = "";
            txtSupplierEmail.Text = "";

            lowStockWarning.Visibility = Visibility.Collapsed;

            btnUseProduct.IsEnabled = false;
            btnOrderProduct.IsEnabled = false;
        }

        private void UseProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is ProductModel product)
            {
                ShowUseProductWindow(product);
            }
        }

        private void OrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is ProductModel product)
            {
                ShowOrderWindow(product);
            }
        }

        private void UseProductDetailButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedProduct != null)
            {
                ShowUseProductWindow(selectedProduct);
            }
        }

        private void OrderDetailButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedProduct != null)
            {
                ShowOrderWindow(selectedProduct);
            }
        }

        private void ShowUseProductWindow(ProductModel product)
        {
            UseProductWindow useWindow = new UseProductWindow(product);
            useWindow.Owner = this;

            if (useWindow.ShowDialog() == true)
            {
                LoadProducts();
                if (lblStatus != null)
                {
                    lblStatus.Text = $"Использование продукта '{product.Name}' записано";
                }
            }
        }

        private void ShowOrderWindow(ProductModel product)
        {
            SupplierWindow orderWindow = new SupplierWindow
            {
                ProductId = product.Id,
                ProductName = product.Name,
                CurrentStock = product.Stock,
                MinStock = product.MinStock,
                Unit = product.Unit,
                SupplierName = product.SupplierName,
                SupplierPhone = product.SupplierPhone,
                SupplierEmail = product.SupplierEmail
            };

            orderWindow.Owner = this;

            if (orderWindow.ShowDialog() == true)
            {
                if (lblStatus != null)
                {
                    lblStatus.Text = $"Заказ на продукт '{product.Name}' оформлен";
                }
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadProducts();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (allProducts == null) return;

            string searchText = txtSearch.Text.ToLower();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                dgProducts.ItemsSource = allProducts;
            }
            else
            {
                var filtered = allProducts.Where(p =>
                    p.Name.ToLower().Contains(searchText) ||
                    p.Code.ToLower().Contains(searchText)).ToList();

                dgProducts.ItemsSource = filtered;
            }
        }
    }
}