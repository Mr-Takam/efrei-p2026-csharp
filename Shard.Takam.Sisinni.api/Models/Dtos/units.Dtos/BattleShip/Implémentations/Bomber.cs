using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Models.Dtos.BattleShip.Interface;
using Shard.Takam.Sisinni.Api.Models.Request;

namespace Shard.Takam.Sisinni.Api.Models.Dtos;

public class Bomber : UnitDto, ICombatUnit
{
    public Bomber(CreateUnitRequest unitRequest)
        : base(unitRequest) {
        Health = 50;
    }
    
    private int BombeDamage => 400;
    public int FirePower => BombeDamage;
    
    public int ShootInterval => 60; 
    public List<string>  Priority => new List<string>() { "cruiser", "bomber", "fighter" };

}