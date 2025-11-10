using Common.Application.Interfaces;
using LocationService.Application.DTOs;
using LocationService.Application.DTOs.Create;
using LocationService.Application.DTOs.Update;

namespace LocationService.Application.Interfaces;

public interface IStateService : IService<StateEntityDto, CreateStateEntityDto, UpdateStateEntityDto>
{
    IEnumerable<StateEntityDto> GetAllByCountry(Guid countryCode);
    
    Task<IEnumerable<StateEntityDto>> GetAllByCountryAsync(Guid countryCode);
}