/*using Doctapp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DoctApp.Models
{
    /// <summary>
    /// Classe représentant un fournisseur de médicaments.
    /// </summary>
    public class Fournisseur
    {
        [Key]
        public int Id { get; set; }

        // Nom de l'entreprise
        [Required]
        public string NomEntreprise { get; set; }

        // Coordonnées de contact
        public string Telephone { get; set; }
        public string Email { get; set; }
        public string Adresse { get; set; }

        // --- Relations ---

        // Liste des commandes passées à ce fournisseur
        public virtual ICollection<CommandeFournisseur> Commandes { get; set; }

        // --- Méthodes du diagramme ---

        /*public void Ajouter() { /* ... */ //}
       // public void Modifier() { /* ... */ }
       // public void Supprimer() { /* ... */ }
  //  }
//}