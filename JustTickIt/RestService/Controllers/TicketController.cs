using Microsoft.AspNetCore.Mvc;
using JustTickIt.RestService.BusinessLogic;
using JustTickIt.RestService.DTO;

namespace JustTickIt.RestService.Controllers
{
    [Route("api/tickets")]
    [ApiController]
    public class TicketController : ControllerBase
    {
        private readonly ITicketLogic _ticketLogic;

        //Constructor med Dependency Injection
        public TicketController(ITicketLogic ticketLogic)
        {
            _ticketLogic = ticketLogic;
        }

        //URL: api/tickets
        [HttpGet]
        public ActionResult<IEnumerable<TicketDTO>> GetAllTickets()
        {
            ActionResult<IEnumerable<TicketDTO>> foundReturn;

            //Hent data som er konverteret til DTO
            IEnumerable<TicketDTO>? foundTicket = _ticketLogic.GetAllTickets();

            //Evaluate
            if (foundTicket != null)
            {
                if (foundTicket.Count() > 0)
                {
                    foundReturn = Ok(foundTicket); //Status code 200, Success
                }
                else
                {
                    foundReturn = new StatusCodeResult(204); //Ok, men intet data
                }
            }
            else
            {
                foundReturn = new StatusCodeResult(500); //Internal server error
            }

            //Sender respons til client
            return foundReturn;
        }


        [HttpGet]
        [Route("{id}")]
        public ActionResult<TicketDTO?> GetTicketById(string id) {  //Vi sætter id til at være string for at forvente en fejl
            ActionResult<TicketDTO?> foundReturn = BadRequest();    //Status code 400, fejl
            bool inputIsAnInt = int.TryParse(id, out int idInt);
            if (inputIsAnInt)
            {
                //Hent data som er konverteret til DTO
                TicketDTO? foundTicket = _ticketLogic.GetTicketById(idInt);
                if (foundTicket != null)
                {
                    foundReturn = new StatusCodeResult(204); //StatusCode 204 - ok but no content
                    if (foundTicket.TicketId > 0)
                    {
                        foundReturn = Ok(foundTicket);
                    } //Status code 200, Success
                }
            }
            else
            {
                foundReturn = new StatusCodeResult(500); //Internal server error
            }


            //Sender respons til client
            return foundReturn;
        }

        //URL: /order/{orderId}
        [HttpGet]
        [Route("orders/{orderId}")]
        public ActionResult<List<TicketDTO>> GetTicketsByOrderId(int orderId)
        {
            var tickets = _ticketLogic.GetTicketsByOrderId(orderId);

            if (tickets == null || tickets.Count == 0)
                return NotFound($"No tickets found for order {orderId}");

            return Ok(tickets);
        }



    }
}

