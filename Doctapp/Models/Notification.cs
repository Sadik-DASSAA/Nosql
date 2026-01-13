using System;
using System.ComponentModel.DataAnnotations;

namespace Doctapp.Models
{
    public class Notification
    {
        [Key]
        public string id { get; set; } = Guid.NewGuid().ToString();

        public string userId { get; set; } = string.Empty; // Destinataire
        public string type { get; set; } = "INFO"; // INFO, ALERT, RAPPEL
        public string contenu { get; set; } = string.Empty;
        public DateTime dateEnvoi { get; set; } = DateTime.Now;
        public bool estLu { get; set; } = false;

        // --- Méthodes métier du diagramme ---
        public void envoyer()
        {
            this.dateEnvoi = DateTime.Now;
            // Ici, on pourrait ajouter une logique d'envoi d'email ou SMS réel
        }

        public void marquerCommeLu()
        {
            this.estLu = true;
        }
    }
}