
using Confluent.Kafka;
using EventConsumerService.Handlers;
using EventConsumerService.Models;
using System.Text.Json;

namespace EventConsumerService
{
	public class Worker : BackgroundService
	{
		private readonly ILogger<Worker> _logger;
		private readonly IConfiguration _config;
		private readonly UserCreatedHandler _handler;
		public Worker(ILogger<Worker> logger, IConfiguration config, UserCreatedHandler handler)
		{
			_logger = logger;
			_config = config;
			_handler = handler;
		}

		protected override async Task ExecuteAsync(CancellationToken stoppingToken)
		{
			var consumerConfig = new ConsumerConfig
			{
				BootstrapServers = _config["Kafka:BootstrapServers"],
				GroupId = "user-events-consumer",
				AutoOffsetReset = AutoOffsetReset.Earliest
			};
			using var consumer = new ConsumerBuilder<Ignore, string>(consumerConfig).Build();
			consumer.Subscribe("user-events");

			while (!stoppingToken.IsCancellationRequested)
			{
				try
				{
					var cr = consumer.Consume(stoppingToken);
					var json = cr.Message.Value;

					var @event = JsonSerializer.Deserialize<UserCreatedEvent>(json);

					if (@event?.EventType == "UserCreated")
					{
						_logger.LogInformation("Processing UserCreated event for ID: {Id}", @event.AggregateId);
						await _handler.HandleAsync(@event);
					}
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, "Error processing message");
				}
			}
			consumer.Close();
		}
	}
}
