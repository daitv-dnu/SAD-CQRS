using EventConsumerService.Models;
using MongoDB.Driver;

namespace EventConsumerService.Handlers
{
	public class UserCreatedHandler
	{
		private readonly IMongoCollection<User> _users;
		public UserCreatedHandler(IMongoClient mongoClient)
		{
			var db = mongoClient.GetDatabase("read_db");
			_users = db.GetCollection<User>("users_read");
		}

		public async Task HandleAsync(UserCreatedEvent e)
		{
			var user = new User
			{
				Id = e.AggregateId,
				Name = e.Data.Name,
				Email = e.Data.Email,
			};

			var filter = Builders<User>.Filter.Eq(u => u.Id, user.Id);
			await _users.ReplaceOneAsync(filter, user, new ReplaceOptions { IsUpsert = true });
		}
	}
}
