using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Doctapp.Data;
using Doctapp.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Doctapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatMessageController : ControllerBase
    {
        private readonly DoctAppDbContext _context;

        public ChatMessageController(DoctAppDbContext context) { _context = context; }

        // 1. Envoyer un message
        [HttpPost]
        public async Task<IActionResult> Envoyer([FromBody] ChatMessage message)
        {
            message.sentAt = DateTime.Now; // Force la date serveur

            _context.ChatMessages.Add(message);
            await _context.SaveChangesAsync();
            return Ok(message);
        }

        // 2. Récupérer l'historique d'une téléconsultation
        [HttpGet("Teleconsultation/{teleconsultationId}")]
        public async Task<IActionResult> GetHistorique(string teleconsultationId)
        {
            var messages = await _context.ChatMessages
                .Where(m => m.teleconsultationId == teleconsultationId)
                .OrderBy(m => m.sentAt) // Ordre chronologique
                .ToListAsync();

            return Ok(messages);
        }

        // 3. Marquer un message comme lu (Action: markAsRead)
        [HttpPut("{id}/Lu")]
        public async Task<IActionResult> MarkAsRead(string id, [FromQuery] string userId)
        {
            var msg = await _context.ChatMessages.FindAsync(id);
            if (msg == null) return NotFound();

            if (string.IsNullOrEmpty(userId)) return BadRequest("UserId requis");

            msg.markAsRead(userId); // Appel méthode métier

            await _context.SaveChangesAsync();
            return Ok(new { Message = "Message marqué comme lu" });
        }
    }
}