using AutoMapper;
using NeverlandEvolved.DTOs;
using NeverlandEvolved.Models;

namespace NeverlandEvolved.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Game
            CreateMap<Game, GameDto>();
            CreateMap<GameCreateDto, Game>();
            CreateMap<GameUpdateDto, Game>();

            //User
            CreateMap<User, UserDto>();
            CreateMap<UserCreateDto, User>();
            CreateMap<UserUpdateDto, User>();

            //Review
            CreateMap<Review, ReviewDto>();
            CreateMap<ReviewCreateDto, Review>();
            CreateMap<ReviewUpdateDto, Review>();

        }
    }
}
