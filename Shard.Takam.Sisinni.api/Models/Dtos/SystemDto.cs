namespace Shard.Takam.Sisinni.Api.Models.Dtos
{
    public class SystemDto
    {
        public string Name { get; set; }  // Nom du système stellaire
        public List<PlanetDto> Planets { get; set; }  // Liste des planètes dans le système

        public SystemDto()
        {
            Planets = new List<PlanetDto>();
        }
    }
}
