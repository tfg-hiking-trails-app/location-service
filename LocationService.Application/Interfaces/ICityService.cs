using Common.Application.Interfaces;
using LocationService.Application.DTOs;
using LocationService.Application.DTOs.Create;
using LocationService.Application.DTOs.Update;

namespace LocationService.Application.Interfaces;

public interface ICityService : IService<CityEntityDto, CreateCityEntityDto, UpdateCityEntityDto>
{
    IEnumerable<CityEntityDto> GetAllByState(Guid stateCode);
    
    Task<IEnumerable<CityEntityDto>> GetAllByStateAsync(Guid stateCode);
}