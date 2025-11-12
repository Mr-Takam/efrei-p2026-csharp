using Shard.Takam.Sisinni.Api.Models.Request;
using Shard.Takam.Sisinni.Api.Services.Building.Interfaces;

namespace Shard.Takam.Sisinni.Api.Services.Building.Implementations;

public class BuildingValidator : IBuildingValidator
{
    private readonly List<string> _validBuildingTypes = new() { "mine", "starport" };
    private readonly List<string> _validResourceCategories = new() { "solid", "liquid", "gaseous" };

    public bool IsValid(CreateBuildingRequest request)
    {
        return IsValidBuildingType(request.Type) && IsValidResourceCategory(request);
    }

    private bool IsValidBuildingType(string type)
    {
        return _validBuildingTypes.Contains(type);
    }

    private bool IsValidResourceCategory(CreateBuildingRequest request)
    {
        if (request.Type == "mine") {
            return _validResourceCategories.Contains(request.ResourceCategory);
        }
        return true;
    }
}