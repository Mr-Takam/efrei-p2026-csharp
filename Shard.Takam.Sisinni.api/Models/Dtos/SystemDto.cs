namespace Shard.Takam.Sisinni.Api.Models.Dtos;

public class SystemDto
{
    public string Name { get; init; }
    public List<PlanetDto> Planets { get; init; } = new();

    // Constructeur avec validation des paramètres
    public SystemDto(string name, List<PlanetDto> planets)
    {
        if (string.IsNullOrEmpty(name))
            throw new ArgumentException("System name cannot be null or empty", nameof(name));

        Name = name;
        Planets = planets ?? throw new ArgumentNullException(nameof(planets), "Planets list cannot be null");
    }
}