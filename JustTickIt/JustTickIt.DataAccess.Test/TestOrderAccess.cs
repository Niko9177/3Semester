
using JustTickIt.DataAccess.DatabaseAccess;
using JustTickIt.DataAccess.Model;
using Microsoft.Extensions.Configuration;

namespace JustTickIt.DataAccess.Test
{
    public class TestOrderAccess
    {
        private IConfiguration _inConfig;
        private readonly ITestOutputHelper _xUnitOut;
        private OrderAccess _orderAccess;
        private ITicketAccess _ticketAccess;

        public TestOrderAccess(ITestOutputHelper output)
        {
            _xUnitOut = output;
            _inConfig = ConfigurationHelper.GetIConfigurationRoot();
            _ticketAccess = new TicketAccess(_inConfig);
            _orderAccess = new OrderAccess(_inConfig, _ticketAccess);

        }

        [Fact]
        //tester at GetOrderAll returnerer mindst en eksistrende order
        public void OkGetOrderAll()
        {

            // Arrange
            bool anyOrders = false;

            // Act
            IEnumerable<Order>? foundOrders = _orderAccess.GetOrderAll();
            if (foundOrders != null && foundOrders.Count() > 0)
            {
                anyOrders = true;
            }

            // Assert
            Assert.True(anyOrders);
        }
        [Fact]
        //tester at en ordre med eksistrende id kan hentes
        public void OkGetOrderByExistingId()
        {

            // Arrange
            int targetId = 1;
            int foundId = -1;

            // Act
            Order? foundOrder = _orderAccess.GetOrderById(targetId);
            if (foundOrder is not null)
            {
                foundId = foundOrder.OrderId;
            }
            // Assert
            Assert.Equal(targetId, foundId);
        }

        [Fact]
        // tester at GetOrderById returner korrekt ordre for et anden eksistende id 
        public void OkGeOrderByExistIdWithNull()
        {
            // Arrange
            int targetId = 2;
            int foundId = -1;

            // Act
            Order? foundOrder = _orderAccess.GetOrderById(targetId);
            if (foundOrder != null)
            {
                foundId = foundOrder.OrderId;
            }
            // Assert
            Assert.Equal(targetId, foundId);
        }

        [Fact]
        //tester om den returnerer tom ordre, hvis orderId ikke eksisterer
        public void OkGetOrderByNonExist()
        {

            // Arrange
            int targetId = 1111;
            bool foundEmptyOrder = false;

            // Act
            Order? foundOrder = _orderAccess.GetOrderById(targetId);
            if (foundOrder != null && foundOrder.OrderId < 1)
            {
                foundEmptyOrder = true;
            }
            // Assert
            Assert.True(foundEmptyOrder);
        }

        [Fact]
        public void Dispose()
        {
            _orderAccess = null;
            _inConfig = null;
        }

    }
}
