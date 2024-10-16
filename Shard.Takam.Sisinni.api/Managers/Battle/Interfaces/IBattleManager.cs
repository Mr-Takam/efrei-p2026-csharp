using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.Battle.Interfaces;

public interface IBattleManager
{
    Task EngageBattleAsync(UnitDto unit, IClock clock);
}