using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.Battle.Interfaces;

public interface ICombatService
{
    Task EngageCombatAsync(UnitDto unit, CancellationToken cancellationToken);
}