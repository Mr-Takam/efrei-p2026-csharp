using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Models.Dtos.BattleShip.Interface;
using Shard.Takam.Sisinni.Api.Models.Request;

namespace Shard.Takam.Sisinni.Api.Models.Dtos;

public class Fighter : UnitDto, ICombatUnit
{
    
    public Fighter(CreateUnitRequest unitRequest)
        : base(unitRequest) {
        Health = 80;
    }
    
    private int CanonDamage => 10;
    public int FirePower => CanonDamage;
    public int ShootInterval => 6;
    public List<string>  Priority => new List<string>() { "bomber", "fighter", "cruiser" };
}