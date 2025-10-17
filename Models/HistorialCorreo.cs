using System.ComponentModel.DataAnnotations;

namespace Prueba14.Models;

public class HistorialCorreo
{
    public int Id { get; set; }
    [Required]
    public int CitaId { get; set; }
    public Cita Cita { get; set; }
    [Required]
    public string Destinatario { get; set; }
    [Required]
    public string Asunto { get; set; }
    public string? Mensaje { get; set; }
    public bool Enviado { get; set; }
    public DateTime FechaEnvio { get; set; }
    public string? ErrorMensaje { get; set; }
}