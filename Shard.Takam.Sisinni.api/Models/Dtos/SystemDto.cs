namespace Shard.Takam.Sisinni.Api.Models.Dtos;

public class SystemDto
{
    public string Name { get; init; }
    public List<PlanetDto> Planets { get; init; } = new();
}
