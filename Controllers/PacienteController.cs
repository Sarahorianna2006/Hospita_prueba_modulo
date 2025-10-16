using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Prueba14.Infrastructure;
using Prueba14.Models;

namespace Prueba14.Controllers;

public class PacienteController : Controller
{
    private readonly AppDbContext _context;
    
    public PacienteController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var pacientes = _context.pacientes.ToList();
            return View(pacientes);
        }
        catch (Exception e)
        {
            Console.WriteLine("Error al mostrar lista de paciente" +e.Message);
            return RedirectToAction("Index");
        }
        
    }
    
    //Crear paciente (desde el formulario principal)
    [HttpPost]
    public async Task<IActionResult> CrearPaciente(Paciente paciente)
    {
        try
        {
            //valida que 'ModelState' sea valido (ej: campos vacios) antes de revisar duplicado de documento
            if (!ModelState.IsValid)
            {
                return View("Index", _context.pacientes.ToList());
            }
        
            //comprueba si el documento no existe ya con un paciente (debe ser unico)
            if (_context.pacientes.Any(p => p.Documento == paciente.Documento))
            {
                ModelState.AddModelError("Documento", "Ya existe un paciente con este documento registrado");
                return View("Index", _context.pacientes.ToList());
            }

            if (ModelState.IsValid)
            {
                _context.pacientes.Add(paciente);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            //si hay errores, recarga la vista con los datos actuales
            return View("Index",  _context.pacientes.ToList());
        }
        catch (Exception e)
        {
            Console.WriteLine("Error al crear paciente" +e.Message);
            return RedirectToAction("Index");
        }
       
    }

    [HttpGet]
    public async Task<IActionResult> EditarPaciente(int id)
    {
        try
        {
            var pacientes = await _context.pacientes.FirstOrDefaultAsync(p => p.Id == id);
            if (pacientes == null) return NotFound();
        
            return View(pacientes);
        }
        catch (Exception e)
        {
            Console.WriteLine("Error" +e.Message);
            return RedirectToAction("Index");
        }
        
    }

    [HttpPost]
    public async Task<IActionResult> EditarPaciente(Paciente paciente)
    {
        try
        {
            var pacienteOriginal = await _context.pacientes.FirstOrDefaultAsync(p => p.Id == paciente.Id);
            if (pacienteOriginal == null) return NotFound();
        
            pacienteOriginal.Nombre = paciente.Nombre;
            pacienteOriginal.Documento = paciente.Documento;
            pacienteOriginal.Edad = paciente.Edad;
            pacienteOriginal.Telefono = paciente.Telefono;
            pacienteOriginal.Correo =  paciente.Correo;
        
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        catch (Exception e)
        {
            Console.WriteLine("Error al editar paciente" +e.Message);
            return RedirectToAction("Index");
        }
        
    }

    public async Task<IActionResult> EliminarPaciente(int id)
    {
        try
        {
            var pacientes = await _context.pacientes.FirstOrDefaultAsync(p => p.Id == id);
            if (pacientes == null) return NotFound();
        
            _context.pacientes.Remove(pacientes);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        catch (Exception e)
        {
            Console.WriteLine("Error al eliminar paciente" +e.Message);
            return RedirectToAction("Index");
        }
        
    }
    
    
}