using Shard.Takam.Sisinni.Api.Models.Request;

namespace Shard.Takam.Sisinni.Api.Services.Building.Interfaces;

public interface IBuildingValidator
{
    bool IsValid(CreateBuildingRequest request);
}