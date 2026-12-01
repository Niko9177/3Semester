using System.Numerics;
using System.Xml.Linq;

namespace JustTickIt.RestService.DTO
{
    public class CustomerDTO
    {
        public CustomerDTO() { }


        // Constructor med id, bruges til GetById metoden
        public CustomerDTO(int? id, string? inName, string? inMail, string? inPhone) 
        {
            Id = id;
            Name = inName;
            Mail = inMail;
            Phone = inPhone;  
        }

        // Constructor uden id, bruges til GetAll metoden
        public CustomerDTO(string? inName, string? inMail, string? inPhone)
        {
            Name = inName;
            Mail = inMail;
            Phone = inPhone;
        }

        public int? Id { get; set; }
        public string? Name { get; set; }
        public string? Mail { get; set; }
        public string? Phone { get; set; }











    }
}




