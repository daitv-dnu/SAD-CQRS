using QueryService.Models;

namespace QueryService.Repositories
{
	public interface IUserRepository
	{
		Task<List<User>> GetAllAsync();
		Task<User?> GetByIdAsync(Guid id);
	}
}
