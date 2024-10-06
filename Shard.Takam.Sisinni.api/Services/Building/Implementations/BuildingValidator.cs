using Shard.Takam.Sisinni.Api.Models;
using Shard.Takam.Sisinni.Api.Services.Building.Interfaces;

namespace Shard.Takam.Sisinni.Api.Services.Building.Implementations;

public class BuildingValidator : IBuildingValidator
{
    private readonly List<string> _validBuildingTypes = new() { "mine" };
    private readonly List<string> _validResourceCategories = new() { "solid", "liquid", "gaseous" };

    public bool IsValid(CreateBuildingRequest request)
    {
        return IsValidBuildingType(request.Type) && IsValidResourceCategory(request.ResourceCategory);
    }

    private bool IsValidBuildingType(string type)
    {
        return _validBuildingTypes.Contains(type);
    }

    private bool IsValidResourceCategory(string resourceCategory)
    {
        return _validResourceCategories.Contains(resourceCategory);
    }
}