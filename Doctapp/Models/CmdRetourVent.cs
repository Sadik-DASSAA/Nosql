using System;
using System.ComponentModel.DataAnnotations;

namespace Doctapp.Models
{
    public class CmdRetourVent
    {
        [Key]
        public string id { get; set; } = Guid.NewGuid().ToString();

        public string venteId { get; set; } = string.Empty;
        public string retourId { get; set; } = string.Empty;

        public DateTime dateCreation { get; set; } = DateTime.Now;

        // Enum du diagramme : INIT, PREPARATION, TERMINE
        public string statut { get; set; } = "INIT";

        // --- Méthodes métier du diagramme ---

        public void creer()
        {
            this.statut = "INIT";
            this.dateCreation = DateTime.Now;
        }

        public void annuler()
        {
            // Le diagramme ne liste pas "ANNULE" dans l'enum (seulement INIT, PREPARATION, TERMINE).
            // On considère donc que "annuler" met fin au processus (TERMINE) ou le supprime.
            // Ici, on le passe à TERMINE pour indiquer la fin du traitement.
            this.statut = "TERMINE";
        }
    }
}