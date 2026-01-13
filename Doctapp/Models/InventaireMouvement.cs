using System;
using System.ComponentModel.DataAnnotations;

namespace Doctapp.Models
{
    public class InventaireMouvement
    {
        [Key]
        public string id { get; set; } = Guid.NewGuid().ToString();

        public string inventaireId { get; set; } = string.Empty; // Lien vers le stock du médicament
        public int quantite { get; set; } // Peut être positif (entrée) ou négatif (sortie)
        public string reference { get; set; } = string.Empty; // Ex: Numéro de Facture ou de Livraison
        public DateTime date { get; set; } = DateTime.Now;
        public string auteurId { get; set; } = string.Empty; // Qui a fait l'action ?

        // Enumération du diagramme
        // RECEPTION, VENTE, RETOUR, AJUSTEMENT
        public string type { get; set; } = "AJUSTEMENT";
    }
}