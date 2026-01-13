using Doctapp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Doctapp.Models
{
    public class CommandeFournisseur
    {
        [Key]
        public string id { get; set; } = Guid.NewGuid().ToString();

        public string pharmacieId { get; set; } = string.Empty;
        public string fournisseurNom { get; set; } = string.Empty; // Ou fournisseurId selon votre liaison
        public DateTime dateCommande { get; set; } = DateTime.Now;
        public DateTime datePrevueLivraison { get; set; }

        // Relation avec les items (médicaments commandés)
        public List<OrderItem> items { get; set; } = new List<OrderItem>();

        // Statuts du diagramme : EN_ATTENTE, PARTIEL, COMPLETE, RECU
        // J'ajoute "BROUILLON" pour l'initialisation et "ANNULE" pour la méthode annuler
        public string statut { get; set; } = "BROUILLON";

        // --- Méthodes métier du diagramme ---

        public void passerCommande()
        {
            if (this.statut == "BROUILLON")
            {
                this.statut = "EN_ATTENTE";
                this.dateCommande = DateTime.Now;
            }
        }

        public void recevoirLivraison(List<string> livItems)
        {
            // Logique simplifiée : si on reçoit des items, on considère la commande reçue
            // Dans une version avancée, on comparerait livItems avec this.items pour gérer le "PARTIEL"
            this.statut = "RECU";
        }

        public void annulerCommande()
        {
            if (this.statut == "BROUILLON" || this.statut == "EN_ATTENTE")
            {
                this.statut = "ANNULE";
            }
        }
    }
}