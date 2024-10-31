﻿using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.Battle.Interfaces;

public interface IBattleShipManager
{
    Task DestroyBattleShipAsync(UnitDto unitId);
    Task UpdateBattleShipStateAsync(string unitId, int damage);
}


