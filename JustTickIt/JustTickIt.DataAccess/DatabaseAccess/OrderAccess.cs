using JustTickIt.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
namespace JustTickIt.DataAccess.DatabaseAccess
{
    public class OrderAccess : IOrderAccess
    {
        private readonly string? _connectionString;
        private readonly ITicketAccess _ticketAccess;
        public OrderAccess(IConfiguration inConfig, ITicketAccess ticketAccess)
        {
            _connectionString = inConfig.GetConnectionString("JustTickItConnection");
            _ticketAccess = ticketAccess;
        }

        // Opretter en ny ordre og returnerer det genererede orderId
        public int CreateOrder(int customerId, decimal totalAmount)
        {
            int newOrderId = 0;
            string queryString = "INSERT INTO [Order](customerId, orderDate, totalAmount)" +
                 "OUTPUT INSERTED.orderId " +
                 "VALUES (@customerId, GETDATE(), @totalAmount)";

            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand createCommand = new SqlCommand(queryString, con))
            {

                //tilføj parametere
                createCommand.Parameters.AddWithValue("@customerId", customerId);
                createCommand.Parameters.AddWithValue("@totalAmount", totalAmount);

                con.Open();
                newOrderId = (int)createCommand.ExecuteScalar();
            }
            return newOrderId;
        }

        // Henter alle ordrer og tilknyttede tickets fra databasen
        public IEnumerable<Order>? GetOrderAll()
        {
            List<Order>? foundOrders = null;
            Order readOrder;
            string queryString = @"
            SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

            SELECT orderId, customerId, orderDate, totalAmount FROM [Order]";
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand readCommand = new SqlCommand(queryString, con))
            {
                con.Open();
                // Execute read
                SqlDataReader orderReader = readCommand.ExecuteReader();
                // Collect data
                foundOrders = new List<Order>();
                while (orderReader.Read())
                {
                    readOrder = GetOrderFromReader(orderReader);
                    //HENT TICKETS 
                    readOrder.Tickets = _ticketAccess.GetTicketsByOrderId(readOrder.OrderId).ToList();
                    foundOrders.Add(readOrder);
                }
            }
            return foundOrders;
        }

        // Henter en specifik ordre samt dens tickets baseret på orderId.
        public Order? GetOrderById(int orderId)
        {
            Order? foundOrder = null;
            string queryString = @"
            SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

            SELECT orderId, customerId, orderDate, totalAmount FROM [Order] where orderId = @orderId";
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand readCommand = new SqlCommand(queryString, con))
            {
                //prepare Sql 
                readCommand.Parameters.AddWithValue("@orderId", orderId);
                con.Open();
                //execute read
                SqlDataReader orderReader = readCommand.ExecuteReader();
                // collect data 
                foundOrder = new Order();
                if (orderReader.Read())
                {
                    foundOrder = GetOrderFromReader(orderReader);
                    foundOrder.Tickets = _ticketAccess.GetTicketsByOrderId(orderId).ToList();
                }
            }
            return foundOrder;
        }

        // Henter alle ordrer for en kunde og inkluderer deres tickets.
        public IEnumerable<Order> GetOrdersByCustomerId(int customerId)
        {
            List<Order>? foundOrders = null;
            Order readOrder;

            string queryString = @"
            SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

            SELECT orderId, customerId, orderDate, totalAmount FROM [Order] where customerId = @customerId";
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand readCommand = new SqlCommand(queryString, con))
            {
                readCommand.Parameters.AddWithValue("@customerId", customerId);

                con.Open();
                // Execute read
                SqlDataReader orderReader = readCommand.ExecuteReader();
                // Collect data
                foundOrders = new List<Order>();
                while (orderReader.Read())
                {
                    readOrder = GetOrderFromReader(orderReader);
                    readOrder.Tickets = _ticketAccess.GetTicketsByOrderId(readOrder.OrderId).ToList();
                    foundOrders.Add(readOrder);
                }
            }
            return foundOrders;
        }

        // Mapper SqlDataReader‑data til et Order‑objekt.
        private Order GetOrderFromReader(SqlDataReader orderReader)
        {

            int orderId = orderReader.GetInt32(orderReader.GetOrdinal("orderId"));
            int customerId = orderReader.GetInt32(orderReader.GetOrdinal("customerId"));
            DateOnly orderDate = DateOnly.FromDateTime(orderReader.GetDateTime(orderReader.GetOrdinal("orderDate")));
            decimal totalAmount = orderReader.GetDecimal(orderReader.GetOrdinal("totalAmount"));

            //  create object
            Order foundOrder = new Order()
            {
                OrderId = orderId,
                CustomerId = customerId,
                OrderDate = orderDate,
                TotalAmount = totalAmount

            };
            return foundOrder;
        }

        // Opretter en ordre og tilhørende tickets i én transaktion for at forhindre dobbelt-booking.
        public bool CreateOrderWithTickets(int customerId, decimal totalAmount, int pItemId, List<int> seatNumbers)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();

                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        int orderId;
                        string orderQuery = @"INSERT INTO [Order](customerId, orderDate, totalAmount)
                                            OUTPUT INSERTED.orderId
                                            VALUES (@customerId, GETDATE(), @totalAmount)";

                        using (SqlCommand cmd = new SqlCommand(orderQuery, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@customerId", customerId);
                            cmd.Parameters.AddWithValue("@totalAmount", totalAmount);

                            orderId = (int)cmd.ExecuteScalar();
                        }
                        bool success = true;
                        foreach (int seatNo in seatNumbers)
                        {
                            string ticketQuery = @"INSERT INTO Ticket (seatNo, pItemId, orderid)
                                                  VALUES (@seatNo, @pItemId, @orderId)";

                            using (SqlCommand cmd = new SqlCommand(ticketQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@seatNo", seatNo);
                                cmd.Parameters.AddWithValue("@pItemId", pItemId);
                                cmd.Parameters.AddWithValue("@orderId", orderId);

                                int result = cmd.ExecuteNonQuery(); //catch hvis den fejler
                                if (result == 0)
                                {
                                    success = false;
                                    break;
                                }
                                Random rnd = new Random();
                                int delay = rnd.Next(1000, 2000); // 1–2 sekunders sleep timer
                                Thread.Sleep(delay);
                            }
                        }
                        if (success)
                        {
                            transaction.Commit();
                            return true;
                        }
                        else
                        {
                            transaction.Rollback();
                            return false;
                        }
                    }
                    catch (SqlException e)
                    {
                        transaction.Rollback();
                        return false;
                    }
                }
            }
        }

        // Ikke implementerede metoder under
        public bool DeleteOrder(int orderId)
        {
            throw new NotImplementedException();
        }
    }
}
