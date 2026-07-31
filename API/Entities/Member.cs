using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace API.Entities
{
    public class Member
    {
        public string Id { get; set; } = null!;
        public DateOnly DateOfBirth { get; set; }
        public string? ImageUrl { get; set; }
        public required string DisplayName { get; set; }
        public DateTime Created { get; set; } = DateTime.UtcNow;
        public DateTime LastActive { get; set; } = DateTime.UtcNow;
        public required string Gender { get; set; }
        public string? Description { get; set; }
        public required string City { get; set; }
        public required string Contry { get; set; }

        /*
         * List<Photo> is a concrete type that gives us extra functionality like indexing and sorting built in
         * , which is handy since we often work with the collection directly in the code. ICollection<Photo> 
         * is more abstract and is often preferred for navigation properties    
         * because it only exposes what EF Core actually needs to manage the relationship, without tying you to a specific implementation.
         * */
        [JsonIgnore]
        public List<Photo> Photos { get; set; } = [];
        //public ICollection<Photo> Photos2 { get; set; } = [];


        //Navigation property for the related AppUser entity
        [JsonIgnore]
        [ForeignKey(nameof(Id))]
        public AppUser AppUser { get; set; } = null!;
    }
}
