using System;
using System.ComponentModel.DataAnnotations;

namespace Doctapp.Models
{
    public class AlerteStock
    {
        [Key]
        public string id { get; set; } = Guid.NewGuid().ToString();
        public string pharmacieId { get; set; } = string.Empty;
        public string medicamentId { get; set; } = string.Empty;
        public string message { get; set; } = string.Empty;
        public DateTime dateAlerte { get; set; } = DateTime.Now;
        public DateTime? dateResolution { get; set; }

        // Statuts : BAS, CRITIQUE
        public string niveau { get; set; } = "BAS";

        // --- Méthodes du diagramme ---
        public void trigger()
        {
            this.dateAlerte = DateTime.Now;
        }

        public void resolve()
        {
            this.dateResolution = DateTime.Now;
        }
    }
}