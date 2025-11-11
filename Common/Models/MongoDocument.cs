using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Common.Models
{
    public abstract class MongoDocument
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public Guid Id { get; set; }

        public DateTime LastChangedAt { get; set; }

        public MongoDocument()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();

            LastChangedAt = DateTime.UtcNow;
        }
    }
}
