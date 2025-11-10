using AutoMapper;
using Common.API.Controllers;
using LocationService.API.DTOs;
using LocationService.Application.DTOs;
using LocationService.Application.DTOs.Create;
using LocationService.Application.DTOs.Update;
using LocationService.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LocationService.API.Controllers;

[Route("api/[controller]")]
public class StateController : AbstractReadController<StateDto, StateEntityDto, 
    CreateStateEntityDto, UpdateStateEntityDto>
{
    private readonly IStateService _stateService;
    
    public StateController(
        IStateService service, 
        IMapper mapper) : base(service, mapper)
    {
        _stateService = service;
    }
    
    [HttpGet("country/{countryCode:guid}/all/summary")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<StateSummaryDto>>> GetAllSummaryByCountry(Guid countryCode)
    {
        IEnumerable<StateEntityDto> list = await _stateService.GetAllByCountryAsync(countryCode);
        
        return Ok(Mapper.Map<IEnumerable<StateSummaryDto>>(list));
    }
    
}