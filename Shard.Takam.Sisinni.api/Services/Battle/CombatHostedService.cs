using Shard.Takam.Sisinni.Api.Managers.Battle.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Services.Battle;


public class CombatHostedService : BackgroundService
{
    private readonly ICombatService _combatService;
    private readonly IUnitRepository _unitRepository;
    private readonly List<string> _activeUnitIds; 

    public CombatHostedService(ICombatService combatService, IUnitRepository unitRepository) {
        _combatService = combatService;
        _unitRepository = unitRepository;
        _activeUnitIds = new List<string>();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        
        while (!stoppingToken.IsCancellationRequested)
        {
            var allUnits = await _unitRepository.GetAllCombatUnitsAsync();
            var combatTasks = new List<Task>();
            
            foreach (var unit in allUnits)
            {
                if (!_activeUnitIds.Contains(unit.Id) && (unit is Fighter || unit is Cruiser || unit is Bomber)) {
                    var combatTask = Task.Run(async () =>
                    {
                        await _combatService.EngageCombatAsync(unit, stoppingToken);
                        _activeUnitIds.Add(unit.Id);
                        //_activeUnitIds.RemoveAll(id => _unitRepository.IsUnitDestroyed(id));
                    }, stoppingToken);

                    combatTasks.Add(combatTask);
                }
            }
            await Task.WhenAll(combatTasks);
            await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
        }
    }
}
