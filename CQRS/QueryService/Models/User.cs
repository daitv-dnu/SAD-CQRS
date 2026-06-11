using MongoDB.Bson.Serialization.Attributes;

namespace QueryService.Models
{
	public class User
	{
		[BsonId]
		public Guid Id { get; set; }
		[BsonElement("Name")]
		public string Name { get; set; } = null!;
		[BsonElement("Email")]
		public string Email { get; set; } = null!;
	}
}
