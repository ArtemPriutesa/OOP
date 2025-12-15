using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProductOrder.Library
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime DateOrdered { get; set; }
        public DateTime DateFulfilled { get; set; }
        public Customer? Customer { get; set; }
        public List<Product>? Products { get; set; }
    }

    public class OrderReader
    {
        private readonly IExceptionLogger logger;
        private readonly CustomerReader customerReader;
        private readonly ProductReader productReader;

        public OrderReader(IExceptionLogger logger)
        {
            this.logger = logger;
            this.customerReader = new CustomerReader();
            this.productReader = new ProductReader();
        }

        public async Task<Order> GetOrderAsync(int orderId)
        {
            var order = new Order();

            try
            {
                // Запускаємо задачі
                Task<Order> orderDetailsTask = GetOrderDetailsAsync(orderId);
                Task<Customer> customerTask = customerReader.GetCustomerForOrderAsync(orderId);
                Task<List<Product>> productTask = productReader.GetProductsForOrderAsync(orderId);

                // Очікуємо всі задачі
                var allTasks = Task.WhenAll(orderDetailsTask, customerTask, productTask);

                // Логування помилок (ігноруємо warning через _ =)
                _ = allTasks.ContinueWith(task =>
                {
                    if (task.Exception != null)
                    {
                        logger.LogException(task.Exception);
                    }
                }, TaskContinuationOptions.OnlyOnFaulted);

                // Чекаємо завершення
                await allTasks.ConfigureAwait(false);

                // Присвоюємо результати
                if (orderDetailsTask.IsCompletedSuccessfully &&
                    customerTask.IsCompletedSuccessfully &&
                    productTask.IsCompletedSuccessfully)
                {
                    order = orderDetailsTask.Result;
                    order.Customer = customerTask.Result;
                    order.Products = productTask.Result;
                }
            }
            catch (Exception ex)
            {
                logger.LogException(ex);
            }

            return order;
        }

        public async Task<Order> GetOrderDetailsAsync(int orderId)
        {
            await Task.Delay(100);
            throw new NotImplementedException("This has not been implemented yet");
        }
    }
}