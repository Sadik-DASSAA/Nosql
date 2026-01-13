using Doctapp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Doctapp.Models
{
    public class Teleconsultation
    {
        [Key]
        public string id { get; set; } = Guid.NewGuid().ToString();

        public string? rendezVousId { get; set; } // Optionnel (0..1)
        public string patientId { get; set; } = string.Empty;
        public string medecinId { get; set; } = string.Empty;

        public DateTime scheduledAt { get; set; }
        public DateTime? startedAt { get; set; }
        public DateTime? endedAt { get; set; }

        public string videoCallLink { get; set; } = string.Empty;
        public string recordingUrl { get; set; } = string.Empty;
        public bool aiAssistanceEnabled { get; set; } = false;

        // Statuts : SCHEDULED, ONGOING, FINISHED, CANCELLED
        public string status { get; set; } = "SCHEDULED";

        // Relations (Listes du diagramme)
        // Note: Cela suppose que vous avez créé la classe ChatMessage. 
        // Sinon, remplacez par List<string> pour simplifier temporairement.
        public List<ChatMessage> chatHistory { get; set; } = new List<ChatMessage>();
        // public List<AIInteraction> aiInteractions { get; set; } = new List<AIInteraction>();

        // --- Méthodes métier du diagramme ---

        public void createSession()
        {
            this.status = "SCHEDULED";
            // Génération simulée d'un lien Jitsi/Zoom/Teams
            this.videoCallLink = $"https://meet.jit.si/doctapp-{this.id}";
        }

        public void startCall()
        {
            if (this.status == "SCHEDULED")
            {
                this.status = "ONGOING";
                this.startedAt = DateTime.Now;
            }
        }

        public void endCall()
        {
            if (this.status == "ONGOING")
            {
                this.status = "FINISHED";
                this.endedAt = DateTime.Now;
            }
        }

        public void sendMessage(string senderId, string content)
        {
            if (this.status == "ONGOING")
            {
                this.chatHistory.Add(new ChatMessage
                {
                    senderId = senderId,
                    content = content,
                    // CORRECTION ICI : Utilisez sentAt au lieu de timestamp
                    sentAt = DateTime.Now,
                    senderRole = "USER" // Valeur par défaut requise
                });
            }
        }
        // Simulation de l'IA
        public string requestAIAssistance(string prompt)
        {
            // Ici, on appellerait une API externe (OpenAI, Azure, etc.)
            return $"Analyse IA pour : {prompt} -> Patient semble présenter des symptômes grippaux.";
        }
    }
}