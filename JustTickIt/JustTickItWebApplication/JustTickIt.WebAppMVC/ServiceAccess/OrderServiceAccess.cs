using JustTickIt.WebAppMVC.Models;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Net;

namespace JustTickIt.WebAppMVC.ServiceAccess
{
    public class OrderServiceAccess : ServiceConnection, IOrderServiceAccess
    {

        public OrderServiceAccess(IConfiguration config, IHttpContextAccessor accessor) : base(config["ServiceUrlToUse"], accessor)
        {
        }

        public async Task<IEnumerable<Order>?> GetOrdersAsync(int id = -1)
        {
            IEnumerable<Order>? ordersFromService = null;

            // Call the service to get the orders

            UseUrl = BaseUrl + "/api/orders";

            bool oneOrderById = (id > 0);
            if (oneOrderById)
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

                        if (oneOrderById)
                        {
                            Order? foundOrder = JsonConvert.DeserializeObject<Order>(responseData);
                            if (foundOrder != null)
                            {
                                ordersFromService = new List<Order> { foundOrder };
                            }
                        }
                        else
                        {
                            ordersFromService = JsonConvert.DeserializeObject<List<Order>>(responseData);

                        }


                    }
                    else if (serviceResponse.StatusCode == HttpStatusCode.NoContent)
                    {
                        ordersFromService = new List<Order>();
                    }
                }


                else
                {
                    Debug.WriteLine("Error: Http status code not in 200-rane");
                }
            }
            catch (Exception exc)
            {
                Debug.WriteLine(" error : " + exc);
                ordersFromService = null;

            }
            return ordersFromService;
        }

        /// <summary>
        /// Opretter en ny ordre via Post på Orders og returnerer det oprettede ordre-id.
        /// </summary>
        public async Task<int?> CreateOrderAsync(CreateOrder order)
        {
            UseUrl = BaseUrl + "/api/orders";

            try
            {
                // Konverterer order objekt til JSON format
                string json = JsonConvert.SerializeObject(order);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
                var response = await CallServicePostAsync(content);

                // Returnerer null hvis request fejler/rollerback
                if (response == null || !response.IsSuccessStatusCode)
                    return null;

                // Læser response og returnerer ordre-id hvis success
                string responseJson = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<int>(responseJson);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error: " + ex);
                return null;
            }
        }


    }
}
