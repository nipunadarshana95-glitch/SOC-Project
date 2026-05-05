using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KMC_EventAPI.Data;
using KMC_EventAPI.Models;

namespace KMC_EventAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParticipantsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ParticipantsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. GET: api/Participants
        // Dashboard 
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Participant>>> GetParticipants()
        {
            return await _context.Participants.ToListAsync();
        }

        // 2. GET: api/Participants/5
        
        [HttpGet("{id}")]
        public async Task<ActionResult<Participant>> GetParticipant(int id)
        {
            var participant = await _context.Participants.FindAsync(id);

            if (participant == null)
            {
                return NotFound();
            }

            return participant;
        }

        // 3. POST: api/Participants
        
        [HttpPost]
        public async Task<ActionResult<Participant>> PostParticipant(Participant registration)
        {
            
            var eventExists = await _context.Events.AnyAsync(e => e.Id == registration.EventId);

            if (!eventExists)
            {
                
                return BadRequest("The Event ID you entered does not exist in our records.");
            }

            
            _context.Participants.Add(registration);
            await _context.SaveChangesAsync();

            
            return Ok(registration);
        }
    }
}