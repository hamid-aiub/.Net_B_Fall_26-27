using IntroToWebApi_B.Model;

namespace IntroToWebApi_B.DTOs
{
    public class ProfileDto
    {
        public Guid id { get; set; }
        public string? first_name { get; set; }
        public string? last_name { get; set; }
        public string? address { get; set; }

    }
}
