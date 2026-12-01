using JustTickIt.DataAccess.Model;
using JustTickIt.RestService.BusinessLogic;
using JustTickIt.RestService.DTO;
using Microsoft.AspNetCore.Mvc;

[Route("api/performanceitems")]
[ApiController]
public class PerformanceItemsController : ControllerBase
{
    private readonly IPerformanceItemLogic _performanceItemLogic;

    //constructor med Dependency Injection.
    public PerformanceItemsController(IPerformanceItemLogic performanceItemLogic)
    {
        _performanceItemLogic = performanceItemLogic;
    }

    // URL: api/performanceitems
    [HttpGet]
    public ActionResult<IEnumerable<PerformanceItemDTO>> GetPerformanceItemsAll()
    {
        ActionResult<IEnumerable<PerformanceItemDTO>> foundReturn;
        // retrieve data - converted to DTO
        try
        {
            IEnumerable<PerformanceItemDTO?>? foundPerformanceItems = _performanceItemLogic.GetAll();
            // evaluate
            if (foundPerformanceItems != null && foundPerformanceItems.Any())
            {
                foundReturn = Ok(foundPerformanceItems);           // Statuscode 200
            }
            else
            {
                foundReturn = new StatusCodeResult(204); // StatusCode 204 - ok but no content
            }
        }
        catch
        {
            foundReturn = new StatusCodeResult(500);       // Internal server error
        }
        // send response back to client
        return foundReturn;
    }

    // URL: /performanceitems/{performanceItemId}
    [HttpGet("{performanceItemId}")]
    public ActionResult<PerformanceItemDTO> GetPerformanceItemById(int performanceItemId)
    {
        ActionResult<PerformanceItemDTO> foundReturn;
        // modtager data - til DTO
        PerformanceItemDTO? foundPerformanceItem = _performanceItemLogic.GetById(performanceItemId);
        // evaluate
        if (foundPerformanceItem != null)
        {
            if (performanceItemId > 0)
            {
                foundReturn = Ok(foundPerformanceItem);     // Statuscode 200
            }
            else
            {
                foundReturn = new StatusCodeResult(204);    // Ok, but no content
            }
        }
        else
        {
            foundReturn = new StatusCodeResult(500);       // Internal server error
        }
        // send response back to client
        return foundPerformanceItem;
    }

    // URL: /performanceitems/{id}/seats
    [HttpGet("{performanceItemId}/seats")]
    public ActionResult<IEnumerable<SeatAvailabilityDTO>> GetbyPerformanceItemSeats(int performanceItemId)
    {
        IEnumerable<SeatAvailabilityDTO> seats =
            _performanceItemLogic.GetSeatsWithAvailability(performanceItemId);

        return Ok(seats);
    }
    // URL: api/performances/{performanceId}/performanceItems
    [HttpGet("~/api/performances/{performanceId}/performanceItems")]
    public ActionResult<IEnumerable<PerformanceItemDTO>> GetPerformanceItemsByPerformance(int performanceId)
    {
        try
        {
            var items = _performanceItemLogic.GetPerformanceItemsByPerformance(performanceId);

            if (!items.Any())
                return NoContent(); // 204

            return Ok(items); // 200
        }
        catch
        {
            return StatusCode(500);
        }
    }
}