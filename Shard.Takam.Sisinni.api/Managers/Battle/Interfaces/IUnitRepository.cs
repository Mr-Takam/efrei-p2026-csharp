using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.Battle.Interfaces;

public interface IUnitRepository
{
    Task<List<UnitDto>> GetEnemyUnitsInLocation(UnitDto battleShip, CancellationToken cancellationToken);
    Task RemoveUnitAsync(string unitId, CancellationToken cancellationToken);
    Task UpdateUnitAsync(UnitDto unit, CancellationToken cancellationToken);
    Task<List<UnitDto>> GetAllCombatUnitsAsync();
    bool IsUnitDestroyed(string unitId); 
}

