using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.Unit.Interfaces;

public interface ITravelManager
{
    DateTime CalculateEstimatedArrival(UnitDto unit, UnitDto newUnit);
    Task SimulateUnitMovement(UnitDto unit);
    Task ManageUnitArrivalAsync(UnitDto unit);
}