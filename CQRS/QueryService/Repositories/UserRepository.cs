using MongoDB.Driver;
using QueryService.Models;

namespace QueryService.Repositories
{
	public class UserRepository : IUserRepository
	{
		private readonly IMongoCollection<User> _users;
		public UserRepository(IMongoClient mongoClient)
		{
			var db = mongoClient.GetDatabase("read_db");
			_users = db.GetCollection<User>("users_read");
		}
		public async Task<List<User>> GetAllAsync()
		{
			return await _users.Find(_ => true).ToListAsync();
		}

		public async Task<User?> GetByIdAsync(Guid id)
		{
			return await _users.Find(u => u.Id == id).FirstOrDefaultAsync();
		}
	}
}
