using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Managers.Battle.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.Battle.Implementations;

public class BattleManager : IBattleManager
{
    private readonly IBattleShipManager _battleShipManager;
    private readonly IClock _clock;
    private readonly object _unitStateLock = new object();

    public BattleManager(IClock clock, IBattleShipManager battleShipManager)
    {
        _clock = clock;
        _battleShipManager = battleShipManager;
    }

    public async Task EngageBattleAsync(UnitDto unit)
    {
        switch (unit)
        {
            case Fighter fighter:
                await StartSharedCombatTimer(fighter, fighter.CanonDamage, fighter.CanonShootInterval);
                break;

            case Cruiser cruiser:
                await StartSharedCombatTimer(cruiser, cruiser.GetTotalCanonDamage(), cruiser.CanonShootInterval, true);
                break;

            case Bomber bomber:
                await StartSharedCombatTimer(bomber, bomber.BombeDamage, bomber.CanonShootInterval);
                break;

            default:
                throw new ArgumentException("Unsupported unit type");
        }
    }
    
    private async Task StartSharedCombatTimer(UnitDto unit, int damage, int shootInterval, bool battleShipIsCruiser = false)
    {
        IShardTimer? timer = null;
        
        
        timer = _clock.CreateTimer(async _ =>
        {
            if (await _battleShipManager.GetBattleshipHealth(unit.Id) <= 0) {
                timer?.Dispose();  
            }

            var target = await SelectTarget(unit);

            if (_clock.Now.Second%shootInterval == 0)
            {
                if (target != null) {
                    if (battleShipIsCruiser && target.Type == "bomber") {
                        ApplyDamage(target, damage / 10);
                    }
                    else {
                        ApplyDamage(target, damage);
                    }
                }
                await Task.CompletedTask;
            }
            
    
        }, null, TimeSpan.Zero, TimeSpan.FromMilliseconds(100)); 

        
    }
  
    private async Task<UnitDto?> SelectTarget(UnitDto attacker)
    {
        var enemyUnits = await _battleShipManager.GetEnemyShipsOnRange(attacker);

        return attacker switch
        {
            Fighter fighter => enemyUnits.OrderBy(u => fighter.Priority.IndexOf(u.Type)).FirstOrDefault(),
            Cruiser cruiser => enemyUnits.OrderBy(u => cruiser.Priority.IndexOf(u.Type)).FirstOrDefault(),
            Bomber bomber => enemyUnits.OrderBy(u => bomber.Priority.IndexOf(u.Type)).FirstOrDefault(),
            _ => null
        };
    }

    private void ApplyDamage(UnitDto target, int damage)
    {
        lock (_unitStateLock)
        {
            target.Health -= damage;
            if (target.Health <= 0)
            {
                _battleShipManager.DestroyBattleShipAsync(target);
            }
            else
            {
                _battleShipManager.UpdateBattleShipStateAsync(target);
            }
        }
    }
}
