using JustTickIt.WebAppMVC.Models;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Net;

namespace JustTickIt.WebAppMVC.ServiceAccess
{
    public class PerformanceServiceAccess : ServiceConnection, IPerformanceServiceAccess
    {
        public PerformanceServiceAccess(IConfiguration config, IHttpContextAccessor accessor)
            : base(config["ServiceUrlToUse"], accessor)
        {
        }

        public async Task<IEnumerable<Performance>?> GetPerformancesAsync(int id = -1)
        {
            IEnumerable<Performance>? performancesFromService = null;

            // Base URL
            UseUrl = BaseUrl + "/api/performances";

            bool onePerformanceById = (id > 0);
            if (onePerformanceById)
            {
                UseUrl += "/" + id;
            }

            try
            {
                var serviceResponse = await CallServiceGetAsync();

                if (serviceResponse != null && serviceResponse.IsSuccessStatusCode)
                {
                    if (serviceResponse.StatusCode == HttpStatusCode.OK)
                    {
                        string responseData = await serviceResponse.Content.ReadAsStringAsync();

                        if (onePerformanceById)
                        {
                            Performance? foundPerformance =
                                JsonConvert.DeserializeObject<Performance>(responseData);

                            if (foundPerformance != null)
                            {
                                performancesFromService =
                                    new List<Performance> { foundPerformance };
                            }
                        }
                        else
                        {
                            performancesFromService =
                                JsonConvert.DeserializeObject<List<Performance>>(responseData);
                        }
                    }
                    else if (serviceResponse.StatusCode == HttpStatusCode.NoContent)
                    {
                        performancesFromService = new List<Performance>();
                    }
                }
                else
                {
                    Debug.WriteLine("Error: HTTP status code not in 200-range");
                }
            }
            catch (Exception exc)
            {
                Debug.WriteLine("Error: " + exc);
                performancesFromService = null;
            }

            return performancesFromService;
        }
    }
}
