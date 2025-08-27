using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlateformeDeclaration.Data;
using PlateformeDeclaration.Models;
using System;

namespace PlateformeDeclaration.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DeclarationController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DeclarationController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromForm] DeclarationCadeaux declaration, IFormFile? fichier)
        {
            if (fichier != null)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(fichier.FileName);
                var path = Path.Combine("Uploads", fileName);
                using var stream = new FileStream(path, FileMode.Create);
                await fichier.CopyToAsync(stream);

                declaration.JustificatifPath = path;
            }

            _context.Declarations.Add(declaration);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Déclaration enregistrée avec succès." });
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await _context.Declarations.ToListAsync();
            return Ok(result);
        }
    }
}
