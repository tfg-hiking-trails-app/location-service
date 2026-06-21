using Common.Application.Interfaces;
using LocationService.Application.DTOs;
using LocationService.Application.DTOs.Create;
using LocationService.Application.DTOs.Update;

namespace LocationService.Application.Interfaces;

public interface ISubregionService : IService<SubregionEntityDto, CreateSubregionEntityDto, UpdateSubregionEntityDto>
{
}