

namespace Prueba14.Models;

public class Paciente 
{
    public int Id {get; set;}
    public string Nombre { get; set; }
    public string Documento { get; set; }
    public int Edad {get; set;}
    public string Telefono { get; set; }
    public string Correo { get; set; }
    
    //Relacion del cliente con la mascota
    public virtual ICollection<Cita> Citas {get; set;} = new List<Cita>();
    
}