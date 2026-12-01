using JustTickIt.WebAppMVC.Models;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Net;

namespace JustTickIt.WebAppMVC.ServiceAccess
{
    public class TicketServiceAccess : ServiceConnection, ITicketServiceAccess
    {

        // Constructor der modtager config + HttpContext
        // base(config["ServiceUrlToUse"], accessor) kommer fra ServiceConnection (arver fælles HTTP logik)
        public TicketServiceAccess(IConfiguration config, IHttpContextAccessor accessor)
           : base(config["ServiceUrlToUse"], accessor)
        {
        }

        // Metode til at hente tickets (alle eller én specifik)
        public async Task<IEnumerable<TicketViewModel>?> GetTicketsAsync(int id = -1)
        {
            // midlertidig liste til data fra API
            IEnumerable<Ticket>? ticketsFromService = null;

            // Base endpoint
            UseUrl = BaseUrl + "/api/tickets";

            bool oneTicketById = (id > 0);
            if (oneTicketById)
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

                        if (oneTicketById)
                        {
                            // Deserializer en enkelt ticket
                            Ticket? foundTicket =
                                JsonConvert.DeserializeObject<Ticket>(responseData);

                            if (foundTicket != null)
                            {
                                ticketsFromService =
                                    new List<Ticket> { foundTicket };
                            }
                        }
                        else
                        {
                            // Deserializer liste af tickets
                            ticketsFromService =
                                JsonConvert.DeserializeObject<List<Ticket>>(responseData);
                        }
                    }
                    else if (serviceResponse.StatusCode == HttpStatusCode.NoContent)
                    {
                        ticketsFromService = new List<Ticket>();
                    }
                }
                else
                {
                    Debug.WriteLine("Error: HTTP status code not in 200-range");
                }
            }
            catch (Exception exc)
            {
                // Logger exception til konsollen (fx problemer med forbindelse etc.)
                Debug.WriteLine("Error: " + exc);
                ticketsFromService = null;
            }

            return (IEnumerable<TicketViewModel>?)ticketsFromService;
        }
    }
}
