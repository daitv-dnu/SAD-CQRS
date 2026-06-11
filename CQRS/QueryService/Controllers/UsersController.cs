using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QueryService.Models;
using QueryService.Repositories;

namespace QueryService.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class UsersController : ControllerBase
	{
		private readonly IUserRepository _repo;
		public UsersController(IUserRepository repo)
		{
			_repo = repo;
		}
		[HttpGet]
		public async Task<ActionResult<List<User>>> GetAll()
		{
			var users = await _repo.GetAllAsync();
			return Ok(users);
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<User>> GetById(Guid id)
		{
			var user = await _repo.GetByIdAsync(id);
			if(user == null) 
				return NotFound();
			return Ok(user);
		}
	}
}
