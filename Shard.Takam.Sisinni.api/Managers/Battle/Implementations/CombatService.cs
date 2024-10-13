using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Managers.Battle.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.Battle.Implementations;

public class CombatService : ICombatService
{
    private readonly IUnitRepository _unitRepository;
    private readonly IClock _clock;

    public CombatService(IClock clock, IUnitRepository unitRepository)
    {
        _clock = clock;
        _unitRepository = unitRepository;
    }

    public async Task EngageCombatAsync(UnitDto unit, CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested) {
            if (unit is Fighter) {
                await HandleFighterCombat(unit as Fighter, cancellationToken);
            }
            else if (unit is Cruiser) {
                await HandleCruiserCombat(unit as Cruiser, cancellationToken);
            }
            else if (unit is Bomber) {
                await HandleBomberCombat(unit as Bomber, cancellationToken);
            }
        }
    }

    private async Task HandleFighterCombat(Fighter fighter, CancellationToken cancellationToken)
    {
        if (_clock.Now.Second % 6 == 0) {
            var target = await SelectTarget(fighter, cancellationToken);
            if (target != null) {
                ApplyDamage(target, 10, cancellationToken);
            }
        }
    }

    private async Task HandleCruiserCombat(Cruiser cruiser, CancellationToken cancellationToken)
    {
        if (_clock.Now.Second % 6 == 0) {
            var target = await SelectTarget(cruiser, cancellationToken);
            if (target != null) {
                ApplyDamage(target, 40, cancellationToken);
            }
        }
    }

    private async Task HandleBomberCombat(Bomber bomber, CancellationToken cancellationToken)
    {
        if (_clock.Now.Second == 0) {
            var target = await SelectTarget(bomber, cancellationToken);
            if (target != null) {
                ApplyDamage(target, 400, cancellationToken);
            }
        }
    }

    private async Task<UnitDto?> SelectTarget(UnitDto attacker, CancellationToken cancellationToken)
    {
        var enemyUnits = await _unitRepository.GetEnemyUnitsInLocation(attacker, cancellationToken);
        if (attacker is Fighter fighter) {
            return enemyUnits.OrderBy(u => fighter.Priority.IndexOf(u.Type)).FirstOrDefault();
        }
        if (attacker is Cruiser cruiser) {
            return enemyUnits.OrderBy(u => cruiser.Priority.IndexOf(u.Type)).FirstOrDefault();
        }
        if (attacker is Bomber bomber) {
            return enemyUnits.OrderBy(u => bomber.Priority.IndexOf(u.Type)).FirstOrDefault();
        }

        return null;
    }

    private void ApplyDamage(UnitDto target, int damage, CancellationToken cancellationToken)
    {
        target.Health -= damage;
        if (target.Health <= 0) {
            _unitRepository.RemoveUnitAsync(target.Id, cancellationToken);
        }
        else {
            _unitRepository.UpdateUnitAsync(target, cancellationToken);
        }
    }
}
