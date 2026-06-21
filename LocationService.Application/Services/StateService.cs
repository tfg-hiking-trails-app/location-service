using AutoMapper;
using Common.Application.Services;
using LocationService.Application.DTOs;
using LocationService.Application.DTOs.Create;
using LocationService.Application.DTOs.Update;
using LocationService.Application.Interfaces;
using LocationService.Domain.Entities;
using LocationService.Domain.Interfaces;

namespace LocationService.Application.Services;

public class StateService : AbstractService<State, StateEntityDto, CreateStateEntityDto, UpdateStateEntityDto>, 
    IStateService
{
    private readonly IStateRepository _repository;
    
    public StateService(
        IStateRepository repository, 
        IMapper mapper) : base(repository, mapper)
    {
        _repository = repository;
    }
    
    public IEnumerable<StateEntityDto> GetAllByCountry(Guid countryCode)
    {
        IEnumerable<State> result = _repository.GetAllByCountry(countryCode);
        
        return Mapper.Map<IEnumerable<StateEntityDto>>(result);
    }

    public async Task<IEnumerable<StateEntityDto>> GetAllByCountryAsync(Guid countryCode)
    {
        IEnumerable<State> result =  await _repository.GetAllByCountryAsync(countryCode);
        
        return Mapper.Map<IEnumerable<StateEntityDto>>(result);
    }

    protected override void CheckDataValidity(CreateStateEntityDto createEntityDto)
    {
        throw new NotImplementedException();
    }
}