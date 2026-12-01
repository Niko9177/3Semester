using JustTickIt.RestService.BusinessLogic;
using JustTickIt.RestService.BusinessLogic.Jwt;
using JustTickIt.RestService.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JustTickIt.RestService.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class AdminsController : ControllerBase
    {
        private readonly IAdminLogic _adminLogic;
        private readonly AuthenticatorLogic _authenticatorLogic;

        // Constructor with Dependency Injection
        public AdminsController(IAdminLogic Adminlogic, AuthenticatorLogic authenticatorLogic)
        {
            _adminLogic = Adminlogic;
            _authenticatorLogic = authenticatorLogic;
        }

        // URL: api/admins/{id} henter en bestemt admins information. Det er dog blokkeret af authorize så utilegnet adgang bliver nægtet.
        [Authorize]
        [HttpGet("{adminId}")]
        public async Task<ActionResult<AdminDTO>> GetAdminById(int adminId)
        {
            ActionResult<AdminDTO> foundReturn;
            // retrieve data - converted to DTO
            AdminDTO? foundAdmin = await _adminLogic.GetAdminById(adminId);
            // evaluate
            if (foundAdmin != null)
            {
                if (adminId > 0)
                {
                    foundReturn = Ok(foundAdmin);             // Statuscode 200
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
            return foundReturn;
        }

        [AllowAnonymous]
        [HttpPost("{adminId}/token")]
        public IActionResult GetToken(int adminId)
        {
            var dto = new CustomerDTO { Id = adminId };
            var token = _authenticatorLogic.UserValidate(adminId);
            return Ok(new { token });
        }
    }
}
