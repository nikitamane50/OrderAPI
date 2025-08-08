using Microsoft.Data.SqlClient;

namespace OrderApi.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; }
        public DateTime OrderDate { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();

        internal SqlConnection GetConnection()
        {
            throw new NotImplementedException();
        }
    }
}
