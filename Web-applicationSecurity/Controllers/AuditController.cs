using BANK.DAL.Data;
using BANK.DAL.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Web_applicationSecurity.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AuditController : ControllerBase
    {
        private readonly AppDbContext _db;

        public AuditController(AppDbContext db)
        {
            _db = db;
        }

        // GET /api/Audit?username=manager&method=POST&statusCode=403&take=20
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<AuditLog>>> GetAll(
            [FromQuery] string? username,
            [FromQuery] string? method,
            [FromQuery] int? statusCode,
            [FromQuery] int take = 50)
        {
            var query = _db.AuditLogs.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(username))
                query = query.Where(x => x.Username == username);
            if (!string.IsNullOrWhiteSpace(method))
                query = query.Where(x => x.Method == method.ToUpper());
            if (statusCode.HasValue)
                query = query.Where(x => x.StatusCode == statusCode.Value);

            return Ok(await query
                .OrderByDescending(x => x.Id)
                .Take(Math.Clamp(take, 1, 500))
                .ToListAsync());
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<AuditLog>> GetById(int id)
        {
            var log = await _db.AuditLogs.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            return log == null ? NotFound() : Ok(log);
        }

        // Any authenticated user can read only their own audit notes.
        [HttpGet("me")]
        [Authorize(Roles = "Admin,Manager,User")]
        public async Task<ActionResult<IEnumerable<AuditLog>>> GetMine(
            [FromQuery] int take = 50)
        {
            var username = User.Identity?.Name;

            return Ok(await _db.AuditLogs.AsNoTracking()
                .Where(x => x.Username == username)
                .OrderByDescending(x => x.Id)
                .Take(Math.Clamp(take, 1, 500))
                .ToListAsync());
        }
    }
}
