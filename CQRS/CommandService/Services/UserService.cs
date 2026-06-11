using CommandService.Models;
using Confluent.Kafka;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Text.Json;

namespace CommandService.Services
{
	public class UserService : IUserService
	{
		private readonly string _connectionString;
		private readonly IProducer<Null, string> _producer;
		public UserService(IConfiguration config)
		{
			_connectionString = config.GetConnectionString("SqlServer")!;
			var producerConfig = new ProducerConfig
			{
				BootstrapServers = config["Kafka:BootstrapServers"]
			};
			_producer = new ProducerBuilder<Null, string>(producerConfig).Build();
		}
		public async Task CreateUserAsync(User user)
		{
			var @event = new
			{
				EventId = Guid.NewGuid(),
				EventType = "UserCreated",
				AggregateId = user.Id,
				Data = user,
				CreatedAt = DateTime.UtcNow
			};

			using var connection = new SqlConnection( _connectionString );
			var sql = "INSERT INTO Events (EventId, EventType, AggregateId, Data, CreatedAt) VALUES (@EventId, @EventType, @AggregateId, @Data, @CreatedAt)";
			await connection.ExecuteAsync(sql, new
			{
				@event.EventId,
				@event.EventType,
				@event.AggregateId,
				Data = JsonSerializer.Serialize(@event.Data),
				@event.CreatedAt
			});

			var json = JsonSerializer.Serialize(@event);
			await _producer.ProduceAsync("user-events", new Message<Null, string> { Value = json });
		}
	}
}
