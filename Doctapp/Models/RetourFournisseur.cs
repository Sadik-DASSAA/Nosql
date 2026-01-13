using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Doctapp.Models
{
    public class RetourFournisseur
    {
        [Key]
        public string id { get; set; } = Guid.NewGuid().ToString();

        public string fournisseurId { get; set; } = string.Empty;
        public string pharmacieId { get; set; } = string.Empty;
        public DateTime dateCreation { get; set; } = DateTime.Now;
        public string motif { get; set; } = string.Empty; // Ex: "PERIME", "ERREUR_LIVRAISON"
        public string statut { get; set; } = "BROUILLON"; // Initialisé par défaut

        // Relation "contient" du diagramme
        // Utilise la classe RetourItem existante dans votre liste de fichiers
        public List<RetourItem> items { get; set; } = new List<RetourItem>();

        // --- Méthodes métier strictes du diagramme ---

        public void creer()
        {
            this.statut = "BROUILLON";
            this.dateCreation = DateTime.Now;
        }

        public void envoyer()
        {
            // Action : Le colis quitte la pharmacie
            this.statut = "EXPEDIE";
        }

        public void cloturerReception()
        {
            // Action : Le fournisseur a confirmé la réception et envoyé l'avoir
            this.statut = "CLOTURE";
        }
    }
}