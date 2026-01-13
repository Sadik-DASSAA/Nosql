using System;
using System.Collections.Generic;

namespace Doctapp.Models
{
    public class Pharmacien : Utilisateur // Hérite de id, email, telephone, motDePasseHash
    {
        // --- Attributs du diagramme ---
        public string licence { get; set; } = string.Empty;
        public string pharmacieId { get; set; } = string.Empty;

        // --- Méthodes du diagramme ---
        public void validerOrdonnance(string ordonnanceId) { }
        public void gererStock(string inventaireId, int quantite, string action) { }
    }
}