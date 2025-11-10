using AutoMapper;
using LocationService.Application.DTOs;

namespace LocationService.API.DTOs.Mapping;

public class StateProfile : Profile
{
    public StateProfile()
    {
        CreateMap<StateDto, StateEntityDto>().ReverseMap();
        CreateMap<StateSummaryDto, StateEntityDto>().ReverseMap();
    }
}