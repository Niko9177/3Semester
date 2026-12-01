using JustTickIt.WebAppMVC.Models;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Net;

namespace JustTickIt.WebAppMVC.ServiceAccess
{
    public class PerformanceItemServiceAccess : ServiceConnection, IPerformanceItemServiceAccess
    {
        public PerformanceItemServiceAccess(IConfiguration config, IHttpContextAccessor accessor)
            : base(config["ServiceUrlToUse"], accessor)
        {
        }

        // Notice the possible types of return values
        public async Task<IEnumerable<PerformanceItem>?> GetPerformanceItemsAsync(int performanceId = -1)
        {
            IEnumerable<PerformanceItem>? itemsFromService = null;

            UseUrl = BaseUrl + "/api/performanceitems";

            if (performanceId > 0)
            {
                UseUrl = BaseUrl + "/api/performances/" + performanceId + "/performanceItems";
            }
            else
            {
                UseUrl = BaseUrl + "/api/performanceitems";
            }

            try
            {
                var serviceResponse = await CallServiceGetAsync();

                if (serviceResponse != null && serviceResponse.IsSuccessStatusCode)
                {
                    string responseData = await serviceResponse.Content.ReadAsStringAsync();

                    if (serviceResponse.StatusCode == HttpStatusCode.OK)
                    {
                        itemsFromService = JsonConvert.DeserializeObject<List<PerformanceItem>>(responseData);

                    }
                    else if (serviceResponse.StatusCode == HttpStatusCode.NoContent)
                    {
                        itemsFromService = new List<PerformanceItem>();
                    }
                }
            }
            catch
            {
                itemsFromService = new List<PerformanceItem> () ;
            }

            return itemsFromService;
        }

        /// <summary>
        /// Henter et specifikt performance item ud fra dets id.
        /// </summary>
        public async Task<PerformanceItem?> GetPerformanceItemByIdAsync(int performanceItemId)
        {
            // Kalder endpoint til specifikt performance item
            UseUrl = BaseUrl + "/api/performanceitems/" + performanceItemId;

            var response = await CallServiceGetAsync();

            if (response == null || !response.IsSuccessStatusCode)
                return null;

            // Læser og mapper JSON response til PerformanceItem
            string json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<PerformanceItem>(json);
        }

    }
}