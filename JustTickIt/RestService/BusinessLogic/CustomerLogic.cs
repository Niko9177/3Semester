using JustTickIt.DataAccess.DatabaseAccess;
using JustTickIt.DataAccess.Model;
using JustTickIt.RestService.DTO;

namespace JustTickIt.RestService.BusinessLogic
{
    public class CustomerLogic : ICustomerLogic
    {
        //Access til customer data i databasen
        private readonly ICustomerAccess _customerAccess;

        public CustomerLogic(ICustomerAccess inCustomerAccess)
        {
            _customerAccess = inCustomerAccess;
        }

        public IEnumerable<CustomerDTO?>? GetAll()
        {
            IEnumerable<CustomerDTO?>? foundDtos = null;

            //Angiver at DTO skal indeholde Id
            bool withId = true;
            try
            {
                //Henter alle customers fra databsen
                IEnumerable<Customer>? foundCustomers = _customerAccess.GetCustomerAll();
                if (foundCustomers is not null)
                {
                    //Konverterer customers til DTO'er
                    foundDtos = ModelConvert.CustomerDTOConvert.GetCustomerDTOCollection(foundCustomers, withId);
                }
            }
            catch
            {
                foundDtos = null;
            }
            return foundDtos;
        }


        public CustomerDTO? GetById(int id)
        {
            CustomerDTO? foundDto = null;
            bool withId = true;
            try
            {
                Customer? foundCustomer = _customerAccess.GetCustomerById(id);

                if (foundCustomer != null)
                {
                    //Konverterer customer til DTO
                    foundDto = ModelConvert.CustomerDTOConvert.GetCustomerDTO(foundCustomer, withId);
                }
            }
            catch
            {
                foundDto = null;
            }

            return foundDto;
        }
    }
}

