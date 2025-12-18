using System;
using System.Windows;
using System.Windows.Input;
using KittySimple.Models;

namespace KittySimple
{
    public partial class UseProductWindow : Window
    {
        private ProductModel currentProduct;
        private DatabaseHelper dbHelper;

        public UseProductWindow(ProductModel product)
        {
            InitializeComponent();
            currentProduct = product;
            dbHelper = new DatabaseHelper();
            Loaded += UseProductWindow_Loaded;
        }

        private void UseProductWindow_Loaded(object sender, RoutedEventArgs e)
        {
            txtProductName.Text = currentProduct.Name;
            txtProductCode.Text = currentProduct.Code;
            txtCurrentStock.Text = $"{currentProduct.Stock} {currentProduct.Unit}";
            txtMinStock.Text = $"{currentProduct.MinStock} {currentProduct.Unit}";
            txtUnit.Text = currentProduct.Unit;

            txtQuantity.Text = currentProduct.Stock.ToString("F2");
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void ConfirmUsageButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtQuantity.Text))
            {
                MessageBox.Show("Введите количество", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!decimal.TryParse(txtQuantity.Text, out decimal quantity) || quantity <= 0)
            {
                MessageBox.Show("Введите корректное количество (больше 0)", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (quantity > currentProduct.Stock)
            {
                MessageBox.Show($"Нельзя использовать больше чем есть на складе. Доступно: {currentProduct.Stock}",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                $"Подтвердить использование {quantity} {currentProduct.Unit} товара '{currentProduct.Name}'?\n\n" +
                $"Остаток после использования: {currentProduct.Stock - quantity} {currentProduct.Unit}",
                "Подтверждение использования",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    int userId = App.CurrentUser?.UserId ?? 1;

                    bool success = dbHelper.RecordProductUsage(currentProduct.Id, quantity, userId, txtComments.Text, cmbShift.SelectedIndex + 1);

                    if (success)
                    {
                        MessageBox.Show($"Использование {quantity} {currentProduct.Unit} товара '{currentProduct.Name}' записано успешно!",
                                      "Успех",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Information);

                        this.DialogResult = true;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при сохранении использования", "Ошибка",
                                      MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при записи использования: {ex.Message}", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            foreach (char c in e.Text)
            {
                if (!char.IsDigit(c) && c != '.')
                {
                    e.Handled = true;
                    return;
                }
            }

            if (e.Text == ".")
            {
                if (((System.Windows.Controls.TextBox)sender).Text.Contains("."))
                {
                    e.Handled = true;
                }
            }
        }
    }
}