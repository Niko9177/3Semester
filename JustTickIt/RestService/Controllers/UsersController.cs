using JustTickIt.RestService.BusinessLogic;
using JustTickIt.RestService.DTO;
using Microsoft.AspNetCore.Mvc;
using JustTickIt.DataAccess.DatabaseAccess;



namespace JustTickIt.RestService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : Controller
    {
        private readonly IUserLogic _userLogic;
      
        public UsersController(IUserLogic UserLogic)
        {
            _userLogic = UserLogic;
        }

        //api/users+(filtrering)
        [HttpGet]
        public ActionResult<IEnumerable<UserDTO?>> GetUserAll([FromQuery] string? role) { 
            return Ok(_userLogic.GetUserAll(role));
        }
        [HttpGet("{UserId}")]
        public ActionResult<UserDTO> GetUserById(int id)
        {
            ActionResult<UserDTO> foundReturn;
            // retrieve data - converted to DTO
            UserDTO? foundUser = _userLogic.GetById(id);
            // evaluate
            if (foundUser != null)
            {
                if (id > 0)
                {
                    foundReturn = Ok(foundUser);             // Statuscode 200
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
    }
}
