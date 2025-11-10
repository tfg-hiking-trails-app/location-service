using AutoMapper;
using Common.Application.Services;
using LocationService.Application.DTOs;
using LocationService.Application.DTOs.Create;
using LocationService.Application.DTOs.Update;
using LocationService.Application.Interfaces;
using LocationService.Domain.Entities;
using LocationService.Domain.Interfaces;

namespace LocationService.Application.Services;

public class CountryService : AbstractService<Country, CountryEntityDto, CreateCountryEntityDto, UpdateCountryEntityDto>, 
    ICountryService
{
    public CountryService(ICountryRepository repository, IMapper mapper) : base(repository, mapper)
    {
    }

    protected override void CheckDataValidity(CreateCountryEntityDto createEntityDto)
    {
        throw new NotImplementedException();
    }
}