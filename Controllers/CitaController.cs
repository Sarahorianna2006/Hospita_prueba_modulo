using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Prueba14.Infrastructure;
using Prueba14.Models;
using Prueba14.Services;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace Prueba14.Controllers;

public class CitaController : Controller
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _config;
    private readonly EmailService _emailService;
    
    public CitaController(AppDbContext context, IConfiguration config, EmailService emailService)
    {
        _context = context;
        _config = config;
        _emailService = emailService;
    }

    // Mostrar citas
    public async Task<IActionResult> Index()
    {
        try
        {
            var citas = await _context.citas
                .Include(c => c.Paciente)
                .Include(c => c.Medico)
                .ToListAsync();
        
            //llenar los viewbag para el formulario de creacion
            ViewBag.Pacientes = _context.pacientes.ToList();
            ViewBag.Medicos = _context.medicos.ToList();

            return View(citas);
        }
        catch (Exception e)
        {
            Console.WriteLine("Error al mostrar lista de paciente" +e.Message);
            TempData["Error"] = "Error al mostrar lista de paciente";
            return RedirectToAction("Index");
        }
        
    }
    
    // Crear cita (crear)
    [HttpPost]
    public async Task<IActionResult> CrearCita(Cita cita)
    {
        try
    {
        Console.WriteLine($"PacienteId={cita.PacienteId}, MedicoId={cita.MedicoId}, Fecha={cita.Fecha}");

        // Si el modelo no es válido (faltan campos requeridos)
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Por favor completa todo el formulario";
            return RedirectToAction("Index");
        }

        // Validar horario duplicado
        bool medicoOcupado = await _context.citas.AnyAsync(c =>
            c.MedicoId == cita.MedicoId && c.Fecha == cita.Fecha);

        bool pacienteOcupado = await _context.citas.AnyAsync(c =>
            c.PacienteId == cita.PacienteId && c.Fecha == cita.Fecha);

        if (medicoOcupado)
        {
            TempData["Error"] = "El medico ya tiene una cita en este horario";
            ModelState.AddModelError("Horario", "El médico ya tiene una cita en ese horario.");
            return RedirectToAction("Index");
        }

        if (pacienteOcupado)
        {
            TempData["Error"] = "El paciente ya tiene una cita en este horario";
            ModelState.AddModelError("Horario", "El paciente ya tiene una cita en ese horario.");
            return RedirectToAction("Index");
        }

            // Guardar la cita
            _context.citas.Add(cita);
            await _context.SaveChangesAsync();

            // Enviar correo después de guardar
            cita.CorreoEnviado = await _emailService.EnviarCorreoAsync(cita);
            await _context.SaveChangesAsync();
            TempData["Sucess"] = "La cita fue registrada con exito";
            return RedirectToAction("Index");
        }
        catch (Exception e)
        {
            Console.WriteLine("Error al crear cita: " + e.Message);
            TempData["Error"] = "Error al crear cita, intente nuevamente";
            return RedirectToAction("Index");
        }
       
    }
    

    // Cambiar estado de la cita
    public async Task<IActionResult> CambiarEstado(int id, string estado)
    {
        var cita = await _context.citas.FindAsync(id);
        if (cita == null)
        {
            TempData["Error"] = "No se encontro la cita";
            return RedirectToAction("Index");
        }

        cita.Estado = estado;
        await _context.SaveChangesAsync();
        
        TempData["Sucess"] = $"Estado de la cita actualizado a {estado}";
        return RedirectToAction("Index");
    }
    
    //Cambiar estado de la cita a atendida
    public async Task<IActionResult> MarcarAtendida(int id)
    {
        var cita = await _context.citas.FindAsync(id);
        if (cita == null)
        {
            TempData["Error"] = "No se encontro la cita";
            return RedirectToAction("Index");
        }
        
        cita.Estado = "Atendido";
        await _context.SaveChangesAsync();
        TempData["Success"] = "Cita marcada como atendida";
        return RedirectToAction("Index");
    }
    
    //Cambiar estado de la cita a cancelada
    public async Task<IActionResult> MarcarCancelada(int id)
    {
        var cita = await _context.citas.FindAsync(id);
        if (cita == null)
        {
            TempData["Error"] = "No se encontro la cita";
            return RedirectToAction("Index");
        }
        
        cita.Estado = "Cancelado";
        await _context.SaveChangesAsync();
        TempData["Success"] = "La cita fue cancelada con exito";
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> EliminarCita(int id)
    {
        try
        {
            var citas = await _context.citas.FirstOrDefaultAsync(c =>  c.Id == id);
            if (citas == null)
            {
                TempData["Error"] = "No se encontro la cita a eliminar";
                return RedirectToAction("Index");
            }
            
            _context.citas.Remove(citas);
            await _context.SaveChangesAsync();
            TempData["Sucess"] = "Cita Eliminado";
            return RedirectToAction("Index");
        }
        catch (Exception e)
        {
            Console.WriteLine("Error al eliminar cita" +e.Message);
            return RedirectToAction("Index");
        }
    }
}