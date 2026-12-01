using Microsoft.Extensions.Configuration;

namespace JustTickIt.DataAccess.Test
{
    internal class ConfigurationHelper
    {

        // IConfigurationRoot entends IConfiguration
        internal static IConfigurationRoot GetIConfigurationRoot()
        {
            IConfigurationRoot configRoot = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .AddEnvironmentVariables()
                .Build();
            return configRoot;
        }

    }
}
