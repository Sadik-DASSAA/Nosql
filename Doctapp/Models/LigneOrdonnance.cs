using System;
using System.ComponentModel.DataAnnotations;

namespace Doctapp.Models
{
    public class LigneOrdonnance
    {
        [Key]
        public string id { get; set; } = Guid.NewGuid().ToString();

        // Ces propriétés sont celles réclamées par vos erreurs CS1061
        public string ordonnanceId { get; set; } = string.Empty;
        public string medicamentId { get; set; } = string.Empty;

        public string posologie { get; set; } = string.Empty;
        public string forme { get; set; } = string.Empty;
        public string dosage { get; set; } = string.Empty;
        public int quantite { get; set; }
        public int dureeJours { get; set; }
        public string instructions { get; set; } = string.Empty;
        public decimal prixEstimeHT { get; set; }
        public bool estSubstituable { get; set; } = true;

        // Méthode métier requise par le contrôleur
        public bool estDispense()
        {
            return false; // Logique par défaut
        }
    }
}