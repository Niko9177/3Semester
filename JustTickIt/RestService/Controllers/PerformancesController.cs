using JustTickIt.RestService.BusinessLogic;
using JustTickIt.RestService.DTO;
using Microsoft.AspNetCore.Mvc;

namespace JustTickIt.RestService.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class PerformancesController : ControllerBase
    {

        private readonly IPerformanceLogic _performanceLogic;


        public PerformancesController(IPerformanceLogic performanceLogic)
        {

            _performanceLogic = performanceLogic;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var performances = _performanceLogic.GetPerformances();
            return Ok(performances);
        }

        //Get: api/performances/2
        [HttpGet("{performanceId}")]
        public IActionResult GetById(int performanceId)
        {
            var performance = _performanceLogic.GetPerformanceById(performanceId);
            if (performance == null)
            {
                return NotFound($"No performance found with id {performanceId}");
            }
            return Ok(performance);
        }

        // POST: api/performance
        [HttpPost]
        public IActionResult CreatePerformance([FromBody] PerformanceDTO performanceToAdd)
        {
            if (performanceToAdd == null)
            {
                return BadRequest("Performance data is null.");

            }

            var createdPerformance = _performanceLogic.CreatePerformance(performanceToAdd);

            if (createdPerformance == null)
            { 
                return BadRequest("Performance could not be created.");
            }
            return Ok(createdPerformance);
        }

    }
}