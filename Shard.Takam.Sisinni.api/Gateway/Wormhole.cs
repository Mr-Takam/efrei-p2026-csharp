namespace Shard.Takam.Sisinni.Api.Models.Dtos;

public class Wormhole
{
    public string BaseUri { get; set; }
    public string System { get; set; }
    public string User { get; set; }
    public string SharedPassword { get; set; }
    
    public string GenerateUnitUrl(string userId, string unitId)
    {
        return $"http://10.0.0.42/users/{userId}/units/{unitId}";
    }
}