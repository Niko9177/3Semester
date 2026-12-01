using JustTickIt.DataAccess.DatabaseAccess;
using JustTickIt.DataAccess.Model;
using Microsoft.Extensions.Configuration;

namespace JustTickIt.DataAccess.Test
{
    public class TestPerformanceItem
    {
        private IConfiguration _inConfig;
        private readonly ITestOutputHelper _xUnitOut;
        private IPerformanceItemAccess _performanceItemAccess;

        public TestPerformanceItem(ITestOutputHelper output)
        {
            _xUnitOut = output;
            _inConfig = ConfigurationHelper.GetIConfigurationRoot();
            _performanceItemAccess = new PerformanceItemAccess(_inConfig);
        }

        [Fact]
        //tester at en performance med eksistrende id kan hentes
        public void OkGetPerformanceItemWithExistingId()
        {
            // Arrange
            int targetId = 1;
            int foundId = -1;

            // Act
            PerformanceItem? foundItem = _performanceItemAccess.GetPerformanceItemById(targetId);
            if (foundItem is not null)
            {
                foundId = foundItem.PerformanceItemId;
            }
            // Assert
            Assert.Equal(targetId, foundId);
        }
    }
}
