using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Collections.Generic;

namespace StudentRatingMongo.Models
{
    public class Subject
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        public string? SubjectName { get; set; }
        public int MaxRating { get; set; }
        [BsonRepresentation(BsonType.ObjectId)]
        public string? TeacherId { get; set; }
        public ICollection<Rating> Ratings { get; set; } = new List<Rating>();
    }
}
