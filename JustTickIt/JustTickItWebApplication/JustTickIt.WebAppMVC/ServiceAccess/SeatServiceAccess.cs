using JustTickIt.WebAppMVC.Models;
using Microsoft.AspNetCore.WebUtilities;
using Newtonsoft.Json;
using System.Diagnostics;

namespace JustTickIt.WebAppMVC.ServiceAccess
{
    public class SeatServiceAccess : ServiceConnection, ISeatServiceAccess
    {
        // Constructor der initialiserer forbindelse til Seat API
        public SeatServiceAccess(IConfiguration config, IHttpContextAccessor accessor)
    : base(config["ServiceUrlToUse"], accessor)
        {
        }


        /// <summary>
        /// Henter enten alle seats eller et specifikt seat ud fra id.
        /// </summary>
        public async Task<IEnumerable<Seat>?> GetSeatsAsync(int id = -1)
        {

            IEnumerable<Seat>? seatsFromService = null;

            UseUrl = BaseUrl + "/api/Seats";

            // Tjekker om der skal hentes ét specifikt seat
            bool oneSeatById = (id > 0);

            if (oneSeatById)
            {
                UseUrl += "/" + id;
            }

            try
            {
                var ServiceResponse = await CallServiceGetAsync();

                if (ServiceResponse != null && ServiceResponse.IsSuccessStatusCode)
                {
                    if (ServiceResponse.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        string responseData = await ServiceResponse.Content.ReadAsStringAsync();

                        // Mapper ét seat hvis id er angivet
                        if (oneSeatById)
                        {
                            Seat? foundSeat = JsonConvert.DeserializeObject<Seat>(responseData);

                            if (foundSeat != null)
                            {
                                seatsFromService = new List<Seat> { foundSeat };
                            }

                        }
                        else
                        {
                            // Mapper liste af seats
                            seatsFromService = JsonConvert.DeserializeObject<List<Seat>>(responseData);
                        }
                    }
                    else if (ServiceResponse.StatusCode == System.Net.HttpStatusCode.NoContent)
                    {
                        // Returnerer tom liste hvis ingen seats findes
                        seatsFromService = new List<Seat>();
                    }
                }
                else
                {

                    Debug.WriteLine("Error: Http status code not in 200-range");
                }

            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error: " + ex);
                seatsFromService = null;
            }
            return seatsFromService;
        }

        /// <summary>
        /// Henter seats baseret på en liste af seat ids.
        /// </summary>
        public async Task<List<BaseSeatViewModel>?> GetSeatsByIdsAsync(List<int> ids)
        {
            if (ids == null || ids.Count == 0)
                return new List<BaseSeatViewModel>();

            // Byg querystring: ?ids=1&ids=2&ids=3
            var query = ids.Select(id => new KeyValuePair<string, string>("ids", id.ToString()));
            UseUrl = QueryHelpers.AddQueryString(BaseUrl + "/api/seats", query);

            try
            {
                var response = await CallServiceGetAsync();

                if (response != null && response.IsSuccessStatusCode)
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        string json = await response.Content.ReadAsStringAsync();
                        return JsonConvert.DeserializeObject<List<BaseSeatViewModel>>(json);
                    }
                    else if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
                    {
                        return new List<BaseSeatViewModel>();
                    }
                }

                Debug.WriteLine("Error: Http status code not in 200-range");
                return null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error: " + ex);
                return null;
            }

        }

        /// <summary>
        /// Henter alle seats tilknyttet et performance item.
        /// </summary>
        public async Task<List<BaseSeatViewModel>?> GetSeatsForPerformancItemAsync(int performanceItemId)
        {
            UseUrl = BaseUrl + $"/api/performanceitems/{performanceItemId}/seats";

            try
            {
                var response = await CallServiceGetAsync();

                if (response != null && response.IsSuccessStatusCode)
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        // Mapper JSON response til liste af seats
                        string json = await response.Content.ReadAsStringAsync();
                        return JsonConvert.DeserializeObject<List<BaseSeatViewModel>>(json);
                    }
                    else if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
                    {
                        // Returnerer tom liste hvis ingen seats findes
                        return new List<BaseSeatViewModel>();
                    }
                }

                Debug.WriteLine("Error: Http status code not in 200-range");
                return null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error: " + ex);
                return null;
            }
        }


    }
}