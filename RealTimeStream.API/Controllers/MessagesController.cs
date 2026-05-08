using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealTimeStream.Domain.Entities;
using RealTimeStream.Infrastructure.Data;

namespace RealTimeStream.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MessagesController : ControllerBase
    {
        private readonly DataContext _context;

        public MessagesController(DataContext context)
        {
            _context = context;
        }

        // Cette méthode permet de récupérer les 50 derniers messages
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetHistory()
        {
            return await _context.Messages
                .Include(m => m.Sender) // On inclut l'utilisateur pour avoir son nom
                .OrderBy(m => m.SentAt)
                .Take(50)
                .Select(m => new 
                {
                    user = m.Sender.Username,
                    content = m.Content,
                    sentAt = m.SentAt
                })
                .ToListAsync();
        }
    }
}