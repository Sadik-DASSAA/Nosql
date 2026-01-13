using System;
using System.Collections.Generic;

namespace Doctapp.Models // Namespace harmonisé (minuscule)
{
    public class Medicament
    {
        // --- Attributs en minuscules selon le diagramme ---

        public string id { get; set; } = Guid.NewGuid().ToString(); // Correction CS1061

        public string nomCommercial { get; set; } = string.Empty;

        public string nomGenerique { get; set; } = string.Empty;

        public string codeCIP { get; set; } = string.Empty;

        public string forme { get; set; } = string.Empty;

        public string presentation { get; set; } = string.Empty;

        public string dosage { get; set; } = string.Empty;

        public string fabricant { get; set; } = string.Empty;

        public decimal prixUnitaireHT { get; set; }

        public bool necessiteOrdonnance { get; set; }

        public DateTime datePeremption { get; set; }

        public string composition { get; set; } = string.Empty;

        public string indications { get; set; } = string.Empty;

        // --- Méthodes du diagramme ---

        public bool estPerime()
        {
            return DateTime.Now > datePeremption;
        }

        public decimal calculerPrixTTC(decimal tauxTVA)
        {
            return prixUnitaireHT * (1 + tauxTVA / 100);
        }

        public Dictionary<string, object> consulterFicheProduit()
        {
            return new Dictionary<string, object>
            {
                { "nom", nomCommercial },
                { "dosage", dosage },
                { "fabricant", fabricant }
            };
        }
    }
}