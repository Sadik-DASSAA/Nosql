using System;
using System.ComponentModel.DataAnnotations;

namespace Doctapp.Models
{
    // Assurez-vous qu'il n'y a pas le mot "abstract" ou "interface" ici
    public class Utilisateur
    {
        [Key]
        public string id { get; set; } = Guid.NewGuid().ToString();
        public string nom { get; set; } = string.Empty; // Centralisé ici
        public string prenom { get; set; } = string.Empty; // Centralisé ici

        [Required]
        public string email { get; set; } = string.Empty;

        [Required]
        public string motDePasseHash { get; set; } = string.Empty;

        public string telephone { get; set; } = string.Empty;

        public DateTime createdAt { get; set; } = DateTime.Now;
        public DateTime updatedAt { get; set; } = DateTime.Now;

        // Méthodes du diagramme
        public bool authentifier(string motDePasse) => this.motDePasseHash == motDePasse;

        public void modifierProfil(string nouveauTel, string nouvelEmail)
        {
            this.telephone = nouveauTel;
            this.email = nouvelEmail;
            this.updatedAt = DateTime.Now;
        }
    }
}
