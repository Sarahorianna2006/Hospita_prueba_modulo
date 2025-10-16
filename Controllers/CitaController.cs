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
            foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
            {
                Console.WriteLine($"Error en modelo: {error.ErrorMessage}");
            }

            ViewBag.Pacientes = _context.pacientes.ToList();
            ViewBag.Medicos = _context.medicos.ToList();

            var citasInvalidas = await _context.citas
                .Include(c => c.Paciente)
                .Include(c => c.Medico)
                .ToListAsync();

            return View("Index", citasInvalidas);
        }

        // Validar horario duplicado
        bool medicoOcupado = await _context.citas.AnyAsync(c =>
            c.MedicoId == cita.MedicoId && c.Fecha == cita.Fecha);

        bool pacienteOcupado = await _context.citas.AnyAsync(c =>
            c.PacienteId == cita.PacienteId && c.Fecha == cita.Fecha);

        if (medicoOcupado)
            ModelState.AddModelError("Horario", "El médico ya tiene una cita en ese horario.");

        if (pacienteOcupado)
            ModelState.AddModelError("Horario", "El paciente ya tiene una cita en ese horario.");

        if (!ModelState.IsValid)
        {
            ViewBag.Pacientes = _context.pacientes.ToList();
            ViewBag.Medicos = _context.medicos.ToList();

            var citasConError = await _context.citas
                .Include(c => c.Paciente)
                .Include(c => c.Medico)
                .ToListAsync();

            return View("Index", citasConError);
        }

            // Guardar la cita
            _context.citas.Add(cita);
            await _context.SaveChangesAsync();

            // Enviar correo después de guardar
            cita.CorreoEnviado = await _emailService.EnviarCorreoAsync(cita);
            await _context.SaveChangesAsync();

            // Redirigir a Index para recargar todo correctamente
            return RedirectToAction("Index");
        }
        catch (Exception e)
        {
            Console.WriteLine("Error al crear cita: " + e.Message);
            return RedirectToAction("Index");
        }
       
    }

    // Cambiar estado de la cita
    public async Task<IActionResult> CambiarEstado(int id, string estado)
    {
        var cita = await _context.citas.FindAsync(id);
        if (cita == null) return NotFound();

        cita.Estado = estado;
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }
    
    //Cambiar estado de la cita a atendida
    public async Task<IActionResult> MarcarAtendida(int id)
    {
        var cita = await _context.citas.FindAsync(id);
        if (cita == null) return NotFound();
        
        cita.Estado = "Atendido";
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }
    
    //Cambiar estado de la cita a cancelada
    public async Task<IActionResult> MarcarCancelada(int id)
    {
        var cita = await _context.citas.FindAsync(id);
        if (cita == null) return NotFound();
        
        cita.Estado = "Cancelado";
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    
}