using Common.Domain.Interfaces;
using LocationService.Domain.Entities;

namespace LocationService.Domain.Interfaces;

public interface ICityRepository : IRepository<City>
{
    IEnumerable<City> GetAllByState(Guid stateCode);
    
    Task<IEnumerable<City>> GetAllByStateAsync(Guid stateCode);
}