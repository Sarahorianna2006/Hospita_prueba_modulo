namespace Prueba14.Models;

public class Medico
{
    public int Id {get; set;}
    public string Nombre { get; set; }
    public string Documento { get; set; }
    public string Especialidad {get; set;}
    public string Telefono { get; set; }
    public string Correo { get; set; }
    
    public List<Cita> Citas { get; set; } = new();
}