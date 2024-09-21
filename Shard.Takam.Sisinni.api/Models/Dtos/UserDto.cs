namespace Shard.Takam.Sisinni.Api.Models.Dtos
{
    public class UserDto
    {
        public string Id { get; set; }
        public string Pseudo { get; set; }
        public DateTime DateOfCreation { get; set; }
        public List<UnitDto> Units { get; set; } = new();
        public List<BuildingDto> Buildings { get; set; } = new();
    }
}
