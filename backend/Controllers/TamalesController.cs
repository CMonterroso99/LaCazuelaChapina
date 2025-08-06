using Microsoft.AspNetCore.Mvc;
using LaCazuelaChapina.Api.Models;

namespace LaCazuelaChapina.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TamalesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TamalesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Tamal>> GetTamales()
        {
            return Ok(_context.Tamales.ToList());
        }
    }
}
