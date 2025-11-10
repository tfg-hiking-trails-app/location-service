using AutoMapper;
using Common.Application.Services;
using LocationService.Application.DTOs;
using LocationService.Application.DTOs.Create;
using LocationService.Application.DTOs.Update;
using LocationService.Application.Interfaces;
using LocationService.Domain.Entities;
using LocationService.Domain.Interfaces;

namespace LocationService.Application.Services;

public class CityService : AbstractService<City, CityEntityDto, CreateCityEntityDto, UpdateCityEntityDto>, 
    ICityService
{
    private readonly ICityRepository _cityRepository;
    
    public CityService(
        ICityRepository repository, 
        IMapper mapper) : base(repository, mapper)
    {
        _cityRepository = repository;
    }

    public IEnumerable<CityEntityDto> GetAllByState(Guid stateCode)
    {
        IEnumerable<City> result = _cityRepository.GetAllByState(stateCode);
        
        return Mapper.Map<IEnumerable<CityEntityDto>>(result);
    }

    public async Task<IEnumerable<CityEntityDto>> GetAllByStateAsync(Guid stateCode)
    {
        IEnumerable<City> result =  await _cityRepository.GetAllByStateAsync(stateCode);
        
        return Mapper.Map<IEnumerable<CityEntityDto>>(result);
    }
    
    protected override void CheckDataValidity(CreateCityEntityDto createEntityDto)
    {
        throw new NotImplementedException();
    }
}