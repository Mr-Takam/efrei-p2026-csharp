using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Models.Request;

namespace Shard.Takam.Sisinni.Api.Models.Dtos;

public class Cruiser : UnitDto
{
    public DateTime DateOfCreation;
    
    public Cruiser(CreateUnitRequest unitRequest, IClock clock)
        : base(unitRequest) {
        Health = 400;
        DateOfCreation = clock.Now;
    }

    
    public int Canons => 4;
    public int CanonDamage => 10; // 4 canons, 10 dégâts chacun
    public int CanonShootInterval => 6; // secondes multiples de 6
    public List<string>  Priority => new List<string>() { "fighter", "cruiser", "bomber" };
    
    public int GetTotalCanonDamage()
    {
        return Canons * CanonDamage;
    }
}