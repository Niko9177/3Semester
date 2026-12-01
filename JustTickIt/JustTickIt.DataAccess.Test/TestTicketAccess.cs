using JustTickIt.DataAccess.DatabaseAccess;
using JustTickIt.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Transactions;

namespace JustTickIt.DataAccess.Test
{
    public class TestTicketAccess
    {
        private IConfiguration _inConfig;
        private readonly ITestOutputHelper _xUnitOut;
        private TicketAccess _ticketAccess;
        private OrderAccess _orderAccess;


        public TestTicketAccess(ITestOutputHelper output)
        {

            _xUnitOut = output;
            _inConfig = ConfigurationHelper.GetIConfigurationRoot();
            _ticketAccess = new TicketAccess(_inConfig);
            _orderAccess = new OrderAccess(_inConfig, _ticketAccess);

        }

        [Fact]
        //tester GetAllTickets returnere mindst en ticket fra db
        public void OkGetTicketAll()
        {
            // Arrange 
            bool anyTickes = false;

            // Act
            IEnumerable<Ticket>? foundTickets = _ticketAccess.GetAllTickets();
            if (foundTickets != null && foundTickets.Count() > 0)
            {
                anyTickes = true;
            }

            //Assert 
            Assert.True(anyTickes);
        }

        [Fact]
        //tester GetAllTickets indeholder nye tickets
        public void GetAllTickets_ShouldHaveNewCreatedTicket()
        {
            using (var scope = new TransactionScope())
            {
                // Arrange
                int orderId = _orderAccess.CreateOrder(1, 800);
                int ticketId = _ticketAccess.CreateTicket(1, 8, orderId);

                // Act
                var allTickets = _ticketAccess.GetAllTickets();

                // Assert
                Assert.Contains(allTickets, t => t.TicketId == ticketId);
            }
        }

        [Fact]
        //tester GetTicketById henter ticket på id(ticket som bliver oprettet i testen)
        public void OkGetTicketExistingId()
        {
            using (var scope = new TransactionScope())
            {
                //Arrange
                int orderId = _orderAccess.CreateOrder(1, 800);
                int ticketId = _ticketAccess.CreateTicket(2, 8, orderId);

                //Act 
                Ticket? foundTicket = _ticketAccess.GetTicketById(ticketId);

                //Assert
                Assert.NotNull(foundTicket);
                Assert.Equal(ticketId, foundTicket.TicketId);
            }
        }

        [Fact]
        //tester GetTicketById returner null når ticket ikke findes
        public void OKGetTicketByNonExist()
        {
            //ARRANGE
            int targetId = -999;

            //ACT 
            Ticket? foundTicket = _ticketAccess.GetTicketById(targetId);
            //ASSERT
            Assert.Null(foundTicket);
        }

        [Fact]
        //tester CreateTicket kaster SQL fejl hvis orderId(FK) ikke findes
        public void CreateTicket_ShouldFail_WhenOrderDoesNotExist()
        {
            // Arrange
            int invalidOrderId = -1;

            // Act + Assert
            Assert.Throws<SqlException>(() =>
                _ticketAccess.CreateTicket(1, 1, invalidOrderId)
            );
        }

        [Fact]
        //tester GetTicketsByOrderId returener de tickets, der tilhører en bestemt order
        public void GetTicketsByOrderId_ShouldReturnTicketsForOrder()
        {
            using (var scope = new TransactionScope())
            {
                // Arrange
                int orderId = _orderAccess.CreateOrder(1, 800);
                int t1 = _ticketAccess.CreateTicket(4, 8, orderId);
                int t2 = _ticketAccess.CreateTicket(5, 8, orderId);

                // Act
                var tickets = _ticketAccess.GetTicketsByOrderId(orderId);

                // Assert
                Assert.Equal(2, tickets.Count());
                Assert.Contains(tickets, t1 => t1.SeatNo == 4 && t1.PItemId == 8 && t1.OrderId == orderId);
                Assert.Contains(tickets, t2 => t2.SeatNo == 5 && t2.PItemId == 8 && t2.OrderId == orderId);
            }
        }
    }
}
