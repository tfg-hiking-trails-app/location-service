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
public class CountryController : AbstractReadController<CountryDto, CountryEntityDto, 
    CreateCountryEntityDto, UpdateCountryEntityDto>
{
    public CountryController(ICountryService service, IMapper mapper) : base(service, mapper)
    {
    }

    [HttpGet("all/summary")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CountrySummaryDto>>> GetAllSummary()
    {
        IEnumerable<CountryEntityDto> list = await Service.GetAllAsync();
        
        return Ok(Mapper.Map<IEnumerable<CountrySummaryDto>>(list));
    }
    
}