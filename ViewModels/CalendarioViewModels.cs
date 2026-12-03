using CalendarioCande.Models;

namespace CalendarioCande.ViewModels;

public enum EstadoDiaVisual
{
    DisponibleHoy,
    Abierto,
    BloqueadoFuturo,
    Perdido
}

public class DiaCardViewModel
{
    public int NumeroDia { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Subtitulo { get; set; } = string.Empty;
    public TipoContenido Tipo { get; set; }
    public bool EsEspecial { get; set; }
    public string? EtiquetaEspecial { get; set; }
    public bool Abierto { get; set; }
    public EstadoDiaVisual Estado { get; set; }
    public bool EsVale { get; set; }
    public bool ValeCanjeado { get; set; }
    public string? FotoPreview { get; set; }
    public string MensajeEstado { get; set; } = string.Empty;
    public string FraseIntriga { get; set; } = string.Empty;
}

public class CalendarioIndexViewModel
{
    public List<DiaCardViewModel> Dias { get; set; } = new();
    public int DiaActualArgentina { get; set; }
    public int MesActualArgentina { get; set; }
    public int AnioActualArgentina { get; set; }
    public DateTime FechaActualArgentina { get; set; }
    public bool ModoPruebaActivo { get; set; }
    public DateTime FechaConocieron { get; set; }
    public DateTime FechaAniversario { get; set; }
    public int TotalDiasAbiertos { get; set; }
    public int TotalValesCanjeados { get; set; }
}

public class DiaDetalleViewModel
{
    public int NumeroDia { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Subtitulo { get; set; } = string.Empty;
    public string Mensaje { get; set; } = string.Empty;
    public TipoContenido Tipo { get; set; }
    public List<string> Fotos { get; set; } = new();
    public string? VideoUrl { get; set; }
    public string? SpotifyUrl { get; set; }
    public bool EsVale { get; set; }
    public string? TituloVale { get; set; }
    public string? DescripcionVale { get; set; }
    public string? CodigoVale { get; set; }
    public string? IconoVale { get; set; }
    public bool ValeCanjeado { get; set; }
    public DateTime? FechaCanje { get; set; }
    public bool EsEspecial { get; set; }
    public string? EtiquetaEspecial { get; set; }
    public string? FraseChistosa { get; set; }
    public bool Abierto { get; set; }
    public DateTime FechaActualArgentina { get; set; }
}
