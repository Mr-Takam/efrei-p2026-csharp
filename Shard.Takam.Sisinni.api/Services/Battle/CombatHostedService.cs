using Shard.Takam.Sisinni.Api.Managers.Battle.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Services.Battle;


public class CombatHostedService : BackgroundService
{
    private readonly IBattleManager _battleManager;
    private readonly IBattleShipManager _battleShipManager;
    private readonly List<UnitDto> _unavalaibleBattleShips = new(); 

    public CombatHostedService(IBattleManager battleManager, IBattleShipManager battleShipManager) {
        _battleManager = battleManager;
        _battleShipManager = battleShipManager;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        
        while (!stoppingToken.IsCancellationRequested)
        {
            var availableBattleShips = await _battleShipManager.GetAvalaibleBattleShips(_unavalaibleBattleShips);
            if (availableBattleShips.Any()) {
                ProceedBattle(availableBattleShips, stoppingToken);
            }
            ProcessAvalaibleBattleShips(ref availableBattleShips);
            await Task.Delay(1);
        }
    }

    private async void ProceedBattle(List<UnitDto> newBattleShip, CancellationToken stoppingToken)
    {
        var battleTasks = new List<Task>();
        
        foreach (var unit in newBattleShip) {
            var combatTask = Task.Run(async () =>
            {
                await _battleManager.EngageBattleAsync(unit);
            }, stoppingToken);

            battleTasks.Add(combatTask);
        }
        
        await Task.WhenAll(battleTasks);
    }
    
    public void ProcessAvalaibleBattleShips(ref List<UnitDto> newUnavalaibleBattleShips)
    {
        _unavalaibleBattleShips.AddRange(newUnavalaibleBattleShips);
        newUnavalaibleBattleShips.Clear();
    }
}
