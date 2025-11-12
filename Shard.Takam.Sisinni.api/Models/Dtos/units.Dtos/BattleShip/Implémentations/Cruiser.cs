using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Models.Dtos.BattleShip.Interface;
using Shard.Takam.Sisinni.Api.Models.Request;

namespace Shard.Takam.Sisinni.Api.Models.Dtos;

public class Cruiser : UnitDto, ICombatUnit
{
    
    public Cruiser(CreateUnitRequest unitRequest)
        : base(unitRequest) {
        Health = 400;
    }

    
    private int Canons => 4;
    private int CanonDamage => 10; 
    
    public int FirePower => Canons*CanonDamage;
    public int ShootInterval => 6; 
    public List<string>  Priority => new List<string>() { "fighter", "cruiser", "bomber" };
}