using CalendarioCande.Data;
using CalendarioCande.Models;
using CalendarioCande.Services;
using CalendarioCande.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CalendarioCande.Controllers;

public class CalendarioController : Controller
{
    private readonly CalendarioDbContext _context;
    private readonly IDateTimeProvider _timeService;
    private readonly VoucherImageService _voucherImageService;
    private readonly CalendarioSettings _settings;
    private readonly ILogger<CalendarioController> _logger;

    public CalendarioController(
        CalendarioDbContext context,
        IDateTimeProvider timeService,
        VoucherImageService voucherImageService,
        IOptions<CalendarioSettings> settings,
        ILogger<CalendarioController> logger)
    {
        _context = context;
        _timeService = timeService;
        _voucherImageService = voucherImageService;
        _settings = settings.Value;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        Response.Headers.CacheControl = "no-store, no-cache, must-revalidate";
        var fechaArg = await _timeService.ObtenerHoraArgentinaAsync();
        var esDiciembre = fechaArg.Month == 12;
        var diaHoy = esDiciembre ? fechaArg.Day : (_timeService.ObtenerDiaSimulado() > 0 ? _timeService.ObtenerDiaSimulado() : 0);
        var desbloquearTodo = _timeService.DesbloquearTodosLosDias();

        var contenidos = await _context.DiasContenido
            .OrderBy(d => d.NumeroDia)
            .ToListAsync();

        var estados = await _context.DiasEstado
            .ToDictionaryAsync(e => e.NumeroDia);

        var cards = new List<DiaCardViewModel>();

        foreach (var c in contenidos)
        {
            estados.TryGetValue(c.NumeroDia, out var estado);
            var estaAbierto = estado?.Abierto ?? false;
            var valeCanjeado = estado?.ValeCanjeado ?? false;

            EstadoDiaVisual estadoVisual;
            string mensajeEstado;

            if (desbloquearTodo)
            {
                // Modo previsualización solicitado para probar la app completa
                estadoVisual = estaAbierto ? EstadoDiaVisual.Abierto : EstadoDiaVisual.DisponibleHoy;
                mensajeEstado = estaAbierto ? "Ya lo descubriste" : "¡Toca para abrir!";
            }
            else
            {
                // Reglas estrictas de producción
                if (c.NumeroDia == diaHoy)
                {
                    estadoVisual = estaAbierto ? EstadoDiaVisual.Abierto : EstadoDiaVisual.DisponibleHoy;
                    mensajeEstado = estaAbierto ? "Revive el momento de hoy" : "¡El regalo de hoy está listo!";
                }
                else if (c.NumeroDia > diaHoy)
                {
                    estadoVisual = EstadoDiaVisual.BloqueadoFuturo;
                    mensajeEstado = $"Disponible el {c.NumeroDia} de diciembre";
                }
                else // c.NumeroDia < diaHoy
                {
                    if (estaAbierto)
                    {
                        estadoVisual = EstadoDiaVisual.Abierto;
                        mensajeEstado = "Abierto a tiempo (recuerdo)";
                    }
                    else
                    {
                        estadoVisual = EstadoDiaVisual.Perdido;
                        mensajeEstado = "Este momento ya pasó y no se abrió a tiempo";
                    }
                }
            }

            // Seleccionar foto de portada
            string? fotoPreview = null;
            if (!string.IsNullOrEmpty(c.RutasFotos))
            {
                var primera = c.RutasFotos.Split(';').FirstOrDefault();
                fotoPreview = primera;
            }

            // Anti-Spoiler Estricto: Un día futuro JAMÁS puede mostrarse abierto aunque hubiese un registro residual
            var mostrarAbierto = estaAbierto && estadoVisual != EstadoDiaVisual.BloqueadoFuturo;
            var tituloMostrar = mostrarAbierto ? c.Titulo : string.Empty;
            var etiquetaMostrar = mostrarAbierto ? c.EtiquetaEspecial : (c.EsEspecial ? "Sorpresa Especial ✨" : null);

            cards.Add(new DiaCardViewModel
            {
                NumeroDia = c.NumeroDia,
                Titulo = tituloMostrar,
                Subtitulo = mostrarAbierto ? c.Subtitulo : string.Empty,
                Tipo = c.Tipo,
                EsEspecial = c.EsEspecial,
                EtiquetaEspecial = etiquetaMostrar,
                Abierto = mostrarAbierto,
                Estado = estadoVisual,
                EsVale = mostrarAbierto && c.EsVale, // No spoilear si es vale hasta abrirlo
                ValeCanjeado = mostrarAbierto && valeCanjeado,
                FotoPreview = mostrarAbierto ? fotoPreview : null, // No mostrar foto hasta abrirlo
                MensajeEstado = mensajeEstado,
                FraseIntriga = mostrarAbierto ? (c.FraseIntriga ?? "Sorpresa...") : string.Empty
            });
        }

        var vm = new CalendarioIndexViewModel
        {
            Dias = cards,
            DiaActualArgentina = diaHoy,
            MesActualArgentina = fechaArg.Month,
            AnioActualArgentina = fechaArg.Year,
            FechaActualArgentina = fechaArg,
            ModoPruebaActivo = desbloquearTodo,
            FechaConocieron = _settings.FechaConocieron,
            FechaAniversario = _settings.FechaInicioRelacion,
            TotalDiasAbiertos = cards.Count(c => c.Abierto),
            TotalValesCanjeados = cards.Count(c => c.ValeCanjeado)
        };

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Detalle(int dia)
    {
        Response.Headers.CacheControl = "no-store, no-cache, must-revalidate";
        if (dia < 1 || dia > 31)
            return BadRequest(new { error = "Día inválido" });

        var contenido = await _context.DiasContenido
            .FirstOrDefaultAsync(d => d.NumeroDia == dia);

        if (contenido == null)
            return NotFound(new { error = "Día no encontrado" });

        var fechaArg = await _timeService.ObtenerHoraArgentinaAsync();
        var diaHoy = (fechaArg.Month == 12) ? fechaArg.Day : (_timeService.ObtenerDiaSimulado() > 0 ? _timeService.ObtenerDiaSimulado() : 0);
        var desbloquearTodo = _timeService.DesbloquearTodosLosDias();

        var estado = await _context.DiasEstado.FirstOrDefaultAsync(e => e.NumeroDia == dia);
        if (estado == null)
        {
            estado = new DiaEstado { NumeroDia = dia };
            await _context.DiasEstado.AddAsync(estado);
        }

        // Validación anti-trampa estricta si no estamos en modo prueba
        if (!desbloquearTodo)
        {
            if (dia > diaHoy)
            {
                return StatusCode(403, new { error = "¡Epa, no seas tramposa amor! 🙈 Todavía falta para este día, ¡la magia es esperar cada sorpresa en su fecha! ✨" });
            }
            if (dia < diaHoy && !estado.Abierto)
            {
                return StatusCode(403, new { error = "Este momento ya pasó y no fue descubierto a tiempo en su fecha 🥺" });
            }
        }

        // Si se abre por primera vez, persistir (UTC para compatibilidad estricta con PostgreSQL/Supabase)
        if (!estado.Abierto)
        {
            estado.Abierto = true;
            estado.FechaApertura = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        var fotos = string.IsNullOrEmpty(contenido.RutasFotos)
            ? new List<string>()
            : contenido.RutasFotos.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList();

        var detalle = new DiaDetalleViewModel
        {
            NumeroDia = contenido.NumeroDia,
            Titulo = contenido.Titulo,
            Subtitulo = contenido.Subtitulo,
            Mensaje = contenido.Mensaje,
            Tipo = contenido.Tipo,
            Fotos = fotos,
            VideoUrl = contenido.RutaVideo,
            SpotifyUrl = contenido.SpotifyUrl,
            EsVale = contenido.EsVale,
            TituloVale = contenido.TituloVale,
            DescripcionVale = contenido.DescripcionVale,
            CodigoVale = contenido.CodigoVale,
            IconoVale = contenido.IconoVale,
            ValeCanjeado = estado.ValeCanjeado,
            FechaCanje = estado.FechaCanje.HasValue
                ? DateTime.SpecifyKind(estado.FechaCanje.Value, DateTimeKind.Utc).AddHours(-3)
                : null,
            EsEspecial = contenido.EsEspecial,
            EtiquetaEspecial = contenido.EtiquetaEspecial,
            FraseChistosa = contenido.FraseChistosa,
            Abierto = estado.Abierto,
            FechaActualArgentina = fechaArg
        };

        if (Request.Headers.XRequestedWith == "XMLHttpRequest")
        {
            return PartialView("_DiaDetalleModal", detalle);
        }

        return Json(detalle);
    }

    [HttpGet]
    public async Task<IActionResult> DescargarVale(int dia, bool inline = false)
    {
        if (dia < 1 || dia > 31)
            return BadRequest("Día inválido");

        var contenido = await _context.DiasContenido
            .FirstOrDefaultAsync(d => d.NumeroDia == dia);

        if (contenido == null || !contenido.EsVale)
            return NotFound("Este día no tiene un vale descargable.");

        var fechaArg = await _timeService.ObtenerHoraArgentinaAsync();
        var diaHoy = (fechaArg.Month == 12) ? fechaArg.Day : (_timeService.ObtenerDiaSimulado() > 0 ? _timeService.ObtenerDiaSimulado() : 0);
        var desbloquearTodo = _timeService.DesbloquearTodosLosDias();

        var estado = await _context.DiasEstado.FirstOrDefaultAsync(e => e.NumeroDia == dia);

        if (!desbloquearTodo)
        {
            if (dia > diaHoy)
                return StatusCode(403, "¡Epa, no seas tramposa amor! Todavía falta para este vale.");
            if (dia < diaHoy && !(estado?.Abierto ?? false))
                return StatusCode(403, "Este día ya pasó y no se abrió a tiempo.");
        }

        var pngBytes = _voucherImageService.GenerarTicketPng(contenido, estado);
        Response.Headers.CacheControl = "no-store, no-cache, must-revalidate";

        if (inline)
        {
            return File(pngBytes, "image/png");
        }

        return File(pngBytes, "image/png", $"Vale-Candela-Dia{dia:D2}.png");
    }

    [HttpPost]
    public async Task<IActionResult> CanjearVale([FromBody] CanjearValeRequest request)
    {
        if (request == null || request.Dia < 1 || request.Dia > 31)
            return BadRequest(new { success = false, message = "Datos inválidos" });

        var contenido = await _context.DiasContenido.FirstOrDefaultAsync(d => d.NumeroDia == request.Dia);
        if (contenido == null || !contenido.EsVale)
            return NotFound(new { success = false, message = "Vale no encontrado" });

        var fechaArg = await _timeService.ObtenerHoraArgentinaAsync();
        var diaHoy = (fechaArg.Month == 12) ? fechaArg.Day : (_timeService.ObtenerDiaSimulado() > 0 ? _timeService.ObtenerDiaSimulado() : 0);
        var desbloquearTodo = _timeService.DesbloquearTodosLosDias();

        var estado = await _context.DiasEstado.FirstOrDefaultAsync(e => e.NumeroDia == request.Dia);
        if (estado == null)
        {
            estado = new DiaEstado { NumeroDia = request.Dia, Abierto = true, FechaApertura = DateTime.UtcNow };
            await _context.DiasEstado.AddAsync(estado);
        }

        if (!desbloquearTodo)
        {
            if (request.Dia > diaHoy)
                return StatusCode(403, new { success = false, message = "¡Epa, no seas tramposa amor! 🙈 Todavía falta para este vale." });
            if (request.Dia < diaHoy && !estado.Abierto)
                return StatusCode(403, new { success = false, message = "Este momento ya pasó y no fue abierto en su fecha 🥺" });
        }

        if (estado.ValeCanjeado)
        {
            var fechaCanjeArg = estado.FechaCanje.HasValue
                ? DateTime.SpecifyKind(estado.FechaCanje.Value, DateTimeKind.Utc).AddHours(-3)
                : (DateTime?)null;
            return Ok(new
            {
                success = true,
                yaCanjeado = true,
                message = "Este vale ya fue canjeado con anterioridad.",
                fechaCanje = fechaCanjeArg?.ToString("dd/MM/yyyy HH:mm")
            });
        }

        estado.Abierto = true;
        estado.FechaApertura ??= DateTime.UtcNow;
        estado.ValeCanjeado = true;
        estado.FechaCanje = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return Ok(new
        {
            success = true,
            yaCanjeado = false,
            message = "¡Vale canjeado con éxito! Preparate Fran que te toca cumplir ❤️",
            fechaCanje = fechaArg.ToString("dd/MM/yyyy HH:mm")
        });
    }

    [HttpPost]
    public async Task<IActionResult> ReiniciarProgreso()
    {
        var estados = await _context.DiasEstado.ToListAsync();
        foreach (var e in estados)
        {
            e.Abierto = false;
            e.FechaApertura = null;
            e.ValeCanjeado = false;
            e.FechaCanje = null;
        }
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}

public class CanjearValeRequest
{
    public int Dia { get; set; }
}
