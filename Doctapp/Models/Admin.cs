using System;
using System.ComponentModel.DataAnnotations;

namespace Doctapp.Models
{
    // 👇 CORRECTION MAJEURE : Ajout de ": Utilisateur"
    public class Admin : Utilisateur
    {
        // Note : On a retiré 'id', 'nom', 'prenom' car ils sont hérités de Utilisateur.
        // Cela respecte logiquement le diagramme (l'Admin a bien un nom), 
        // mais techniquement c'est la classe mère qui le porte.

        // Attribut spécifique du diagramme
        public string role { get; set; } = "SUPER_ADMIN";

        // --- Méthodes métier du diagramme ---

        public void gererUtilisateurs()
        {
            // Logique métier
        }

        public void voirStatistiques()
        {
            // Logique métier
        }

        public void configurerSysteme()
        {
            // Logique métier
        }
    }
}