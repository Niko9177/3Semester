using JustTickIt.DataAccess.DatabaseAccess;
using JustTickIt.DataAccess.Model;
using Microsoft.Extensions.Configuration;

namespace JustTickIt.DataAccess.Test
{
    public class TestGetCustomersInSystem
    {
        private IConfiguration _inConfig;
        private readonly ITestOutputHelper _xUnitOut;
        private ICustomerAccess _customerAccess;

        public TestGetCustomersInSystem(ITestOutputHelper output)
        {
            _xUnitOut = output;
            _inConfig = ConfigurationHelper.GetIConfigurationRoot();
            _customerAccess = new CustomerAccess(_inConfig);
        }


        [Fact]
        //tester at en eksisterende kunde kan hentes korrekt via GetCustomerById
        public void OkGetCustomerByExistingId()
        {
            // Arrange
            int existingId = 1;

            // Act
            Customer? foundCustomer = _customerAccess.GetCustomerById(existingId);

            // Assert
            Assert.NotNull(foundCustomer);
            Assert.Equal(existingId, foundCustomer!.Id);

            Assert.False(string.IsNullOrEmpty(foundCustomer.Name));
            Assert.False(string.IsNullOrEmpty(foundCustomer.Mail));
            Assert.False(string.IsNullOrEmpty(foundCustomer.Phone));
        }

        [Fact]
        //tester at GetCustomerAll returnerer mindst en eksisterende kunde
        public void OkGetCustomerAllWithExistingId()
        {

            // Arrange
            bool validCustomers = false;

            // Act
            IEnumerable<Customer>? foundCustomers = _customerAccess.GetCustomerAll();
            if (foundCustomers is not null && foundCustomers.Count() > 0)
            {
                validCustomers = true;
            }

            // Assert
            Assert.True(validCustomers);
        }
    }
}
