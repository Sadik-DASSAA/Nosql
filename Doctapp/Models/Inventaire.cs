using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Doctapp.Models
{
    public class Inventaire
    {
        [Key]
        // Initialisation automatique pour corriger l'erreur de validation Swagger
        public string id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string pharmacieId { get; set; } = string.Empty;

        [Required]
        public string medicamentId { get; set; } = string.Empty;

        public int quantiteActuelle { get; set; } = 0;

        public int seuilAlerte { get; set; }

        public string emplacement { get; set; } = string.Empty;

        public DateTime dateDernierMouvement { get; set; } = DateTime.Now;

        // --- Méthodes issues du diagramme de classe ---

        public void ajouterStock(int qte, string source)
        {
            quantiteActuelle += qte;
            dateDernierMouvement = DateTime.Now;
        }

        // --- Méthode métier indispensable au contrôleur ---
        public void retirerStock(int qte, string motif)
        {
            if (this.quantiteActuelle >= qte)
            {
                this.quantiteActuelle -= qte;
            }
        }

        public bool verifierSeuil()
        {
            return quantiteActuelle <= seuilAlerte;
        }

        // Squelettes pour les autres méthodes du diagramme
        public void transfererStock(int qte, string cible) { }
        public List<string> historiqueMouvements() { return new List<string>(); }
    }
}