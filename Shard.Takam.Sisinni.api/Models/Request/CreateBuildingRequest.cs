namespace Shard.Takam.Sisinni.Api.Models.Request;

public class CreateBuildingRequest
{
    public string BuilderId { get; set; }
    public string Type { get; set; }
    public string? ResourceCategory { get; set; }
}
