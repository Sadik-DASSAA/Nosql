using Doctapp.Models; // Namespace unique corrigé
using Doctapp.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Doctapp.Data // Namespace harmonisé pour corriger CS0234
{
    public class DoctAppDbContext : DbContext
    {
        public DoctAppDbContext(DbContextOptions<DoctAppDbContext> options) : base(options)
        {
        }

        // --- 1. Utilisateurs (Héritage Utilisateu) ---
        public DbSet<Utilisateur> Utilisateurs { get; set; } // Classe de base corrigée
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Medecin> Medecins { get; set; }
        public DbSet<Pharmacien> Pharmaciens { get; set; }
        public DbSet<Admin> Admins { get; set; }

        // --- 2. Médical & Planning ---
        public DbSet<Ordonnance> Ordonnances { get; set; } // Doublon supprimé ici
        public DbSet<LigneOrdonnance> LigneOrdonnances { get; set; }
        public DbSet<RendezVous> RendezVous { get; set; }
        public DbSet<Planning> Plannings { get; set; }

        // --- 3. Pharmacie & Produits ---
        public DbSet<Pharmacie> Pharmacies { get; set; }
        public DbSet<Pharmacien> pharmaciens { get; set; }
        public DbSet<Medicament> Medicaments { get; set; }
        public DbSet<CategorieMedicament> CategorieMedicaments { get; set; }
        public DbSet<TypeMedicament> TypeMedicaments { get; set; }
        public DbSet<ClassementMedicament> ClassementMedicaments { get; set; }
        public DbSet<Inventaire> Inventaires { get; set; }
        public DbSet<InventaireMouvement> InventaireMouvements { get; set; } // Modèle
        public DbSet<AlerteStock> AlerteStocks { get; set; }

        public DbSet<LigneOrdonnance> Lign { get; set; }

        // --- 4. Commandes & Logistique ---
        public DbSet<CommandeClient> CommandeClients { get; set; }
        public DbSet<CommandeFournisseur> CommandeFournisseurs { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<RetourFournisseur> RetourFournisseurs { get; set; }
        public DbSet<RetourItem> RetourItems { get; set; }
        public DbSet<Teleconsultation> Teleconsultations { get; set; }


        // --- 5. Ventes & Finances ---
        public DbSet<Vente> Ventes { get; set; }
        public DbSet<VenteItem> VenteItems { get; set; }
        public DbSet<Facture> Factures { get; set; }
        public DbSet<Paiement> Paiements { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Retour> Retours { get; set; }
        public DbSet<CmdRetourVent> CmdRetourVents { get; set; }
        public DbSet<Remboursement> Remboursements { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        //AIAssistance

        public DbSet<AIInteraction> AIInteractions { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration de l'héritage conforme au diagramme Utilisateu
            modelBuilder.Entity<Utilisateur>().ToTable("Users")
                .HasDiscriminator<string>("TypeUtilisateur")
                .HasValue<Medecin>("Medecin")
                .HasValue<Patient>("Patient")
                .HasValue<Pharmacien>("Pharmacien")
                .HasValue<Admin>("Admin");

            // Correction des précisions décimales pour SQL Server
            foreach (var property in modelBuilder.Model.GetEntityTypes()
                .SelectMany(t => t.GetProperties())
                .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
            {
                property.SetColumnType("decimal(18,2)");
            }
        }
    }
}