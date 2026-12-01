using AutoMapper;
using IntroToWebApi_B.DTOs;
using IntroToWebApi_B.Model;

namespace IntroToWebApi_B.Mapper
{
    public class ProgramMapper:Profile
    {
        public ProgramMapper()
        {
            CreateMap<User, UserDto>();
            CreateMap<UserProfile, ProfileDto>();
        }
    }
}
