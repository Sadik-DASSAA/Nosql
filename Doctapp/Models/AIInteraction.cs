using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Doctapp.Models
{
    public class AIInteraction
    {
        [Key]
        public string id { get; set; } = Guid.NewGuid().ToString();

        public string teleconsultationId { get; set; } = string.Empty;
        public string prompt { get; set; } = string.Empty;   // La question posée à l'IA
        public string response { get; set; } = string.Empty; // La réponse de l'IA

        public DateTime timestamp { get; set; } = DateTime.Now;

        // --- Gestion du type "Map" du diagramme ---

        [NotMapped] // Ce dictionnaire est utilisé dans le code C#
        public Dictionary<string, string> metadata { get; set; } = new Dictionary<string, string>();

        // Ce champ sert à stocker la Map en base de données (format JSON string)
        public string metadataJson { get; set; } = "{}";

        // --- Méthode métier du diagramme ---

        public void logInteraction()
        {
            this.timestamp = DateTime.Now;
            // Ici, on pourrait ajouter une logique pour sérialiser les métadonnées
            // Ex: "Token utilisés", "Modèle IA utilisé (GPT-4)", etc.
        }
    }
}