using System;
using System.Windows;
using System.Windows.Input;

namespace KittySimple
{
    public partial class SupplierWindow : Window
    {
        public string ProductName { get; set; }
        public decimal CurrentStock { get; set; }
        public decimal MinStock { get; set; }
        public string Unit { get; set; }
        public string SupplierName { get; set; }
        public string SupplierPhone { get; set; }
        public string SupplierEmail { get; set; }
        public int ProductId { get; set; }

        private DatabaseHelper dbHelper;

        public SupplierWindow()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            Loaded += SupplierWindow_Loaded;
        }

        private void SupplierWindow_Loaded(object sender, RoutedEventArgs e)
        {
            txtOrderProduct.Text = ProductName;
            txtSupplierName.Text = SupplierName;
            txtSupplierPhone.Text = SupplierPhone;
            txtSupplierEmail.Text = SupplierEmail;

            txtOrderProduct.Text = $"{ProductName} (Остаток: {CurrentStock} {Unit})";

            decimal recommended = MinStock * 2;
            if (CurrentStock < MinStock)
            {
                recommended = (MinStock - CurrentStock) + MinStock * 2;
            }

            txtRecommendedQuantity.Text = $"Рекомендуется заказать: {recommended} {Unit}";
            txtOrderQuantity.Text = recommended.ToString("F2");

            UpdateOrderSummary();
        }

        private void UpdateOrderSummary()
        {
            if (decimal.TryParse(txtOrderQuantity.Text, out decimal quantity))
            {
                txtOrderSummary.Text = $"Будет заказано: {quantity} {Unit} товара '{ProductName}'";
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void ConfirmOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtOrderQuantity.Text))
            {
                MessageBox.Show("Введите количество для заказа", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!decimal.TryParse(txtOrderQuantity.Text, out decimal quantity) || quantity <= 0)
            {
                MessageBox.Show("Введите корректное количество (больше 0)", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                $"Подтвердить заказ {quantity} {Unit} товара '{ProductName}'?\n\n" +
                $"Текущий остаток: {CurrentStock} {Unit}\n" +
                $"Минимальный запас: {MinStock} {Unit}\n\n" +
                $"Поставщик: {SupplierName}\n" +
                $"Телефон: {SupplierPhone}\n" +
                $"Email: {SupplierEmail}",
                "Подтверждение заказа",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    bool success = dbHelper.CreateOrder(ProductId, quantity);

                    if (success)
                    {
                        MessageBox.Show($"Заказ на {quantity} {Unit} товара '{ProductName}' оформлен успешно!\n" +
                                      "Поставщик получит уведомление.",
                                      "Успех",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Information);

                        this.DialogResult = true;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при сохранении заказа", "Ошибка",
                                      MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при оформлении заказа: {ex.Message}", "Ошибка",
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

        private void txtOrderQuantity_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            UpdateOrderSummary();
        }
    }
}