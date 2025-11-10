using AutoMapper;
using LocationService.Application.DTOs;
using LocationService.Application.DTOs.Create;
using LocationService.Application.DTOs.Update;
using LocationService.Domain.Entities;

namespace LocationService.Infrastructure.Data.Configurations.Mapping;

public class RegionEntityProfile : Profile
{
    public RegionEntityProfile()
    {
        CreateMap<RegionEntityDto, Region>().ReverseMap();
        CreateMap<CreateRegionEntityDto, Region>().ReverseMap();
        CreateMap<UpdateRegionEntityDto, Region>().ReverseMap();
    }
}