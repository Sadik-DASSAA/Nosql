using Doctapp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Doctapp.Models // Namespace unifié (minuscule)
{
    public class Medecin : Utilisateur // Héritage de la classe de base validée
    {
        // --- Attributs spécifiques (Minuscules selon diagramme) ---
        public string specialite { get; set; } = string.Empty;
        public string numeroOrdre { get; set; } = string.Empty;
        public string cabinetAdresse { get; set; } = string.Empty;

        // Liste des disponibilités
        public List<string> disponibilites { get; set; } = new List<string>();

        // --- Méthodes du diagramme ---

        // Création d'ordonnance selon la signature du diagramme
        public Ordonnance creerOrdonnance(DossierMedical dm, List<string> lignes)
        {
            return new Ordonnance();
        }

        // Consultation de dossier médical
        public DossierMedical consulterDossier(string dossierId)
        {
            return new DossierMedical();
        }
    }
}