namespace JustTickIt.DataAccess.Model
{

    public class Customer : User
    {
        public int Id { get; set; }

        // Constructor med id, bruges til GetById metoden og bruges også i CustomerDTOConvert klassen 
        public Customer(int inId, string inName, string inMail, string inPhone)
            : base(inName, inMail, inPhone)
        {
            Id = inId;
        }

        public Customer(int inId)
        {
            Id = inId;
        }

        // Constructor uden id, bruges til GetAll metoden og bruges også i CustomerDTOConvert klassen
        public Customer() { }

        // Constructor bruges til a oprette en bruger med Name og Email
        public Customer(string inName, string inMail, string? inPhone = null) : base(inName, inMail, inPhone)
        {
            Customer customer = new Customer();
        }

    }
}
