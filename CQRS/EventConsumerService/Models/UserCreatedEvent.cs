namespace EventConsumerService.Models
{
	public class UserCreatedEvent
	{
		public string EventType { get; set; } = null!;
		public Guid AggregateId { get; set; }
		public User Data { get; set; } = null!;
		public DateTime CreatedAt { get; set; }
	}
}
