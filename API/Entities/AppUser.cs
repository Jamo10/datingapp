namespace API.Entities
{
    public class AppUser
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public required string DisplayName { get; set; }
        public required string Email { get; set; }
        //for efficiency, wer are duplicating the image url in the AppUser entity, so we don't have to join with the Member entity to get the image url
        public string? ImageUrl { get; set; }

        public required byte[] PasswordHasth { get; set; }
        public required byte[] PasswordSalt { get; set; }

        public Member Member { get; set; } = null!;
    }
}
