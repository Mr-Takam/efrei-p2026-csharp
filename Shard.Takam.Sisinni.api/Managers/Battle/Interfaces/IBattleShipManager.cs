using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.Battle.Interfaces;

public interface IBattleShipManager
{
    Task<List<UnitDto>> GetAvalaibleBattleShips(List<UnitDto> unavalaibleBattleShips);
    Task<List<UnitDto>> GetEnemyShipsOnRange(UnitDto battleShip);
    Task<int> GetBattleshipHealth(string battleShipId);
    int GetShootingIntervale(UnitDto unit);
    int GetFirePower(UnitDto unit);
    Task DestroyBattleShipAsync(UnitDto unitId);
    Task UpdateBattleShipStateAsync(UnitDto unit);
}

