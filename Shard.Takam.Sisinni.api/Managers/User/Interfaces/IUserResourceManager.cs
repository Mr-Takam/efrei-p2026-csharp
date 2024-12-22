namespace Shard.Takam.Sisinni.Api.Managers.User.Interfaces;

public interface IUserResourceManager
{
    void HandleUserResourceConsumption(string userId, string unitType);
}