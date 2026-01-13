using System;
using System.ComponentModel.DataAnnotations;

namespace Doctapp.Models
{
    public class ClassementMedicament
    {
        [Key]
        public string id { get; set; } = Guid.NewGuid().ToString();

        public string libelle { get; set; } = string.Empty; // "libelle" selon le diagramme

        // --- Méthodes métier du diagramme ---
        public void ajouter() { }

        public void modifier(string nouveauLibelle)
        {
            this.libelle = nouveauLibelle;
        }
    }
}