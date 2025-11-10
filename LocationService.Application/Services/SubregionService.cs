using AutoMapper;
using Common.Application.Services;
using LocationService.Application.DTOs;
using LocationService.Application.DTOs.Create;
using LocationService.Application.DTOs.Update;
using LocationService.Application.Interfaces;
using LocationService.Domain.Entities;
using LocationService.Domain.Interfaces;

namespace LocationService.Application.Services;

public class SubregionService : AbstractService<Subregion, SubregionEntityDto, CreateSubregionEntityDto, UpdateSubregionEntityDto>,
    ISubregionService
{
    public SubregionService(ISubregionRepository repository, IMapper mapper) : base(repository, mapper)
    {
    }

    protected override void CheckDataValidity(CreateSubregionEntityDto createEntityDto)
    {
        throw new NotImplementedException();
    }
}