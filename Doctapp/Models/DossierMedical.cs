using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;

namespace Doctapp.Models
{
    public class DossierMedical
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public string id { get; set; } = string.Empty; // Conforme au diagramme

        public string patientId { get; set; } = string.Empty;

        public string groupeSanguin { get; set; } = string.Empty;

        public string antecedents { get; set; } = string.Empty;

        public string allergies { get; set; } = string.Empty;

        public List<string> documents { get; set; } = new List<string>();

        public DateTime dateCreation { get; set; } = DateTime.Now;

        // Liste pour stocker les IDs d'ordonnances (Relation NoSQL/SQL)
        public List<string> ordonnancesIds { get; set; } = new List<string>();

        // --- Méthodes du diagramme ---
        public void ajouterEntree(string type, string contenu) { }
        public void mettreAJour(string champ, object valeur) { }
        public List<string> listerOrdonnances() { return ordonnancesIds; }
    }
}