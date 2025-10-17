using Prueba14.Infrastructure;
using Prueba14.Models;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace Prueba14.Services;

public class EmailService
{
    private readonly string _apiKey;
    private readonly AppDbContext _context;

    public EmailService(IConfiguration config, AppDbContext context)
    {
        _apiKey = config["SendGrid:ApiKey"];
        _context = context;
    }

    public async Task<bool> EnviarCorreoAsync(Cita cita)
    {
        try
        {
            var paciente = await _context.pacientes.FindAsync(cita.PacienteId);
            var medico = await _context.medicos.FindAsync(cita.MedicoId);

            string asunto = $"Confirmación de cita médica - {medico.Nombre}";
            string mensaje = $"Hola {paciente.Nombre}, tu cita con el Dr. {medico.Nombre} está programada para el {cita.Fecha:dd/MM/yyyy HH:mm}.";

            var client = new SendGridClient(_apiKey);
            var from = new EmailAddress("tu_correo@dominio.com", "Clínica San Miguel");
            var to = new EmailAddress(paciente.Correo, paciente.Nombre);
            var msg = MailHelper.CreateSingleEmail(from, to, asunto, mensaje, mensaje);
            var response = await client.SendEmailAsync(msg);

            bool enviado = response.StatusCode == System.Net.HttpStatusCode.Accepted;

            // Guardar historial
            var historial = new HistorialCorreo
            {
                CitaId = cita.Id,
                Destinatario = paciente.Correo,
                Asunto = asunto,
                Mensaje = mensaje,
                Enviado = enviado,
                FechaEnvio = DateTime.Now,
                ErrorMensaje = enviado ? null : response.StatusCode.ToString()
            };

            _context.historialCorreos.Add(historial);
            await _context.SaveChangesAsync();

            Console.WriteLine($"📧 Historial registrado para {paciente.Nombre} ({paciente.Correo}) - Estado: {enviado}");

            return enviado;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error al enviar correo: {ex.Message}");

            // Registrar error en historial
            var historialError = new HistorialCorreo
            {
                CitaId = cita.Id,
                Destinatario = "Desconocido",
                Asunto = "Error en envío",
                Mensaje = null,
                Enviado = false,
                FechaEnvio = DateTime.Now,
                ErrorMensaje = ex.Message
            };

            _context.historialCorreos.Add(historialError);
            await _context.SaveChangesAsync();

            return false;
        }
    }

}