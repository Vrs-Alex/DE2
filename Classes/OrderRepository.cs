using Microsoft.Data.SqlClient;
using OrdersApp.Models;

namespace OrdersApp.Classes
{
    // Получает данные из базы
    internal class OrderRepository
    {
        // Server - имя сервера из окна подключения SSMS, Database - имя базы
        string connectionString = @"Server=.\SQLEXPRESS;Database=TASK4;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=5";

        public List<Customer> GetCustomers()
        {
            List<Customer> customers = new List<Customer>();
            string query = "SELECT id, ISNULL(name, N'') AS name FROM customers ORDER BY name";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Customer customer = new Customer();
                        customer.Id = (int)reader["id"];
                        customer.Name = (string)reader["name"];
                        customers.Add(customer);
                    }
                }
            }
            return customers;
        }

        public List<Order> GetOrders()
        {
            List<Order> orders = new List<Order>();

            // ISNULL нужен, потому что эти поля в базе могут быть пустыми
            string query = @"
                SELECT c.id AS customer_id,
                       ISNULL(c.name, N'') AS customer_name,
                       ISNULL(c.address, N'') AS address,
                       ISNULL(c.phone, '') AS phone,
                       co.order_date,
                       ISNULL(co.total, 0) AS total
                FROM customers_orders co
                JOIN customers c ON c.id = co.customer_id
                ORDER BY co.id";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Order order = new Order();
                        order.CustomerId = (int)reader["customer_id"];
                        order.CustomerName = (string)reader["customer_name"];
                        order.City = GetCity((string)reader["address"]);
                        order.Phone = (string)reader["phone"];
                        order.OrderDate = reader["order_date"] as DateTime?;
                        order.Total = (decimal)reader["total"];
                        orders.Add(order);
                    }
                }
            }
            return orders;
        }

        // Поля "город" в базе нет, берём его из адреса: "г. Тверь, ул. Садовая" -> "Тверь"
        private string GetCity(string address)
        {
            string city = address.Split(',')[0].Trim();
            if (city.StartsWith("г."))
            {
                city = city.Substring(2).Trim();
            }
            return city;
        }
    }
}
