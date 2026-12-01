using JustTickIt.RestService.DTO;

namespace JustTickIt.RestService.BusinessLogic
{
    public interface ICustomerLogic
    {
        IEnumerable<CustomerDTO?>? GetAll();
        CustomerDTO? GetById(int id);
    }
}
