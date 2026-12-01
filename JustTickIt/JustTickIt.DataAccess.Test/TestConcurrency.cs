using JustTickIt.DataAccess.DatabaseAccess;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace JustTickIt.DataAccess.Test
{
    public class TestConcurrency
    {
        private IConfiguration _inConfig;
        private IOrderAccess _orderAccess;
        private string _connectionString;

        public TestConcurrency()
        {
            _inConfig = ConfigurationHelper.GetIConfigurationRoot();
            _orderAccess = new OrderAccess(_inConfig, new TicketAccess(_inConfig));
            _connectionString = _inConfig.GetConnectionString("JustTickItConnection");
        }

        [Fact]
        //tester at kun en ordre kan oprettes, når to samtidige requests forsøger at reservere samme seats
        public async Task OnlyOneOrderSucceeds()
        {
            //Arrange
            int customerId = 1;
            int pItemId = 1;
            decimal totalAmount = 100;
            int testSeat = 1;

            var seatNumbers = new List<int> { testSeat };

            //Rydder op i DB før testen køres, så vi sikrer at der er et ledigt seat at køre testen på
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();

                string deleteTickets = @"DELETE FROM Ticket WHERE seatNO = @seatNo AND pItemId = @pItemId";
                using (SqlCommand cmd = new SqlCommand(deleteTickets, con))
                {
                    cmd.Parameters.AddWithValue("@seatNo", testSeat);
                    cmd.Parameters.AddWithValue("@pItemId", pItemId);
                    cmd.ExecuteNonQuery();
                }
            }


            //Act
            //starter paralelle ordreoprettelser 
            var task1 = Task.Run(() => _orderAccess.CreateOrderWithTickets(customerId, totalAmount, pItemId, seatNumbers));
            var task2 = Task.Run(() => _orderAccess.CreateOrderWithTickets(customerId, totalAmount, pItemId, seatNumbers));

            //afventer begge tasks for at måle succes/failure
            var results = await Task.WhenAll(task1, task2);
            //tæller hvor mange ordreoprettelser der lykkedes og fejlede
            int successCount = results.Count(r => r);
            int failCount = results.Count(r => !r);


            //Assert
            Assert.Equal(1, successCount);
            Assert.Equal(1, failCount);
        }

    }
}
