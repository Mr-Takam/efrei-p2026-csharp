using Shard.Takam.Sisinni.Api.Managers.Battle.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Shared.Core; 

namespace Shard.Takam.Sisinni.Api.Services.Battle
{
    public class CombatHostedService : BackgroundService
    {
        private readonly IBattleManager _battleManager;
        private readonly IBattleShipManager _battleShipManager;
        private readonly SemaphoreSlim _unavailableBattleShipsSemaphore = new SemaphoreSlim(1, 1);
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
                ProcessAvalaibleBattleShips(availableBattleShips);

            }, null, TimeSpan.Zero, TimeSpan.FromMilliseconds(100));

            return Task.CompletedTask;
        }

        private async void ProceedBattle(List<UnitDto> newBattleShip, CancellationToken stoppingToken)
        {
            var battleTasks = new List<Task>();
            
            foreach (var unit in newBattleShip) {
                var combatTask = Task.Run(async () =>
                {
                    await _battleManager.EngageBattleAsync(unit, _clock);
                }, stoppingToken);
                battleTasks.Add(combatTask);
            }
            await Task.WhenAll(battleTasks);
        }

        public async Task ProcessAvalaibleBattleShips(List<UnitDto> newUnavalaibleBattleShips)
        {
            await _unavailableBattleShipsSemaphore.WaitAsync();
            try
            {
                _unavalaibleBattleShips.AddRange(newUnavalaibleBattleShips);
                newUnavalaibleBattleShips.Clear();
            }
            finally
            {
                _unavailableBattleShipsSemaphore.Release();
            }
        }

        public override async Task StopAsync(CancellationToken stoppingToken)
        {
            _battleCheckTimer?.Dispose();
            await base.StopAsync(stoppingToken);
        }
    }
}

