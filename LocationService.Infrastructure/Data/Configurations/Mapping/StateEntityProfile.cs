using AutoMapper;
using LocationService.Application.DTOs;
using LocationService.Application.DTOs.Create;
using LocationService.Application.DTOs.Update;
using LocationService.Domain.Entities;

namespace LocationService.Infrastructure.Data.Configurations.Mapping;

public class StateEntityProfile : Profile
{
    public StateEntityProfile()
    {
        CreateMap<StateEntityDto, State>().ReverseMap();
        CreateMap<CreateStateEntityDto, State>().ReverseMap();
        CreateMap<UpdateStateEntityDto, State>().ReverseMap();
    }
}