using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Prueba14.Infrastructure;
using Prueba14.Models;

namespace Prueba14.Controllers;

public class MedicoController : Controller
{
    private readonly AppDbContext _context;
    
    public MedicoController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var medicos = _context.medicos.ToList();
            return View(medicos);
        }
        catch (Exception e)
        {
            Console.WriteLine("Error al mostrar lista de medicos" +e.Message);
            return RedirectToAction("Index");
        }
    }
    
    //Crear medico (desde el formulario principal)
    [HttpPost]
    public async Task<IActionResult> CrearMedico(Medico medico)
    {
        try
        {
            //valida que 'ModelState' sea valido (ej: campos vacios) antes de revisar duplicado de documento
            if (!ModelState.IsValid)
            {
                return View("Index", _context.pacientes.ToList());
            }
        
            //comprueba si el documento no existe ya con un paciente (debe ser unico)
            if (_context.pacientes.Any(p => p.Documento == medico.Documento))
            {
                ModelState.AddModelError("Documento", "Ya existe un medico con este documento registrado");
                return View("Index", _context.medicos.ToList());
            }
            

            if (ModelState.IsValid)
            {
                _context.medicos.Add(medico);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            
            //si hay errores, recarga la vista con los datos actuales
            return View("Index",  _context.medicos.ToList()); 
        }
        catch (Exception e)
        {
            Console.WriteLine("Error al crear medico" +e.Message);
            return RedirectToAction("Index");
        }
    }

    [HttpGet]
    public async Task<IActionResult> EditarMedico(int id)
    {
        try
        {
            var medicos = await _context.medicos.FirstOrDefaultAsync(m => m.Id == id);
            if (medicos == null) return NotFound();
            
            return View(medicos);
        }
        catch (Exception e)
        {
            Console.WriteLine("Error" +e.Message);
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public async Task<IActionResult> EditarMedico(Medico medico)
    {
        try
        {
            var medicoOriginal = await _context.medicos.FirstOrDefaultAsync(m => m.Id == medico.Id);
            if (medicoOriginal == null) return NotFound();
            
            medicoOriginal.Nombre = medico.Nombre;
            medicoOriginal.Documento = medico.Documento;
            medicoOriginal.Especialidad = medico.Especialidad;
            medicoOriginal.Telefono = medico.Telefono;
            medicoOriginal.Correo = medico.Correo;

            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        catch (Exception e)
        {
            Console.WriteLine("Error al editar medico" +e.Message);
            return RedirectToAction("Index");
        }
    }

    public async Task<IActionResult> EliminarMedico(int id)
    {
        try
        {
            var medicos = await _context.medicos.FirstOrDefaultAsync(m => m.Id == id);
            if (medicos == null) return NotFound();
            
            _context.medicos.Remove(medicos);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        catch (Exception e)
        {
            Console.WriteLine("Error al eliminar medico" +e.Message);
            return RedirectToAction("Index");
        }
    }
}