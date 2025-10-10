using Microsoft.AspNetCore.Mvc;
using the_wild_oasisBuisness;
using the_wild_oasisDataAccess;
using the_wild_oasisDataAccess.DTOs;

namespace the_wild_oasisAPI.Controllers
{

    [Route("api/Users")]
    [ApiController]
    public class UserController : Controller
    {

        [HttpGet("GetUserByUsernameAndPassword")]
        public async Task< ActionResult<UserDTO>>GetUserByUsernameAndPassword(string username, string password)
        {
            Users? user = await Users.Find(username, password);
            if (user == null)
            {
                return NotFound("Invalid username / password");
            }
            return Ok(user.UserDTO);
        }
        [HttpGet("GetAllUsers")]
        public async Task<ActionResult<List<UserDTO>>> GetAllUsers()
        {
            List<UserDTO> users = await Users.GetAllUser();

            return Ok(users);
        }

        [HttpGet("GetUserByID/{UserID}",Name = "GetUserByID") ]
        public async Task<ActionResult<UserDTO>> GetUserByID(int UserID)
        {
            Users? user = await Users.Find(UserID);
            if (user == null)
            {
                return NotFound("Invalid username / password");
            }
            return Ok(user.UserDTO);
        }

        [HttpPost("AddNewUser")]
        public async Task <ActionResult<UserDTO>> AddNewUser(UserDTO userDTO)
        {
            Users user = new Users(userDTO);
            if(! await user.Save())
            {
                return BadRequest("User save failed.");
            }
            return CreatedAtRoute("GetUserByID", new { UserID = user.UserID },user.UserDTO);
       
        }

        [HttpGet("IsUserExistByUsername")]

        public async Task<ActionResult<bool>> IsUserExistByUsername(string Username)
        {
            bool isExist = await UserData.IsUserExistByUsername(Username);
            return Ok(isExist);
        }
        [HttpGet("IsUserExistByEmail")]

        public async Task<ActionResult<bool>> IsUserExistByEmail(string Email)
        {
            bool isExist = await UserData.IsUserExistByEmail(Email);
            return Ok(isExist);
        }
    }
}
