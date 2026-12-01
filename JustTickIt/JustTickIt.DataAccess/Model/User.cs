namespace JustTickIt.DataAccess.Model
{
    public class User
    {
        public User() { }

        public User(int inId)
        {
            Id = inId;
        }

        public User(string inName, string inMail, string inPhone)
        {
            Name = inName;
            this.Mail = inMail;
            Phone = inPhone;
        }
        public int? Id { get; set; }
        public string? Name { get; set; }
        public string? Mail { get; set; }
        public string? Phone { get; set; }

    }
}
