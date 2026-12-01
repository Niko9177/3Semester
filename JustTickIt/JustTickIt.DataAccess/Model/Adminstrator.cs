namespace JustTickIt.DataAccess.Model
{
    public class Adminstrator : User
    {
        public Adminstrator() { }
        // Constructor med id, bruges til GetById metoden og bruges også i AdminDTOConvert klassen 
        public Adminstrator(int inId, string inName, string inMail, string inPhone)
            : base(inName, inMail, inPhone)
        {
            Id = inId;
        }
        public Adminstrator(int Inid)
        {
            AdminId = Inid;
        }

        public int AdminId { get; set; }
    }
}
