using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Services.Unit.Interfaces;

public interface IUnitValidator
{
    bool IsValidUnit(UnitDto unit);
    bool IsUnitMoving(UnitDto unit, IClock clock);
}