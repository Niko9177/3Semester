using JustTickIt.WebAppMVC.Models;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Net;

namespace JustTickIt.WebAppMVC.ServiceAccess
{
    public class CustomerServiceAccess : ServiceConnection, ICustomerServiceAccess
    {

        public CustomerServiceAccess(IConfiguration inConfiguration, IHttpContextAccessor accessor) : base(inConfiguration["ServiceUrlToUse"], accessor)
        {
        }



        public async Task<IEnumerable<CustomerViewModel>> GetCustomersAsync(int id = -1)
        {
            IEnumerable<CustomerViewModel> customersFromService = new List<CustomerViewModel>();

            UseUrl = BaseUrl + "/api/customers";
            bool oneCustomerById = (id > 0);
            if (oneCustomerById)
            {
                UseUrl += "/" + id;
            }
            try
            {
                var serviceResponse = await base.CallServiceGetAsync();
                if (serviceResponse != null && serviceResponse.IsSuccessStatusCode)
                {
                    if (serviceResponse.StatusCode == HttpStatusCode.OK)
                    {
                        string responseData = await serviceResponse.Content.ReadAsStringAsync();
                        if (oneCustomerById)
                        {
                            CustomerViewModel? foundCustomer = JsonConvert.DeserializeObject<CustomerViewModel>(responseData);
                            if (foundCustomer != null)
                            {
                                customersFromService = new List<CustomerViewModel> { foundCustomer };
                            }
                        }
                        else
                        {
                            customersFromService = JsonConvert.DeserializeObject<List<CustomerViewModel>>(responseData);
                        }
                    }
                    else if (serviceResponse.StatusCode == HttpStatusCode.NoContent)
                    {
                        customersFromService = new List<CustomerViewModel>();
                    }
                }
                else
                {
                    Debug.WriteLine("Error: HTTP statuscode not in 200-Range");
                    customersFromService = new List<CustomerViewModel>();
                }
            }
            catch (Exception exc)
            {
                Debug.WriteLine("Error: " + exc.ToString());
                customersFromService = new List<CustomerViewModel>();
            }
            return customersFromService;
        }
    }
}