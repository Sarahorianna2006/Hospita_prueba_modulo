using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Prueba14.Models;

public class Cita
{
    public int Id {get; set;}
    
    [Required(ErrorMessage = "Debe seleccionar la fecha de la cita")]
    public DateTime Fecha {get; set;}
    public string Estado { get; set; } = "Pendiente"; // Pendiente | Atendida | Cancelada
    
    //Relacion con paciente
    [Required(ErrorMessage = "Debe seleccionar un paciente")]
    [ForeignKey("Paciente")]
    public int PacienteId {get; set;}
    public Paciente? Paciente {get; set;}
    
    //Relacion con Medico
    [Required(ErrorMessage = "Debe seleccionar un médico")]
    [ForeignKey("Medico")]
    public int MedicoId {get; set;}
    public Medico? Medico {get; set;}
    
    //historial de correo
    public bool CorreoEnviado {get; set;} = false;
}