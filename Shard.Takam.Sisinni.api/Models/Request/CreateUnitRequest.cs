using System.ComponentModel.DataAnnotations;

namespace Shard.Takam.Sisinni.Api.Models.Request;

public class CreateUnitRequest
{
    [Required]
    [RegularExpression("^(scout|builder|fighter|bomber|cruiser)$", ErrorMessage = "Invalid unit type. Allowed values: scout, builder, fighter, bomber, cruiser.")]
    public string Type { get; set; }
}
