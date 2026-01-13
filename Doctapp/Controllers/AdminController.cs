using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Doctapp.Data;
using Doctapp.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Doctapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly DoctAppDbContext _context;

        public AdminController(DoctAppDbContext context) { _context = context; }

        // 1. Action: gererUtilisateurs()
        // Cette route renvoie la liste des utilisateurs pour que l'admin puisse les gérer
        [HttpGet("Utilisateurs")]
        public async Task<IActionResult> GererUtilisateurs()
        {
            // Dans une vraie app, on vérifie ici si le demandeur est bien Admin
            var utilisateurs = await _context.Utilisateurs.ToListAsync();
            return Ok(new { Action = "Gestion des utilisateurs", Data = utilisateurs });
        }

        // 2. Action: voirStatistiques()
        [HttpGet("Statistiques")]
        public async Task<IActionResult> VoirStatistiques()
        {
            // Agrégation de données globales
            var stats = new
            {
                NombrePatients = await _context.Patients.CountAsync(),
                NombreVentes = await _context.Ventes.CountAsync(),
                StockFaible = await _context.Inventaires.CountAsync(i => i.quantiteActuelle < i.seuilAlerte)
            };
            return Ok(stats);
        }

        // 3. Action: configurerSysteme()
        // Permet de modifier des paramètres globaux (ex: infos Pharmacie)
        [HttpPost("Configuration")]
        public async Task<IActionResult> ConfigurerSysteme([FromBody] Pharmacie config)
        {
            var pharmacie = await _context.Pharmacies.FirstOrDefaultAsync();
            if (pharmacie == null)
            {
                _context.Pharmacies.Add(config);
            }
            else
            {
                pharmacie.nom = config.nom;
                pharmacie.adresse = config.adresse;
                // Mettre à jour d'autres champs de config...
            }
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Système configuré avec succès" });
        }

        // CRUD de base pour créer un Admin
        [HttpPost]
        public async Task<IActionResult> CreateAdmin([FromBody] Admin admin)
        {
            _context.Admins.Add(admin);
            await _context.SaveChangesAsync();
            return Ok(admin);
        }
    }
}