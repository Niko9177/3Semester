using JustTickIt.DataAccess.DatabaseAccess;
using Microsoft.AspNetCore.Mvc;

namespace JustTickIt.RestService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class SeatsController : ControllerBase
    {

        private readonly ISeatAccess _seataccess;

        public SeatsController(ISeatAccess seataccess)
        {
            _seataccess = seataccess;
        }

        [HttpGet]
        //hvis api'en har ingen filtrerings id'er returneres alle seats 
        public IActionResult GetSeats([FromQuery] List<int?> ids)
        {
            if (ids == null || ids.Count == 0)
            {
                var allSeats = _seataccess.GetAllSeats();
                return Ok(allSeats);
            }
            var filteredSeats = _seataccess.GetSeatsByIds(ids);
            if (filteredSeats.Any())
            {
                return Ok(filteredSeats);
            }
            else
            {
                return NoContent();
            }
        }
    }
}