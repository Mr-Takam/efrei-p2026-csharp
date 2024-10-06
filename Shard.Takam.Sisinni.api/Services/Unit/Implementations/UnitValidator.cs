using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Takam.Sisinni.Api.Services.Unit.Interfaces;

namespace Shard.Takam.Sisinni.Api.Services.Unit.Implementations;

public class UnitValidator : IUnitValidator
{
    public bool IsValidUnit(UnitDto unit)
    {
        return unit != null && !string.IsNullOrEmpty(unit.Type) && !string.IsNullOrEmpty(unit.System);
    }

    public bool IsUnitMoving(UnitDto unit, IClock clock)
    {
        return unit?.estimatedTimeOfArrival > clock.Now;
    }
}