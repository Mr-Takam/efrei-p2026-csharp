using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Managers.Battle.Interfaces;
using Shard.Takam.Sisinni.Api.Managers.User.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.Battle.Implementations;

public class BattleShipManager : IBattleShipManager
{
    private List<UnitDto> _units;
    private readonly IUserManager _userManager;

    public BattleShipManager(IUserManager userManager)
    {
        _userManager = userManager;
    }

    public async Task<List<UnitDto>> GetAllBattleShips()
    {
        var users = await _userManager.GetAllUsersAsync();

        var combatUnits = users
            .SelectMany(user => user.Units)
            .Where(u => u is Fighter || u is Cruiser || u is Bomber)
            .ToList();
        
        return combatUnits;
    }
    public async Task<List<UnitDto>> GetAvalaibleBattleShips(List<UnitDto> unavalaibleBattleShips)
    {
        var combatUnits = await GetAllBattleShips();
        var availableBattleShips = combatUnits
            .Where(unit => !unavalaibleBattleShips.Any(unav => unav.Id == unit.Id))
            .ToList();

        return availableBattleShips;
    }
    public async Task<List<UnitDto>> GetEnemyShipsOnRange(UnitDto battleShip)
    {
        var currentUser = await _userManager.GetUserByUnitIdAsync(battleShip.Id);
        var allyShips = currentUser?.Units.Select(u => u.Id).ToList() ?? throw new Exception("Current user has no unit.");
        var enemyShips = await GetAllBattleShips();
        
        if (battleShip.Planet != null) {
            return await Task.FromResult(enemyShips
                .Where(u => u.Planet == battleShip.Planet && !allyShips.Contains(u.Id)) 
                .ToList());
        }
        
        return await Task.FromResult(enemyShips
            .Where(u => u.System == battleShip.System && !allyShips.Contains(u.Id))
            .ToList());
    }
    
    
    public async Task<int> GetBattleshipHealth(string battleShipId)
    {
        var users = await _userManager.GetAllUsersAsync();

        foreach (var user in users) {
            var battleship = user.Units.FirstOrDefault(unit => unit.Id == battleShipId);
        
            if (battleship != null) {
                return battleship.GetHealth(); 
            }
        }
        throw new ArgumentException($"Battleship with ID {battleShipId} not found.");
    }

    public TimeSpan CalculateRemainingTimeUntilFirstShot(UnitDto unit, IClock clock)
    {
        DateTime creationTime;

        switch (unit.Type)
        {
            case "fighter":
                creationTime = ((Fighter)unit).DateOfCreation;
                break;
            case "cruiser":
                creationTime = ((Cruiser)unit).DateOfCreation;
                break;
            case "bomber":
                creationTime = ((Bomber)unit).DateOfCreation;
                break;
            default:
                throw new ArgumentException("Unsupported unit type");
        }

        TimeSpan timeUntilShot = clock.Now - creationTime;
        if (timeUntilShot.TotalSeconds < 1) {
            return TimeSpan.Zero; 
        }
        return timeUntilShot;
    }


    public async Task DestroyBattleShipAsync(UnitDto unit)
    {
        var currentUser = await _userManager.GetUserByUnitIdAsync(unit.Id);
        currentUser?.RemoveUnitById(unit.Id);
        await Task.CompletedTask; 
    }
    public async Task UpdateBattleShipStateAsync(UnitDto unit)
    {
        var currentUser = await _userManager.GetUserByUnitIdAsync(unit.Id);
        currentUser.RemoveUnitById(unit.Id);
        currentUser.AddUnit(unit);
        await Task.CompletedTask; 
    }
}



