namespace Shard.Takam.Sisinni.Api.Models.Request;

public class CreateUserRequest
{
    public string Id { get; set; }
    public string Pseudo { get; set; }
    public Dictionary<string, int>? ResourcesQuantity { get; set; }

    public CreateUserRequest(string id, string pseudo, Dictionary<string, int>? resourcesQuantity)
    {
        Id = id;
        Pseudo = pseudo;
        ResourcesQuantity = resourcesQuantity;
    }
    
}