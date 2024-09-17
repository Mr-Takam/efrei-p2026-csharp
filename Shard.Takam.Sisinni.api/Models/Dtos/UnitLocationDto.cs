namespace Shard.Takam.Sisinni.Api.Models.Dtos
{
    public class UnitLocationDto
    {
        public string System { get; set; }
        public string? Planet { get; set; }
        public Dictionary<string, int>? ResourcesQuantity { get; set; }
    }
}
