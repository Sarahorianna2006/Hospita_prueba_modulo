using Prueba14.Infrastructure;
using Prueba14.Models;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace Prueba14.Services;

public class EmailService
{
    private readonly IConfiguration _config;
    private readonly AppDbContext _context;

    public EmailService(IConfiguration config, AppDbContext context)
    {
        _config = config;
        _context = context;
    }

    public async Task<bool> EnviarCorreoAsync(Cita cita)
    {
        try
        {
            var apiKey = _config["SendGrid:ApiKey"];
            
            var fromEmail = _config["SendGrid:FromEmail"];
            var fromName = _config["SendGrid:FromName"];

            var paciente = await _context.pacientes.FindAsync(cita.PacienteId);
            var medico = await _context.medicos.FindAsync(cita.MedicoId);

            var client = new SendGridClient(apiKey);
            var from = new EmailAddress(fromEmail, fromName);
            var to = new EmailAddress(paciente.Correo, paciente.Nombre);

            var subject = "Confirmación de Cita Médica";
            var plainTextContent = $"Hola {paciente.Nombre}, tu cita con el Dr. {medico.Nombre} es el {cita.Fecha}.";
            var htmlContent = $"<strong>Hola {paciente.Nombre}</strong>,<br>Tu cita con el <b>Dr. {medico.Nombre}</b> es el <b>{cita.Fecha}</b>.";

            var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);
            var response = await client.SendEmailAsync(msg);

            Console.WriteLine($"📧 Estado del envío: {response.StatusCode}");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine("❌ Error al enviar correo: " + ex.Message);
            return false;
        }
    }
}