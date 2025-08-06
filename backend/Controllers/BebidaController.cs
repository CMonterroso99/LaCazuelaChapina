using LaCazuelaChapina.Api.Data;
using LaCazuelaChapina.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace LaCazuelaChapina.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BebidasController : ControllerBase
{
    private readonly AppDbContext _context;

    public BebidasController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult GetBebidas()
    {
        return Ok(_context.Bebidas.ToList());
    }

    [HttpPost]
    public IActionResult AddBebida(Bebida bebida)
    {
        _context.Bebidas.Add(bebida);
        _context.SaveChanges();
        return CreatedAtAction(nameof(GetBebidas), new { id = bebida.Id }, bebida);
    }
}
