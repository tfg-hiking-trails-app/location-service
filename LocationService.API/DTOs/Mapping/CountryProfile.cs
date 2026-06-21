using AutoMapper;
using LocationService.Application.DTOs;

namespace LocationService.API.DTOs.Mapping;

public class CountryProfile : Profile
{
    public CountryProfile()
    {
        CreateMap<CountryDto, CountryEntityDto>().ReverseMap();
        CreateMap<CountrySummaryDto, CountryEntityDto>().ReverseMap();
    }
}