using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Models.Request;

namespace Shard.Takam.Sisinni.Api.Models.Dtos;

public class Bomber : UnitDto
{
    public DateTime DateOfCreation;
    
    public Bomber(CreateUnitRequest unitRequest, IClock clock)
        : base(unitRequest) {
        Health = 50;
        DateOfCreation = clock.Now;
    }

    public int BombeDamage => 400;
    public int CanonShootInterval => 60; 
    public List<string>  Priority => new List<string>() { "cruiser", "bomber", "fighter" };

}