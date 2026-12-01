namespace IntroToWebApi_B.DTOs
{
    public class UserDto
    {
        public Guid id { get; set; }
        public string email { get; set; }
        public string role { get; set; }

        public ProfileDto? UserProfile { get; set; }
    }
}
