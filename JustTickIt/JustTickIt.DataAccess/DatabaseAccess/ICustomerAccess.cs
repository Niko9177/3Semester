using JustTickIt.DataAccess.Model;
using System.Timers;


namespace JustTickIt.DataAccess.DatabaseAccess
{
    public interface ICustomerAccess
    {
        IEnumerable<Customer>? GetCustomerAll();
        Customer? GetCustomerById(int targetId);
        int CreateCustomer(Customer customerToAdd);

        // NotImplemented
        bool DeleteCustomerById(int id);
        bool UpdateCustomer(Customer customerToUpdate);
    }
}
