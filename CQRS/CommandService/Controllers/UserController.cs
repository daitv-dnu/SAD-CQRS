using CommandService.Models;
using CommandService.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CommandService.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class UserController : ControllerBase
	{
		public readonly IUserService _userService;
		public UserController(IUserService userService)
		{
			_userService = userService;
		}
		[HttpPost]
		public async Task<IActionResult> CreateUser(User user)
		{
			await _userService.CreateUserAsync(user);
			return Ok(new { message = "User created." });
		}
	}
}
