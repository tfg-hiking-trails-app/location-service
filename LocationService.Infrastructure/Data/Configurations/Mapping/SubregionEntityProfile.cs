using AutoMapper;
using LocationService.Application.DTOs;
using LocationService.Application.DTOs.Create;
using LocationService.Application.DTOs.Update;
using LocationService.Domain.Entities;

namespace LocationService.Infrastructure.Data.Configurations.Mapping;

public class SubregionEntityProfile : Profile
{
    public SubregionEntityProfile()
    {
        CreateMap<SubregionEntityDto, Subregion>().ReverseMap();
        CreateMap<CreateSubregionEntityDto, Subregion>().ReverseMap();
        CreateMap<UpdateSubregionEntityDto, Subregion>().ReverseMap();
    }
}