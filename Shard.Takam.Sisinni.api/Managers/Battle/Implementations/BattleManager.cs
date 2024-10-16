using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Managers.Battle.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.Battle.Implementations;

public class BattleManager : IBattleManager
{
    private readonly IBattleShipManager _battleShipManager;
    private readonly SemaphoreSlim _unitStateSemaphore = new SemaphoreSlim(1, 1);


    public BattleManager(IBattleShipManager battleShipManager)
    {
        _battleShipManager = battleShipManager;
    }

    public async Task EngageBattleAsync(UnitDto unit, IClock clock)
    {
        if (unit is Cruiser) {
            await StartSharedCombatTimer(unit, clock, true);
        }
        else {
            await StartSharedCombatTimer(unit, clock);
        }
    }
    
    private async Task StartSharedCombatTimer(UnitDto unit, IClock clock, bool battleShipIsCruiser = false)
    {
  
        IShardTimer? timer = null;
        int shootInterval = _battleShipManager.GetShootingIntervale(unit);
        int damage = _battleShipManager.GetFirePower(unit);
        
        timer = clock.CreateTimer(async _ =>
        {
            if (await _battleShipManager.GetBattleshipHealth(unit.Id) <= 0) {
                timer?.Dispose();  
            }

            var target = await SelectTarget(unit);

            if (clock.Now.Second % shootInterval == 0)
            {
                if (target != null) {
                    if (battleShipIsCruiser && target.Type == "bomber") {
                        await ApplyDamageAsync(target, damage / 10);
                    }
                    else {
                        await ApplyDamageAsync(target, damage);
                    }
                }                
            }
            
            await Task.CompletedTask;
    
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

    private async Task ApplyDamageAsync(UnitDto target, int damage)
    {
        await _unitStateSemaphore.WaitAsync();  // Attente asynchrone pour entrer dans la section critique
        try
        {
            target.Health -= damage;
            if (target.Health <= 0) {
                await _battleShipManager.DestroyBattleShipAsync(target);
            }
            else {
                await _battleShipManager.UpdateBattleShipStateAsync(target);
            }
        }
        finally {
            _unitStateSemaphore.Release();  // Libération du sémaphore
        }
    }

}
