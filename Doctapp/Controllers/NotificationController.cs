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
    public class NotificationController : ControllerBase
    {
        private readonly DoctAppDbContext _context;

        public NotificationController(DoctAppDbContext context)
        {
            _context = context;
        }

        // 1. Envoyer une nouvelle notification (Système ou Admin)
        [HttpPost]
        public async Task<IActionResult> Envoyer([FromBody] Notification notification)
        {
            // Appel de la méthode métier
            notification.envoyer(); //
            
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
            
            return Ok(new { Message = "Notification envoyée", Id = notification.id });
        }

        // 2. Marquer une notification comme lue
        [HttpPut("{id}/Lire")]
        public async Task<IActionResult> MarquerCommeLu(string id)
        {
            var notif = await _context.Notifications.FindAsync(id);
            if (notif == null) return NotFound();

            // Appel de la méthode métier
            notif.marquerCommeLu(); //
            
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Notification marquée comme lue" });
        }

        // 3. Récupérer les notifications non lues d'un utilisateur
        [HttpGet("User/{userId}")]
        public async Task<IActionResult> GetByUser(string userId)
        {
            var notifications = await _context.Notifications
                .Where(n => n.userId == userId && !n.estLu)
                .OrderByDescending(n => n.dateEnvoi)
                .ToListAsync();
                
            return Ok(notifications);
        }
    }
}