using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace StudentRatingMongo.Models
{
    public class Rating
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        [BsonRepresentation(BsonType.ObjectId)]
        public string? StudentId { get; set; }
        [BsonRepresentation(BsonType.ObjectId)]
        public string? SubjectId { get; set; }
        public int RatingMonth { get; set; }
        public int RatingValue { get; set; }
    }
}
