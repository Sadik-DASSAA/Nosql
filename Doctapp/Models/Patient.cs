using Doctapp.Models;
using System;
using System.Collections.Generic;

namespace Doctapp.Models // Namespace unique et cohérent
{
    public class Patient : Utilisateur // Hérite du nom exact que vous avez validé
    {
        // --- Attributs spécifiques (Minuscules selon diagramme) ---
        // Les champs id, email, telephone sont hérités de Utilisateur

        public DateTime dateNaissance { get; set; }
        public string sexe { get; set; } = string.Empty;
        public string adresse { get; set; } = string.Empty;
        public string groupeSanguin { get; set; } = string.Empty;
        public string allergies { get; set; } = string.Empty;

        // --- Méthodes du diagramme ---
        public void voirProfil()
        {
            // Logique d'affichage
        }

        public RendezVous prendreRendezVous(Planning p, DateTime dateHeure)
        {
            // Retourne un nouvel objet pour satisfaire la signature
            return new RendezVous();
        }

        public List<Ordonnance> consulterOrdonnances()
        {
            // Retourne une liste vide pour satisfaire la signature
            return new List<Ordonnance>();
        }
    }
}