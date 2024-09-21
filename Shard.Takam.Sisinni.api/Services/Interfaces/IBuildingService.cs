using System.Collections.Generic;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Services.Interfaces
{
    public interface IBuildingService
    {
        Task<BuildingDto> CreateBuildingAsync(string userId, BuildingDto buildingDto);
    }
}
