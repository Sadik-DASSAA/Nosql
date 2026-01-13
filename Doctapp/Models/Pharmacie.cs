using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Doctapp.Models
{
    public class Pharmacie
    {
        [Key]
        public string id { get; set; } = string.Empty;

        public string nom { get; set; } = string.Empty;
        public string adresse { get; set; } = string.Empty;
        public string telephone { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        public string siret { get; set; } = string.Empty;
        public DateTime createdAt { get; set; } = DateTime.Now;

        // --- Méthodes de gestion conforme au diagramme ---
        public void ajouterMedicament(string medicamentId, int qte) { }
        public void retirerMedicament(string medicamentId, int qte) { }
        public void genererRapportStock() { }
    }
}