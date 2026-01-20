using DataAccess.Entities;
using Models.DTOs;
using AutoMapper;
namespace MainAPI.Profiles
{

    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Category, CategoryDto>().ReverseMap();
        }
    }
}