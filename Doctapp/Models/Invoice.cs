using System;
using System.ComponentModel.DataAnnotations;

namespace Doctapp.Models
{
    public class Invoice
    {
        [Key]
        public string id { get; set; } = Guid.NewGuid().ToString();

        public string paiementId { get; set; } = string.Empty;
        public string venteId { get; set; } = string.Empty;
        public string patientId { get; set; } = string.Empty;

        public DateTime dateEmission { get; set; } = DateTime.Now;
        public decimal totalHT { get; set; }
        public decimal totalTTC { get; set; }

        // --- Méthodes métier du diagramme ---

        public void genererPDF()
        {
            // Simulation de la génération du PDF (nécessiterait une librairie comme iTextSharp)
            // Dans un vrai cas, cela créerait un fichier physique sur le serveur.
            Console.WriteLine($"Génération du PDF pour la facture {this.id}...");
        }

        public void envoyerParEmail(string email)
        {
            // Simulation de l'envoi SMTP
            if (!string.IsNullOrEmpty(email))
            {
                Console.WriteLine($"Envoi de la facture {this.id} à {email}");
            }
        }
    }
}