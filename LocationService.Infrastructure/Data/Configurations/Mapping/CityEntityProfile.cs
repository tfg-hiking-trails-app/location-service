using AutoMapper;
using LocationService.Application.DTOs;
using LocationService.Application.DTOs.Create;
using LocationService.Application.DTOs.Update;
using LocationService.Domain.Entities;

namespace LocationService.Infrastructure.Data.Configurations.Mapping;

public class CityEntityProfile : Profile
{
    public CityEntityProfile()
    {
        CreateMap<CityEntityDto, City>().ReverseMap();
        CreateMap<CreateCityEntityDto, City>().ReverseMap();
        CreateMap<UpdateCityEntityDto, City>().ReverseMap();
    }
}