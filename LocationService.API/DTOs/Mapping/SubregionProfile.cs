using AutoMapper;
using LocationService.Application.DTOs;

namespace LocationService.API.DTOs.Mapping;

public class SubregionProfile : Profile
{
    public SubregionProfile()
    {
        CreateMap<SubregionDto, SubregionEntityDto>().ReverseMap();
    }
}