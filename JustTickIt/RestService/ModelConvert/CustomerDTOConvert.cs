using JustTickIt.DataAccess.Model;
using JustTickIt.RestService.DTO;
using System.Reflection.Metadata.Ecma335;

namespace JustTickIt.RestService.ModelConvert
{
    public class CustomerDTOConvert
    {

        //Konverterer et Customer objekt til et CustomerDTO objekt
        public static CustomerDTO? GetCustomerDTO(Customer? inCustomer, bool withId = false)
        {
            if (inCustomer == null)
                return null;

            //Opretter DTO med ID hvis withId = true
            CustomerDTO dto;
            if (withId)
            {
                dto = new CustomerDTO(inCustomer.Id, inCustomer.Name, inCustomer.Mail, inCustomer.Phone);
            }
            else
            {
                dto = new CustomerDTO(inCustomer.Name, inCustomer.Mail, inCustomer.Phone);
            }
            return dto;
        }



        //Konverterer en liste af Customer objekter til DTO'er
        public static IEnumerable<CustomerDTO?>? GetCustomerDTOCollection(IEnumerable<Customer> foundCustomers, bool withId)
        {
            if (foundCustomers == null)
                return null;
            List<CustomerDTO?> dtoList = new List<CustomerDTO?>();

            foreach (Customer customer in foundCustomers)
            {
                CustomerDTO dto;

                if (withId)
                {
                    dto = new CustomerDTO(

                        customer.Id,
                        customer.Name,
                        customer.Mail,
                        customer.Phone

                        );

                }
                else
                {
                    dto = new CustomerDTO(
                        customer.Name,
                        customer.Mail,
                        customer.Phone

                        );
                } 
                
                dtoList.Add( dto );
                }

                return dtoList;
            }
        }
    }

