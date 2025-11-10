using AutoMapper;
using LocationService.Application.DTOs;
using LocationService.Application.DTOs.Create;
using LocationService.Application.DTOs.Update;
using LocationService.Domain.Entities;

namespace LocationService.Infrastructure.Data.Configurations.Mapping;

public class CountryEntityProfile : Profile
{
    public CountryEntityProfile()
    {
        CreateMap<CountryEntityDto, Country>().ReverseMap();
        CreateMap<CreateCountryEntityDto, Country>().ReverseMap();
        CreateMap<UpdateCountryEntityDto, Country>().ReverseMap();
    }
}