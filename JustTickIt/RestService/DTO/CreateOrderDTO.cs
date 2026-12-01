namespace JustTickIt.RestService.DTO
{
    public class CreateOrderDTO
    {
        public int CustomerId { get; set; }
        public decimal TotalAmount { get; set; }
        public List<CreateTicketDTO> Tickets { get; set; }
    }
}

