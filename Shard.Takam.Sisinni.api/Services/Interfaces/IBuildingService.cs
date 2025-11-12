using System.Collections.Generic;
using Shard.Takam.Sisinni.Api.Models;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Services.Interfaces;

public interface IBuildingService
{
    Task<BuildingDto?> CreateBuildingAsync(string userId, CreateBuildingRequest request);
    Task<IEnumerable<BuildingDto>?> GetBuildingsForUserAsync(string userId);
    Task<BuildingDto?> GetBuildingByIdAsync(string userId, string buildingId);
}
