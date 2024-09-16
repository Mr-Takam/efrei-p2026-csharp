namespace Shard.Takam.Sisinni.Api.Models.Dtos
{
    public class UnitDto
    {
        public string Id { get; set; }
        public string Type { get; set; } = "scout";
        public string System { get; set; }
        public string? Planet { get; set; }
    }
}
