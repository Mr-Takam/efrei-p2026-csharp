using Shard.Takam.Sisinni.Api.Models.Request;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Services.Building.Interfaces;

public interface IBuildingService
{
    Task<BuildingDto?> CreateBuildingAsync(string userId, CreateBuildingRequest request);
    Task<IEnumerable<BuildingDto>?> GetBuildingsForUserAsync(string userId);
    Task<BuildingDto?> GetBuildingByIdAsync(string userId, string buildingId);
    UnitDto AddUnitToQueue(string userId, BuildingDto starport, string unitType);

}