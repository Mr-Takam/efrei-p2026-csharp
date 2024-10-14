using Shard.Takam.Sisinni.Api.Managers.Battle.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Shared.Core; 

namespace Shard.Takam.Sisinni.Api.Services.Battle
{
    public class CombatHostedService : BackgroundService
    {
        private readonly IBattleManager _battleManager;
        private readonly IBattleShipManager _battleShipManager;
        private readonly object _unavailableBattleShipsLock = new object();
        private readonly IClock _clock;
        private IShardTimer? _battleCheckTimer; // Timer to periodically check for available battleships
        private readonly List<UnitDto> _unavalaibleBattleShips = new(); 

        public CombatHostedService(IBattleManager battleManager, IBattleShipManager battleShipManager, IClock clock) 
        {
            _battleManager = battleManager;
            _battleShipManager = battleShipManager;
            _clock = clock;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _battleCheckTimer = _clock.CreateTimer(async _ =>
            {
                var availableBattleShips = await _battleShipManager.GetAvalaibleBattleShips(_unavalaibleBattleShips);
                
                if (availableBattleShips.Any()) {
                    ProceedBattle(availableBattleShips, stoppingToken);
                }
                ProcessAvalaibleBattleShips(ref availableBattleShips);

            }, null, TimeSpan.Zero, TimeSpan.FromMilliseconds(100));

            return Task.CompletedTask;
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
            lock (_unavailableBattleShipsLock)
            {
                _unavalaibleBattleShips.AddRange(newUnavalaibleBattleShips);
                newUnavalaibleBattleShips.Clear();
            }
        }

        public override async Task StopAsync(CancellationToken stoppingToken)
        {
            _battleCheckTimer?.Dispose();
            await base.StopAsync(stoppingToken);
        }
    }
}

