using AutoMapper;
using LocationService.Application.DTOs;

namespace LocationService.API.DTOs.Mapping;

public class RegionProfile : Profile
{
    public RegionProfile()
    {
        CreateMap<RegionEntityDto, RegionDto>().ReverseMap();
    }
}