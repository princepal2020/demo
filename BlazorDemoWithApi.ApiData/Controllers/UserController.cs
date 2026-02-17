using Azure.Core;
using BlazorDemoWithApi.ApiData.Modal;
using BlazorDemoWithApi.ApiData.Repository;
using BlazorDemoWithApi.ApiData.RepositoryI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BlazorDemoWithApi.ApiData.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserRepo _userRepo;
        private readonly ITokenGenrateRepo _tokenGenrateRepo;

        public UserController(IUserRepo userRepo, ITokenGenrateRepo tokenGenrateRepo)
        {
            _userRepo = userRepo;
            _tokenGenrateRepo = tokenGenrateRepo;
        }
       // [Authorize]
        [HttpGet("AllUserliast")]
        public async Task<IActionResult> Index()
        {
            var users = await _userRepo.UserListansc();

            if (users != null)
            {
                return Ok(users);
            }
            return BadRequest(new
            {
                Success = false,
                StatusCode = 401
            }
);
        }
        [HttpPost("Userinsert")]
        public async Task<IActionResult> Userinsert([FromBody] MdlUser mdlUser)
        {
            bool inserted = await _userRepo.UserRegisteransc(mdlUser);
            if (inserted)
            {
                return Ok(new
                {
                    Success = true,
                    Message = "User inserted successfully",
                    UserName = mdlUser.FullName
                });
            }
            return BadRequest(new
            {
                Success = false,
                Message = "Unable to insert user"
            });
        }
        [HttpDelete("Userdelete")]
        public async Task<IActionResult> Userdelete([FromBody] int UserId)
        {
            var users = await _userRepo.DeleteUserAsync(UserId);
            if (users)
            {
                return Ok(new
                {
                    Success = true,
                    Message = "User deleted successfully",
                    userid = UserId
                });
            }
            return BadRequest(new
            {
                Success = false,
                Message = "Unable to delete user"
            });
        }
        [HttpPut("Userupdate")]
        public async Task<IActionResult> UserUpdate([FromBody] MdlUser mdlUser)
        {
            if (mdlUser == null)
                return BadRequest(new { Success = false, Message = "Invalid user data" });
            var updated = await _userRepo.Usermodifyansc(mdlUser);
            if (!updated)
                return NotFound(new { Success = false, Message = "User not found" });
            return Ok(new
            {
                Success = true,
                Message = "User deleted successfully",
                Username = mdlUser.FullName
            });

        }
        [HttpPost("UserLogin")]
        public async Task<IActionResult> UserLoginasync([FromBody] string username)
        {
            var result = await _userRepo.Userlogin(username);
            int userId = 1;
            string role = "Admin";

            // Generate JWT
            string token = _tokenGenrateRepo.GenerateToken(userId, username, role);
            //var token = _tokenGenrateRepo.CreateToken(username, username);
            return Ok(new
            {
                token = token,
                username = username
            });
        }
    }
}
