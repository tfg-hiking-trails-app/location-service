using Common.API.DTOs;

namespace LocationService.API.DTOs;

public record CountrySummaryDto : BaseDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
}