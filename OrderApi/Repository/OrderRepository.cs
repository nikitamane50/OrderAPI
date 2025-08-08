using Microsoft.Data.SqlClient;
using OrderApi.DataAccess;
using OrderApi.Models;
using System.Data;

namespace OrderApi.Repositories
{
    public class OrderRepository
    {
        private readonly DBHelper _db;

        public OrderRepository(IConfiguration config)
        {
            _db = new DBHelper(config);
        }

        public void AddOrder(Order order)
        {
            using var conn = _db.GetConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();

            try
            {
                // Insert Order
                var orderCmd = new SqlCommand("InsertOrder", conn, tran)
                {
                    CommandType = CommandType.StoredProcedure
                };

                orderCmd.Parameters.AddWithValue("@CustomerName", order.CustomerName);
                orderCmd.Parameters.AddWithValue("@OrderDate", order.OrderDate);

                var outputId = new SqlParameter("@OrderId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                orderCmd.Parameters.Add(outputId);

                orderCmd.ExecuteNonQuery();
                int orderId = (int)outputId.Value;

                // Insert Items
                foreach (var item in order.Items)
                {
                    var itemCmd = new SqlCommand("InsertOrderItem", conn, tran)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    itemCmd.Parameters.AddWithValue("@OrderId", orderId);
                    itemCmd.Parameters.AddWithValue("@ProductName", item.ProductName);
                    itemCmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                    itemCmd.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);

                    itemCmd.ExecuteNonQuery();
                }

                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        public Order GetOrderById(int id)
        {
            var order = new Order();
            order.Items = new List<OrderItem>();
            try
            {

                using var conn = _db.GetConnection();
                conn.Open();

                var cmd = new SqlCommand("GetOrderById", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@OrderId", id);

                using var reader = cmd.ExecuteReader();

                // Read order details
                if (reader.Read())
                {
                    order.OrderId = reader.GetInt32(reader.GetOrdinal("OrderId"));
                    order.CustomerName = reader["CustomerName"].ToString();
                    order.OrderDate = reader.GetDateTime(reader.GetOrdinal("OrderDate"));
                }
                else
                {
                    return null;
                }

                // Read items
                if (reader.NextResult())
                {
                    foreach (var item in order.Items)
                    {
                        order.Items.Add(new OrderItem
                        {
                            ItemId = reader.GetInt32(reader.GetOrdinal("ItemId")),
                            OrderId = reader.GetInt32(reader.GetOrdinal("OrderId")),
                            ProductName = reader["ProductName"].ToString(),
                            Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                            UnitPrice = reader.GetDecimal(reader.GetOrdinal("UnitPrice"))
                        });
                    }
                }

                return order;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in GetOrderById: " + ex.Message);
                throw;

            }
        }

        public List<Order> GetAllOrders()
        {
            var orders = new List<Order>();

            try
            {
                using var conn = _db.GetConnection();
                conn.Open();

                var cmd = new SqlCommand("GetAllOrders", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                using var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);

                foreach (DataRow row in dt.Rows)
                {
                    orders.Add(new Order
                    {
                        OrderId = Convert.ToInt32(row["OrderId"]),
                        CustomerName = row["CustomerName"].ToString(),
                        OrderDate = Convert.ToDateTime(row["OrderDate"]),
                        Items = new List<OrderItem>() // Optional, can load later
                    });
                }

                return orders;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in GetAllOrders: " + ex.Message);
                throw;
            }
        }


        public bool DeleteOrder(int id)
        {
            try
            {
                using var conn = _db.GetConnection();
                conn.Open();

                var cmd = new SqlCommand("DeleteOrder", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@OrderId", id);

                int result = cmd.ExecuteNonQuery();
                return result > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in GetOrderById: " + ex.Message);
                throw;
            }

        }
    }
}