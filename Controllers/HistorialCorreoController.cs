using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Prueba14.Infrastructure;

namespace Prueba14.Controllers;

public class HistorialCorreoController : Controller
{
    private readonly AppDbContext _context;
    public HistorialCorreoController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var historial = await _context.historialCorreos
            .Include(h => h.Cita)
            .ThenInclude(c => c.Paciente)
            .ToListAsync();
        return View(historial);
    }
}