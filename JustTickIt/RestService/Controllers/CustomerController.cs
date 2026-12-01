using JustTickIt.DataAccess.Model;
using JustTickIt.RestService.BusinessLogic;
using JustTickIt.RestService.BusinessLogic.Jwt;
using JustTickIt.RestService.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JustTickIt.RestService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerLogic _customerLogic;
        private readonly IOrderLogic _orderLogic;
        private readonly AuthenticatorLogic _authenticatorLogic;

        // Constructor with Dependency Injection
        public CustomersController(ICustomerLogic CustomerLogic, IOrderLogic orderLogic, AuthenticatorLogic authenticatorLogic)
        {
            _customerLogic = CustomerLogic;
            _orderLogic = orderLogic;
            _authenticatorLogic = authenticatorLogic;
        }

        // URL: api/customers
        [HttpGet]
        public ActionResult<IEnumerable<CustomerDTO>> GetCustomersAll()
       
        
        {
            ActionResult<IEnumerable<CustomerDTO>> foundReturn;
            // retrieve data - converted to DTO
            try { 
            IEnumerable<CustomerDTO?>? foundCustomers = _customerLogic.GetAll();
            // evaluate
            if (foundCustomers != null && foundCustomers.Any())
            {
                foundReturn = Ok(foundCustomers);           // Statuscode 200
            }
            else
            {
                foundReturn = new StatusCodeResult(204); // StatusCode 204 - ok but no content
            }
        }
            catch
                {
                    foundReturn = new StatusCodeResult(500);       // Internal server error
                }
            // send response back to client
            return foundReturn;
        }

        // URL: api/customers/{id} henter en bestemt customers info
        [HttpGet("{customerId}")]
        public ActionResult<CustomerDTO> GetCustomerById(int customerId)
        {
            ActionResult<CustomerDTO> foundReturn;
            // retrieve data - converted to DTO
            CustomerDTO? foundCustomer = _customerLogic.GetById(customerId);
            // evaluate
            if (foundCustomer != null)
            {
                if (customerId > 0)
                {
                    foundReturn = Ok(foundCustomer);             // Statuscode 200
                }
                else
                {
                    foundReturn = new StatusCodeResult(204);    // Ok, but no content
                }
            }
            else
            {
                foundReturn = new StatusCodeResult(500);       // Internal server error
            }
            // send response back to client
            return foundReturn;
        }

        [HttpGet("{customerId}/orders")]
        public ActionResult<IEnumerable<OrderDTO>> GetOrdersForCustomer(int customerId)
        {

            var orders = _orderLogic.GetOrdersByCustomerId(customerId);

            return Ok(orders);
        }
    }
}