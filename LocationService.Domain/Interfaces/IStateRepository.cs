using Common.Domain.Interfaces;
using LocationService.Domain.Entities;

namespace LocationService.Domain.Interfaces;

public interface IStateRepository : IRepository<State>
{
    IEnumerable<State> GetAllByCountry(Guid countryCode);
    
    Task<IEnumerable<State>> GetAllByCountryAsync(Guid countryCode);
}