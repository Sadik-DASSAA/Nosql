using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Doctapp.Data;
using Doctapp.Models;

namespace Doctapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UtilisateurController : ControllerBase
    {
        private readonly DoctAppDbContext _context;

        public UtilisateurController(DoctAppDbContext context) { _context = context; }

        // 1. Action de connexion
        [HttpPost("Authentifier")]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = await _context.Utilisateurs
                .FirstOrDefaultAsync(u => u.email == email);

            if (user == null || !user.authentifier(password))
            {
                return Unauthorized("Email ou mot de passe incorrect.");
            }

            return Ok(new { Message = "Authentification réussie", UserId = user.id });
        }

        // 2. Action de mise à jour
        [HttpPut("{id}/ModifierProfil")]
        public async Task<IActionResult> UpdateProfile(string id, string tel, string email)
        {
            var user = await _context.Utilisateurs.FindAsync(id);
            if (user == null) return NotFound();

            user.modifierProfil(tel, email);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Profil mis à jour", Date = user.updatedAt });
        }

        // 3. Inscription
        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] Utilisateur user)
        {
            _context.Utilisateurs.Add(user);
            await _context.SaveChangesAsync();
            return Ok(user);
        }
    }
}