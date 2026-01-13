using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Doctapp.Models
{
    // Classe utilitaire pour représenter un créneau
    public class PlageHoraire
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public DateTime Debut { get; set; }
        public DateTime Fin { get; set; }
        public bool EstLibre { get; set; } = true;
    }

    public class Planning
    {
        [Key]
        public string id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string medecinId { get; set; } = string.Empty;

        // Traduction de "Map disponibilites" du diagramme pour EF Core
        public List<PlageHoraire> disponibilites { get; set; } = new List<PlageHoraire>();

        // --- Méthodes métier du diagramme ---

        public void ajouterPlage(DateTime debut, DateTime fin)
        {
            this.disponibilites.Add(new PlageHoraire { Debut = debut, Fin = fin });
        }

        public void modifierPlage(string plageId, DateTime debut, DateTime fin)
        {
            var plage = this.disponibilites.FirstOrDefault(p => p.Id == plageId);
            if (plage != null)
            {
                plage.Debut = debut;
                plage.Fin = fin;
            }
        }

        public void supprimerPlage(string plageId)
        {
            var plage = this.disponibilites.FirstOrDefault(p => p.Id == plageId);
            if (plage != null)
            {
                this.disponibilites.Remove(plage);
            }
        }

        public List<PlageHoraire> getDisponibilites(DateTime date)
        {
            return this.disponibilites
                .Where(p => p.Debut.Date == date.Date && p.EstLibre)
                .ToList();
        }
    }
}