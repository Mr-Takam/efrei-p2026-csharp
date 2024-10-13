using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Managers.Battle.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.Battle.Implementations;

public class BattleManager : IBattleManager
{
    private readonly IBattleShipManager _battleShipManager;
    private readonly IClock _clock;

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
                await HandleFighterCombat(fighter);
                break;

            case Cruiser cruiser:
                await HandleCruiserCombat(cruiser);
                break;

            case Bomber bomber:
                await HandleBomberCombat(bomber);
                break;

            default:
                throw new ArgumentException("Unsupported unit type");
        }
        //await Task.CompletedTask; 
    }


    private async Task HandleFighterCombat(Fighter fighter)
    {
        if (_clock.Now.Second % 6 == 0) {
            var target = await SelectTarget(fighter);
            if (target != null) {
                ApplyDamage(target, 10);
            }
        }
    }

    private async Task HandleCruiserCombat(Cruiser cruiser)
    {
        if (_clock.Now.Second % 6 == 0) {
            var target = await SelectTarget(cruiser);
            if (target != null) {
                ApplyDamage(target, 40);
            }
        }
    }

    private async Task HandleBomberCombat(Bomber bomber)
    {
        IShardTimer? timer = null; 

        timer = _clock.CreateTimer(async _ =>
        {
            var target = await SelectTarget(bomber);
            if (target != null) ApplyDamage(target, bomber.BombeDamage);
            if (_battleShipManager.GetBattleshipHealth(bomber.Id).Result <= 0) {
                timer?.Dispose(); 
            }
        }, null, TimeSpan.FromSeconds(bomber.CanonShootInterval), TimeSpan.FromSeconds(bomber.CanonShootInterval)); 
        await Task.CompletedTask; 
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
        target.Health -= damage;
        if (target.Health <= 0) {
            _battleShipManager.DestroyBattleShipAsync(target);
        }
        else {
            _battleShipManager.UpdateBattleShipStateAsync(target);
        }
    }
}
