using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Doctapp.Data;
using Doctapp.Models;
using System;
using System.Threading.Tasks;

namespace Doctapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeleconsultationController : ControllerBase
    {
        private readonly DoctAppDbContext _context;

        public TeleconsultationController(DoctAppDbContext context)
        {
            _context = context;
        }

        // 1. Planifier une téléconsultation (Initialisation)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Teleconsultation session)
        {
            session.createSession(); // Génère le lien et met le statut SCHEDULED
            _context.Teleconsultations.Add(session);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Session créée", Link = session.videoCallLink, Id = session.id });
        }

        // 2. Démarrer l'appel (StartCall)
        [HttpPut("{id}/Start")]
        public async Task<IActionResult> StartCall(string id)
        {
            var session = await _context.Teleconsultations.FindAsync(id);
            if (session == null) return NotFound();

            session.startCall(); // Méthode métier
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Appel démarré", StartedAt = session.startedAt });
        }

        // 3. Terminer l'appel (EndCall)
        [HttpPut("{id}/End")]
        public async Task<IActionResult> EndCall(string id)
        {
            var session = await _context.Teleconsultations.FindAsync(id);
            if (session == null) return NotFound();

            session.endCall(); // Méthode métier
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Appel terminé", Duration = session.endedAt - session.startedAt });
        }

        // 4. Envoyer un message dans le chat (SendMessage)
        [HttpPost("{id}/Message")]
        public async Task<IActionResult> SendMessage(string id, [FromQuery] string senderId, [FromBody] string content)
        {
            var session = await _context.Teleconsultations
                .Include(t => t.chatHistory) // Important pour charger la liste
                .FirstOrDefaultAsync(t => t.id == id);

            if (session == null) return NotFound();

            session.sendMessage(senderId, content);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Message envoyé" });
        }

        // 5. Demander de l'aide à l'IA (RequestAIAssistance)
        [HttpPost("{id}/AskAI")]
        public async Task<IActionResult> AskAI(string id, [FromBody] string prompt)
        {
            var session = await _context.Teleconsultations.FindAsync(id);
            if (session == null) return NotFound();

            if (!session.aiAssistanceEnabled)
                return BadRequest("L'assistance IA n'est pas activée pour cette session.");

            var reponse = session.requestAIAssistance(prompt);

            // On pourrait sauvegarder cette interaction ici

            return Ok(new { Prompt = prompt, AIResponse = reponse });
        }
    }
}