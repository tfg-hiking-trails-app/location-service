using Common.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LocationService.Infrastructure.Data;

public class LocationServiceDbContext : AbstractDbContext
{
    public LocationServiceDbContext(DbContextOptions<LocationServiceDbContext> options) : base(options)
    {
    }
}