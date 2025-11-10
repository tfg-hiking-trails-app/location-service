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
public class RegionController : AbstractReadController<RegionDto, RegionEntityDto, 
    CreateRegionEntityDto, UpdateRegionEntityDto>
{
    public RegionController(
        IRegionService service, 
        IMapper mapper) : base(service, mapper)
    {
    }
}