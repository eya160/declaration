using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // nécessaire pour ToListAsync
using PlateformeDeclaration.Models;
using PlateformeDeclaration.Data;
using System;
using System.IO;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class ConseilController : ControllerBase
{
    private readonly AppDbContext _context;

    public ConseilController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromForm] DemandeConseil conseil, IFormFile? fichier)
    {
        if (fichier != null)
        {
            var fileName = Guid.NewGuid() + Path.GetExtension(fichier.FileName);
            var path = Path.Combine("Uploads", fileName);

            using var stream = new FileStream(path, FileMode.Create);
            await fichier.CopyToAsync(stream);

            conseil.FichierPath = path;
        }

        _context.Demandes.Add(conseil);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Demande envoyée." });
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var result = await _context.Demandes.ToListAsync();
        return Ok(result);
    }
}
