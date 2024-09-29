using System.Text.Json.Serialization;

namespace Shard.Takam.Sisinni.Api.Models.Dtos
{
    public class BuildingDto
    {
        public string? Id { get; set; }
        public string Type { get; set; } = "mine";
        public string BuilderId { get; set; }
        public string? System { get; set; }
        public string? Planet { get; set; }
    }

}
