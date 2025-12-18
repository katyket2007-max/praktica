using System;
using System.Collections.Generic;
using System.Linq;
using KittySimple.Models;

namespace KittySimple
{
    public class DatabaseHelper
    {
        private KittyEntities context;

        public DatabaseHelper()
        {
            context = new KittyEntities();
        }

        // Проверка пользователя
        public bool ValidateUser(string login, string password)
        {
            try
            {
                var user = context.Users
                    .FirstOrDefault(u => u.LoginName == login &&
                                        u.PasswordHash == password &&
                                        u.IsActive == true);

                return user != null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка проверки пользователя: {ex.Message}");
            }
        }

        // Получение информации о пользователе
        public AppUserInfo GetUserInfo(string login)
        {
            try
            {
                var user = context.Users
                    .FirstOrDefault(u => u.LoginName == login);

                if (user != null)
                {
                    return new AppUserInfo
                    {
                        UserId = user.UserID,
                        Login = user.LoginName,
                        FullName = $"{user.FirstName} {user.LastName}"
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения информации о пользователе: {ex.Message}");
            }
        }

        // Получение всех продуктов
        public List<ProductModel> GetProducts()
        {
            try
            {
                var dbProducts = context.Products
                    .Where(p => p.IsActive == true)
                    .ToList();

                var result = new List<ProductModel>();

                foreach (var dbProduct in dbProducts)
                {
                    // Получаем поставщика
                    var supplier = context.Suppliers.FirstOrDefault(s => s.SupplierID == dbProduct.SupplierID);

                    // Простое присваивание с помощью Convert
                    decimal currentStock = Convert.ToDecimal(dbProduct.CurrentStock);
                    decimal minStock = Convert.ToDecimal(dbProduct.MinStockLevel);
                    decimal unitPrice = Convert.ToDecimal(dbProduct.UnitPrice);

                    var product = new ProductModel
                    {
                        Id = dbProduct.ProductID,
                        Code = dbProduct.ProductCode,
                        Name = dbProduct.ProductName,
                        Stock = currentStock,
                        Unit = dbProduct.UnitOfMeasure ?? "кг",
                        MinStock = minStock,
                        UnitPrice = unitPrice,
                        IsLowStock = currentStock < minStock
                    };

                    // Информация о поставщике
                    if (supplier != null)
                    {
                        product.SupplierName = $"{supplier.FirstName} {supplier.LastName}";
                        product.SupplierPhone = supplier.PhoneNumber;
                        product.SupplierEmail = supplier.Email;
                    }
                    else
                    {
                        product.SupplierName = "Не указан";
                        product.SupplierPhone = "";
                        product.SupplierEmail = "";
                    }

                    result.Add(product);
                }

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка загрузки продуктов: {ex.Message}");
            }
        }

        // Использование продукта
        public bool RecordProductUsage(int productId, decimal quantity, int userId, string comments = "", int shiftNumber = 1)
        {
            try
            {
                // 1. Находим продукт
                var product = context.Products.Find(productId);
                if (product == null)
                    return false;

                // Получаем текущий остаток
                decimal currentStock = Convert.ToDecimal(product.CurrentStock);
                if (currentStock < quantity)
                    return false;

                // 2. Уменьшаем остаток
                product.CurrentStock = currentStock - quantity;

                // 3. Записываем использование
                var usage = new ProductUsage
                {
                    ProductID = productId,
                    UsedQuantity = quantity,
                    UsedByUserID = userId,
                    ShiftNumber = shiftNumber,
                    Comments = comments,
                    UsageDate = DateTime.Now
                };

                context.ProductUsage.Add(usage);

                // 4. Сохраняем изменения
                context.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка записи использования: {ex.Message}");
            }
        }

        // Создание заказа
        public bool CreateOrder(int productId, decimal quantity)
        {
            try
            {
                // 1. Находим продукт
                var product = context.Products.Find(productId);
                if (product == null)
                    return false;

                // Получаем цену
                decimal unitPrice = Convert.ToDecimal(product.UnitPrice);
                int currentUserId = App.CurrentUser?.UserId ?? 1;

                // 2. Создаем заказ
                var order = new Orders
                {
                    OrderNumber = "ORD-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"),
                    SupplierID = product.SupplierID,
                    OrderDate = DateTime.Now,
                    ExpectedDate = DateTime.Now.AddDays(7),
                    Status = "Ожидает",
                    TotalAmount = unitPrice * quantity,
                    CreatedByUserID = currentUserId
                };

                context.Orders.Add(order);
                context.SaveChanges();

                // 3. Добавляем детали заказа
                var orderDetail = new OrderDetails
                {
                    OrderID = order.OrderID,
                    ProductID = productId,
                    OrderedQuantity = quantity,
                    UnitPrice = unitPrice,
                    LineTotal = unitPrice * quantity
                };

                context.OrderDetails.Add(orderDetail);

                // 4. Сохраняем все изменения
                context.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания заказа: {ex.Message}");
            }
        }

        // Проверка подключения к базе
        public bool TestConnection()
        {
            try
            {
                return context.Database.Exists();
            }
            catch
            {
                return false;
            }
        }
    }
}