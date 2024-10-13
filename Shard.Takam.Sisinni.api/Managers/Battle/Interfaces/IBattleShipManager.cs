using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.Battle.Interfaces;

public interface IBattleShipManager
{
    Task<List<UnitDto>> GetAvalaibleBattleShips(List<UnitDto> unavalaibleBattleShips);
    Task<List<UnitDto>> GetEnemyShipsOnRange(UnitDto battleShip);
    Task<int> GetBattleshipHealth(string battleShipId);
    public TimeSpan CalculateRemainingTimeUntilFirstShot(UnitDto unit, IClock clock);
    Task DestroyBattleShipAsync(UnitDto unitId);
    Task UpdateBattleShipStateAsync(UnitDto unit);
}

