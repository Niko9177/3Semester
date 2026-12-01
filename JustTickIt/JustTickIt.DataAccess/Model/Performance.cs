namespace JustTickIt.DataAccess.Model
{
    public class Performance
    {
        public Performance() { }

        public Performance(string inTitle, decimal inBasisPrice, string inDescription)
        {

            Title = inTitle;
            BasisPrice = inBasisPrice;
            Description = inDescription;
        }
        public int PerformanceId { get; set; }
        public string Title { get; set; }
        public decimal BasisPrice { get; set; }
        public string Description { get; set; }

    }
}
