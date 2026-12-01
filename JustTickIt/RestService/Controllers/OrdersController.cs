using JustTickIt.RestService.BusinessLogic;
using JustTickIt.RestService.DTO;
using Microsoft.AspNetCore.Mvc;

namespace JustTickIt.RestService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class OrdersController : ControllerBase
    {
        private readonly IOrderLogic _orderLogic;

        //constructor med Dependency Injection.
        public OrdersController(IOrderLogic orderLogic)
        {
            _orderLogic = orderLogic;
        }

        //URL: api/orders 
        [HttpGet]
        public ActionResult<IEnumerable<OrderDTO>> GetOrdersAll()
        {
            ActionResult<IEnumerable<OrderDTO>> foundReturn;
            //hent data, konventer til DTO
            IEnumerable<OrderDTO?>? foundOrders = _orderLogic.GetOrderAll();

            if (foundOrders != null)
            {
                if (foundOrders.Count() > 0)
                {
                    foundReturn = Ok(foundOrders);                //statuscode 200
                }
                else
                {
                    foundReturn = new StatusCodeResult(204);    //Ok, men intet indhold
                }
            }
            else
            {
                foundReturn = new StatusCodeResult(500);        //server error 
            }
            //response tilbage til client 
            return foundReturn;
        }

        //URL f.eks : api/orders/1
        [HttpGet]
        [Route("{orderId}")]

        public ActionResult<OrderDTO?> GetOrderById(string orderId)
        {
            ActionResult<OrderDTO?> foundReturn = BadRequest();     //Statuscode 400
            bool inputIsAnInt = int.TryParse(orderId, out int idInt);
            if (inputIsAnInt)
            {
                //hent data, konventer til DTO
                OrderDTO? foundOrder = _orderLogic.GetOrderById(idInt);
                if (foundOrder != null)
                {

                    foundReturn = new StatusCodeResult(204);        //ok, men intet indhold 
                    if (foundOrder.OrderId > 0)
                    {
                        foundReturn = Ok(foundOrder);               //statuscode 200 
                    }
                }
                else
                {
                    foundReturn = new StatusCodeResult(500);        //server error 
                }
            }
            //resonse tilbage til client 
            return foundReturn;
        }

        //opret ny ordre 
        //api/orders
        [HttpPost]
        public ActionResult<OrderDTO> CreateOrder([FromBody] CreateOrderDTO postDto)
        {

            if (postDto == null)

                return BadRequest("CreateOrderDTO was null");
            //opret ordre + tickets og få hele ordren tilbage som DTO
            OrderDTO createdOrder  = _orderLogic.CreateOrderWithTickets(postDto);

            if (createdOrder == null)

            return StatusCode(500, "Kunne ikke oprette ordren - et eller flere sæder er reserveret");

            //returner hele ordren m tickets
            return Ok(createdOrder.OrderId);

        }

    }
}