using AutoMapper;
using LocationService.Application.DTOs;

namespace LocationService.API.DTOs.Mapping;

public class CityProfile : Profile
{
    public CityProfile()
    {
        CreateMap<CityDto, CityEntityDto>().ReverseMap();
        CreateMap<CitySummaryDto, CityEntityDto>().ReverseMap();
    }
}