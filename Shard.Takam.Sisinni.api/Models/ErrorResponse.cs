namespace Shard.Takam.Sisinni.Api.Models
{
    public class ErrorResponse
    {
        public string Type { get; set; }  // Type de l'erreur (exemple : "SystemNotFound")
        public string Title { get; set; }  // Titre court pour l'erreur (exemple : "System Not Found")
        public int Status { get; set; }  // Code de statut HTTP (exemple : 404)
        public string Detail { get; set; }  // Description détaillée de l'erreur
        public string Instance { get; set; }  // Instance de l'erreur (peut être utilisé pour un identifiant unique de l'erreur)

        // Propriétés supplémentaires si nécessaire
        public string AdditionalProp1 { get; set; }
        public string AdditionalProp2 { get; set; }
        public string AdditionalProp3 { get; set; }
    }
}

