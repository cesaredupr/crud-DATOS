using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

public record TodoCreate(string Title, string? Description, bool Done);
public record TodoUpdate(string? Title, string? Description, bool? Done);

public class TodoDoc
{
    [BsonId] [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = default!;
    public string Title { get; set; } = default!;
    public string? Description { get; set; }
    public bool Done { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
