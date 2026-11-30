using System.ComponentModel.DataAnnotations;

namespace CalendarioCande.Models;

public class DiaEstado
{
    [Key]
    public int NumeroDia { get; set; } // 1 a 31
    public bool Abierto { get; set; }
    public DateTime? FechaApertura { get; set; }
    public bool ValeCanjeado { get; set; }
    public DateTime? FechaCanje { get; set; }
    public string? NotaPareja { get; set; }
}
