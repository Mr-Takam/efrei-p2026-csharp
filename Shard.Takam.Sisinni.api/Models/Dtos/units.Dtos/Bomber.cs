using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Models.Request;

namespace Shard.Takam.Sisinni.Api.Models.Dtos;

public class Bomber : UnitDto
{
    public Bomber(CreateUnitRequest unitRequest, IClock clock)
        : base(unitRequest) {
        Health = 50;
    }

    public int BombeDamage => 400;
    public int CanonShootInterval => 60; 
    public bool DeflecteurLocalise => true;
    public List<string>  Priority => new List<string>() { "Croiseur", "Bombardier", "Chasseur" };

    
    public int DiviserDegatsCroiseur(int degats) {
        return DeflecteurLocalise ? degats / 10 : degats;
    }
}