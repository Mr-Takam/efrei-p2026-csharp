﻿using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Managers.Battle.Interfaces;
using Shard.Takam.Sisinni.Api.Managers.User.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Takam.Sisinni.Api.Models.Dtos.BattleShip.Interface;

namespace Shard.Takam.Sisinni.Api.Managers.Battle.Implementations;

public class BattleShipManager : IBattleShipManager
{
    private List<UnitDto> _units;
    private readonly IUserManager _userManager;

    public BattleShipManager(IUserManager userManager)
    {
        _userManager = userManager;
    }

    public async Task DestroyBattleShipAsync(UnitDto unit)
    {
        var currentUser = await _userManager.GetUserByUnitIdAsync(unit.Id);
        currentUser?.RemoveUnitById(unit.Id);
        await Task.CompletedTask; 
    }
    
    public async Task UpdateBattleShipStateAsync(string unitId, int damage)
    {
        var currentUser = await _userManager.GetUserByUnitIdAsync(unitId);
        currentUser.ApplyDamage(unitId, damage);
        await Task.CompletedTask; 
    }
}




