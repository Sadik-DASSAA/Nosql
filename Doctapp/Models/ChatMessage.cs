using System;
using System.ComponentModel.DataAnnotations;

namespace Doctapp.Models
{
    public class ChatMessage
    {
        [Key]
        public string id { get; set; } = Guid.NewGuid().ToString();

        public string teleconsultationId { get; set; } = string.Empty;
        public string senderId { get; set; } = string.Empty;
        public string senderRole { get; set; } = string.Empty; // Ex: "MEDECIN", "PATIENT"

        public string content { get; set; } = string.Empty;
        public DateTime sentAt { get; set; } = DateTime.Now;

        // Enum du diagramme : TEXT, IMAGE, FILE
        public string contentType { get; set; } = "TEXT";

        // --- Méthode métier du diagramme ---

        public void markAsRead(string userId)
        {
            // Logique métier : Marquer que l'utilisateur "userId" a lu ce message.
            // Dans une implémentation simple, on pourrait juste logger l'action 
            // ou mettre à jour un statut "Lu" si un champ existait.
        }
    }
}