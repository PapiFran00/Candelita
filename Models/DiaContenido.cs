using System.ComponentModel.DataAnnotations;

namespace CalendarioCande.Models;

public enum TipoContenido
{
    Foto,
    Galeria,
    Video,
    Vale,
    Carta,
    Musica
}

public class DiaContenido
{
    [Key]
    public int NumeroDia { get; set; } // 1 a 31
    public string Titulo { get; set; } = string.Empty;
    public string Subtitulo { get; set; } = string.Empty;
    public string Mensaje { get; set; } = string.Empty;
    public TipoContenido Tipo { get; set; }
    
    // Rutas relativas dentro de wwwroot (separadas por punto y coma si son múltiples)
    public string? RutasFotos { get; set; }
    public string? RutaVideo { get; set; }
    public string? SpotifyUrl { get; set; }
    
    // Configuración de Vales
    public bool EsVale { get; set; }
    public string? TituloVale { get; set; }
    public string? DescripcionVale { get; set; }
    public string? CodigoVale { get; set; }
    public string? IconoVale { get; set; }
    
    // Distintivos
    public bool EsEspecial { get; set; }
    public string? EtiquetaEspecial { get; set; }
    public string? FraseChistosa { get; set; }
    public string? FraseIntriga { get; set; } // Frase teaser sin spoiler antes de abrir
}
