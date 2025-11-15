using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace QueueManager.Domain.Entities
{

  public class Queue
  {
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    [BsonElement("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    [BsonElement("description")]
    public string Description { get; set; } = null!;

    [BsonElement("priority")]
    public int Priority { get; set; }

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("createdBy")]
    public string CreatedBy { get; set; } = null!;
    [BsonElement("status")]
    public string Status { get; set; } = null!;
  }
}
