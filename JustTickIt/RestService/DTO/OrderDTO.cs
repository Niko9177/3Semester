namespace JustTickIt.RestService.DTO
{
    public class OrderDTO
    {
       public int OrderId {  get; set; }
        public int CustomerId {  get; set; }
        public DateOnly OrderDate {  get; set; }
        public decimal TotalAmount {  get; set; }
        public List<TicketDTO> Tickets { get; set; }
        }
    }
