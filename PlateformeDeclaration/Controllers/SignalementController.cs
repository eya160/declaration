using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlateformeDeclaration.Models;
using PlateformeDeclaration.Data;

[ApiController]
[Route("api/[controller]")]
public class SignalementController : ControllerBase
{
    private readonly AppDbContext _context;

    public SignalementController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromForm] Signalement signalement, IFormFile? justificatif)
    {
        //mouna1
        if (justificatif != null)
        {
            var fileName = Guid.NewGuid() + Path.GetExtension(justificatif.FileName);
            var path = Path.Combine("Uploads", fileName);
            using var stream = new FileStream(path, FileMode.Create);
            await justificatif.CopyToAsync(stream);

            signalement.JustificatifPath = path;
        }

        _context.Signalements.Add(signalement);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Signalement enregistré." });
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var result = await _context.Signalements.ToListAsync();
        return Ok(result);
    }
}
