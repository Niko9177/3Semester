using Microsoft.AspNetCore.Mvc;
using JustTickIt.RestService.BusinessLogic;
using JustTickIt.RestService.DTO;

namespace JustTickIt.RestService.Controllers
{
    [Route("api/sections")]
    [ApiController]
    public class SectionController : ControllerBase
    {
        private readonly ISectionLogic _sectionLogic;

        public SectionController(ISectionLogic sectionLogic)
        {
            _sectionLogic = sectionLogic;
        }

        [HttpGet] //api/sections
        public IActionResult GetAll()
        {
            var sections = _sectionLogic.GetAllSections();

            return Ok(sections);
        }

        [HttpGet("{id}")] //api/sections/2
        public IActionResult GetSectionById(int id)
        {
            var section = _sectionLogic.GetSectionById(id);

            if (section == null)
                return NotFound();

            return Ok(section);
        }
    }

}
