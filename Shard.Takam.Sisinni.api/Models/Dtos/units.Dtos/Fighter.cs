using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Models.Request;

namespace Shard.Takam.Sisinni.Api.Models.Dtos;

public class Fighter : UnitDto
{
    public Fighter(CreateUnitRequest unitRequest, IClock clock)
        : base(unitRequest) {
        Health = 80;
    }
    
    public int CanonDamage => 10;
    public int CanonShootInterval => 6; // secondes multiples de 6
    public List<string>  Priority => new List<string>() { "Bombardier", "Chasseur", "Croiseur" };
}