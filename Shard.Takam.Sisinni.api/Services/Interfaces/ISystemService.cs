using Shard.Takam.Sisinni.Api.Models.Dtos;
using System.Collections.Generic;

namespace Shard.Takam.Sisini.Api.Services.Interfaces
{
    public interface ISystemService
    {
        IEnumerable<SystemDto> GetAllSystems();  // Méthode pour récupérer tous les systèmes
        SystemDto GetSystemByName(string systemName);  // Méthode pour récupérer un système par nom
        IEnumerable<PlanetDto> GetPlanetsBySystemName(string systemName);  // Méthode pour récupérer toutes les planètes d'un système
        PlanetDto GetPlanetByName(string systemName, string planetName);  // Méthode pour récupérer une planète spécifique d'un système
    }
}