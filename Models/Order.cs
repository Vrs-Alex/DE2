namespace OrdersApp.Models
{
    // Одна строка таблицы в окне: заказ и данные его заказчика
    public class Order
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = "";
        public string City { get; set; } = "";
        public string Phone { get; set; } = "";
        public DateTime? OrderDate { get; set; }
        public decimal Total { get; set; }
    }
}
