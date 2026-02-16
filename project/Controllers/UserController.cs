using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using project.DTOs;
using project.Interfaces;

namespace project.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController: ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(
            IUserService userService)   
        {
            _userService = userService;
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        [Route("GetAllActiveUsers")]
        public async Task<ActionResult<IEnumerable<UserResponseWithOrdersDto>>>GetAllActiveUsers()
        {
            var users = await _userService.GetAllActiveUsers();
            if(users == null || !users.Any())
            {
                return NotFound();
            }
            return Ok(users);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        [Route("GetUsersByProduct/{productId}")]
        public async Task<ActionResult<IEnumerable<UserResponseToProductDto>>> GetUsersByProduct(int productId)
        {
            var users = await _userService.GetUsersByProduct(productId);
            if(users == null || !users.Any())
            {
                return NotFound();
            }
            return Ok(users);
        }
        [HttpPost]
        [Route("AddNewUser")]
        public async Task<ActionResult<UserResponseDto>> AddNewUser([FromBody] UserRegisterDto userRegisterDto)
        {
            var addedUser = await _userService.AddNewUser(userRegisterDto);
            return Ok(addedUser);
        }
        [HttpPost]
        [Route("Login")]
        public async Task<ActionResult<UserLoginDto>> Login([FromBody] UserLoginDto userLoginDto)
        {
            var authenticatedUser = await _userService.Login(userLoginDto.Email,userLoginDto.Password);
            if (authenticatedUser == null)
            {
                return Unauthorized();
            }
            return Ok(authenticatedUser);
        }


    }
}
