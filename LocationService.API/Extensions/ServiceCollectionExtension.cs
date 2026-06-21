using Common.API.DTOs.Mapping;
using Common.Infrastructure.Data.Configuration.Mapping;
using LocationService.API.DTOs.Mapping;
using LocationService.Application.Interfaces;
using LocationService.Application.Services;
using LocationService.Domain.Interfaces;
using LocationService.Infrastructure.Data;
using LocationService.Infrastructure.Data.Configurations.Mapping;
using LocationService.Infrastructure.Data.Repositories;
using Microsoft.OpenApi.Models;

namespace LocationService.API.Extensions;

public static class ServiceCollectionExtension
{
    public static void ServiceCollectionConfiguration(this IServiceCollection services)
    {
        services.AddRouting(options => options.LowercaseUrls = true);

        services.AddDbContext<LocationServiceDbContext>();
        
        services.AddAutoMapper();
        
        services.AddServices();
        
        services.AddRepositories();
        
        services.AddSwaggerGen();
    }
    
    private static void AddServices(this IServiceCollection services)
    {
        services.AddScoped<IRegionService, RegionService>();
        services.AddScoped<ISubregionService, SubregionService>();
        services.AddScoped<ICountryService, CountryService>();
        services.AddScoped<IStateService, StateService>();
        services.AddScoped<ICityService, CityService>();
    }
    
    private static void AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IRegionRepository, RegionRepository>();
        services.AddScoped<ISubregionRepository, SubregionRepository>();
        services.AddScoped<ICountryRepository, CountryRepository>();
        services.AddScoped<IStateRepository, StateRepository>();
        services.AddScoped<ICityRepository, CityRepository>();
    }
    
    private static void AddAutoMapper(this IServiceCollection services)
    {
        services.AddAutoMapper(
            typeof(CommonProfile).Assembly,
            typeof(RegionProfile).Assembly,
            typeof(SubregionProfile).Assembly,
            typeof(CountryProfile).Assembly,
            typeof(StateProfile).Assembly,
            typeof(CityProfile).Assembly,
            typeof(CommonEntityProfile).Assembly,
            typeof(RegionEntityProfile).Assembly,
            typeof(SubregionEntityProfile).Assembly,
            typeof(CountryEntityProfile).Assembly,
            typeof(StateEntityProfile).Assembly,
            typeof(CityEntityProfile).Assembly);
    }
    
    private static void AddSwaggerGen(this IServiceCollection services)
    {
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo()
            {
                Title = "Location Microservice", 
                Version = "3.0.1"
            });
        });
    }
    
}