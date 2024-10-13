using Shard.Takam.Sisinni.Api.Managers.Battle.Interfaces;
using Shard.Takam.Sisinni.Api.Managers.User.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.Battle.Implementations;

public class UnitRepository : IUnitRepository
{
    private List<UnitDto> _units;
    private readonly IUserManager _userManager;

    public UnitRepository(IUserManager userManager)
    {
        _userManager = userManager;
    }

    
    public async Task<List<UnitDto>> GetAllCombatUnitsAsync()
    {
        var users = await _userManager.GetAllUsersAsync();
    
        var combatUnits = users
            .SelectMany(user => user.Units)
            .Where(u => u is Fighter || u is Cruiser || u is Bomber)
            .ToList();

        return combatUnits;
    }
    
    public async Task<List<UnitDto>> GetEnemyUnitsInLocation(UnitDto battleShip, CancellationToken cancellationToken)
    {
        var currentUser = await GetCurrentUserAsync(battleShip.Id);
        var currentUserUnitIds = currentUser.Units.Select(u => u.Id).ToList();
        _units = await GetAllCombatUnitsAsync();
        
        if (battleShip.Planet != null) // unit is on planet
        {
            return await Task.FromResult(_units
                .Where(u => u.Planet == battleShip.Planet && !currentUserUnitIds.Contains(u.Id)) 
                .ToList());
        }
        
        return await Task.FromResult(_units
            .Where(u => u.System == battleShip.System && !currentUserUnitIds.Contains(u.Id))
            .ToList());
    }

    
    public bool IsUnitDestroyed(string unitId) {
        var unit = _units.FirstOrDefault(u => u.Id == unitId);
        return unit != null && unit.Health <= 0;
    }

    /*public async Task AddUnitAsync(UnitDto unit, CancellationToken cancellationToken) {
        _units.Add(unit);
        await Task.CompletedTask; 
    }*/

    public async Task RemoveUnitAsync(string unitId, CancellationToken cancellationToken)
    {
        /*var unit = _units.FirstOrDefault(u => u.Id == unitId);
        if (unit != null) _units.Remove(unit);*/
        var currentUser = await GetCurrentUserAsync(unitId);
        currentUser?.RemoveUnitById(unitId);
        _userManager.UpdateUser(currentUser);
        await Task.CompletedTask; 
    }

    
    public async Task UpdateUnitAsync(UnitDto unit, CancellationToken cancellationToken)
    {
        var existingUnit = _units.FirstOrDefault(u => u.Id == unit.Id);
        if (existingUnit != null) {
            existingUnit.Health = unit.Health;
        }
        await Task.CompletedTask; 
    }

    private async Task<UserDto?> GetCurrentUserAsync(string unitId)
    {
        return await _userManager.GetUserByUnitIdAsync(unitId);
    }
}



