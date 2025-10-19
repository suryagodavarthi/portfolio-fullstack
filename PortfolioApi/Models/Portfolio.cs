using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace PortfolioApi.Models
{
    public class Portfolio
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string LinkedIn { get; set; } = null!;
        public string GitHub { get; set; } = null!;
        public string Summary { get; set; } = null!;
        
        public List<Education> Education { get; set; } = new();
        public List<Experience> Experience { get; set; } = new();
        public List<Project> Projects { get; set; } = new();
        public List<string> Skills { get; set; } = new();
        public List<string> Certifications { get; set; } = new();
    }

    public class Education
    {
        public string Institution { get; set; } = null!;
        public string Degree { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string Duration { get; set; } = null!;
        public string CGPA { get; set; } = null!;
    }

    public class Experience
    {
        public string Company { get; set; } = null!;
        public string Role { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string Duration { get; set; } = null!;
        public List<string> Responsibilities { get; set; } = new();
    }

    public class Project
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public List<string> Technologies { get; set; } = new();
        public List<string> Highlights { get; set; } = new();
    }
}
