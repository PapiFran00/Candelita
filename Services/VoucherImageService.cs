using System.Text.RegularExpressions;
using CalendarioCande.Models;
using SkiaSharp;

namespace CalendarioCande.Services;

public class VoucherImageService : IDisposable
{
    private readonly SKTypeface _serifBold;
    private readonly SKTypeface _sansRegular;
    private readonly SKTypeface _sansBold;

    public VoucherImageService(IWebHostEnvironment env)
    {
        var fontsDir = Path.Combine(env.WebRootPath, "fonts");
        var playfairPath = Path.Combine(fontsDir, "PlayfairDisplay-Bold.ttf");
        var jakartaRegPath = Path.Combine(fontsDir, "PlusJakartaSans-Regular.ttf");
        var jakartaBoldPath = Path.Combine(fontsDir, "PlusJakartaSans-Bold.ttf");

        _serifBold = File.Exists(playfairPath)
            ? SKTypeface.FromFile(playfairPath)
            : SKTypeface.Default;

        _sansRegular = File.Exists(jakartaRegPath)
            ? SKTypeface.FromFile(jakartaRegPath)
            : SKTypeface.Default;

        _sansBold = File.Exists(jakartaBoldPath)
            ? SKTypeface.FromFile(jakartaBoldPath)
            : _sansRegular;
    }

    public byte[] GenerarTicketPng(DiaContenido contenido, DiaEstado? estado)
    {
        const int width = 1080;
        const int height = 1320;

        using var surface = SKSurface.Create(new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Premul));
        var canvas = surface.Canvas;

        var bgTop = SKColor.Parse("#360b19");
        var bgBottom = SKColor.Parse("#0f171a");
        var cardTop = SKColor.Parse("#2b0b15");
        var cardBottom = SKColor.Parse("#141c20");
        var gold = SKColor.Parse("#d4af37");
        var goldSoft = SKColor.Parse("#f1d68a");
        var cream = SKColor.Parse("#faf5ed");
        var muted = SKColor.Parse("#a7b3b8");
        var darkPill = SKColor.Parse("#0d1316");
        var greenBg = SKColor.Parse("#173327");
        var greenBorder = SKColor.Parse("#2ecc71");
        var greenText = SKColor.Parse("#a3e635");

        var titulo = LimpiarTextoParaFuente(contenido.TituloVale ?? contenido.Titulo);
        var descripcion = LimpiarTextoParaFuente(contenido.DescripcionVale ?? contenido.Mensaje);
        var codigo = LimpiarTextoParaFuente(contenido.CodigoVale ?? $"VALE-DIA-{contenido.NumeroDia:D2}");
        var diaTexto = $"DÍA {contenido.NumeroDia:D2} DE DICIEMBRE  •  31 DÍAS CON VOS";

        var canjeado = estado?.ValeCanjeado ?? false;
        string estadoTexto;
        if (canjeado)
        {
            var fechaArg = estado?.FechaCanje.HasValue == true
                ? DateTime.SpecifyKind(estado.FechaCanje.Value, DateTimeKind.Utc).AddHours(-3)
                : (DateTime?)null;
            estadoTexto = fechaArg.HasValue
                ? $"CANJEADO EL {fechaArg.Value:dd/MM/yyyy}"
                : "VALE CANJEADO";
        }
        else
        {
            estadoTexto = "LISTO PARA CANJEAR CON FRAN";
        }

        // 1. Fondo degradado exterior
        using (var bgPaint = new SKPaint { IsAntialias = true })
        using (var bgShader = SKShader.CreateLinearGradient(
                   new SKPoint(0, 0),
                   new SKPoint(width, height),
                   new[] { bgTop, bgBottom },
                   SKShaderTileMode.Clamp))
        {
            bgPaint.Shader = bgShader;
            canvas.DrawRect(0, 0, width, height, bgPaint);
        }

        // Destello cálido sutil superior
        using (var glowPaint = new SKPaint { IsAntialias = true })
        using (var glowShader = SKShader.CreateRadialGradient(
                   new SKPoint(width / 2f, 260),
                   520,
                   new[] { new SKColor(212, 175, 55, 42), new SKColor(212, 175, 55, 0) },
                   SKShaderTileMode.Clamp))
        {
            glowPaint.Shader = glowShader;
            canvas.DrawCircle(width / 2f, 260, 520, glowPaint);
        }

        // 2. Tarjeta principal con bordes redondeados
        var cardRect = new SKRect(64, 64, width - 64, height - 64);
        using (var cardPaint = new SKPaint { IsAntialias = true })
        using (var cardShader = SKShader.CreateLinearGradient(
                   new SKPoint(64, 64),
                   new SKPoint(width - 64, height - 64),
                   new[] { cardTop, cardBottom },
                   SKShaderTileMode.Clamp))
        {
            cardPaint.Shader = cardShader;
            canvas.DrawRoundRect(cardRect, 40, 40, cardPaint);
        }

        // Borde sutil exterior
        using (var outerBorder = new SKPaint
        {
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 2.5f,
            Color = new SKColor(212, 175, 55, 95)
        })
        {
            canvas.DrawRoundRect(cardRect, 40, 40, outerBorder);
        }

        // Borde dorado punteado interior
        var innerRect = new SKRect(94, 94, width - 94, height - 94);
        using (var dashBorder = new SKPaint
        {
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 4f,
            Color = gold,
            PathEffect = SKPathEffect.CreateDash(new[] { 18f, 12f }, 0)
        })
        {
            canvas.DrawRoundRect(innerRect, 28, 28, dashBorder);
        }

        // Muescas laterales tipo ticket + línea de corte horizontal
        const float tearY = 805f;
        using (var tearPaint = new SKPaint
        {
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 3f,
            Color = new SKColor(212, 175, 55, 140),
            PathEffect = SKPathEffect.CreateDash(new[] { 14f, 12f }, 0)
        })
        {
            canvas.DrawLine(125, tearY, width - 125, tearY, tearPaint);
        }

        using (var notchFill = new SKPaint { IsAntialias = true, Color = bgTop })
        using (var notchStroke = new SKPaint
        {
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 2.5f,
            Color = new SKColor(212, 175, 55, 110)
        })
        {
            canvas.DrawCircle(64, tearY, 32, notchFill);
            canvas.DrawCircle(64, tearY, 32, notchStroke);
            notchFill.Color = bgBottom;
            canvas.DrawCircle(width - 64, tearY, 32, notchFill);
            canvas.DrawCircle(width - 64, tearY, 32, notchStroke);
        }

        // 3. Pill dorada superior "CUPÓN OFICIAL DE AMOR"
        var badgeRect = new SKRect((width - 430) / 2f, 148, (width + 430) / 2f, 208);
        using (var badgePaint = new SKPaint { IsAntialias = true, Color = gold })
        {
            canvas.DrawRoundRect(badgeRect, 30, 30, badgePaint);
        }

        DrawCenteredLine(canvas, "CUPÓN OFICIAL DE AMOR", _sansBold, 24, SKColor.Parse("#1a120b"), width / 2f, 187);

        // Subtítulo del día
        DrawCenteredLine(canvas, diaTexto, _sansBold, 24, goldSoft, width / 2f, 260);

        // Línea divisoria ornamental
        using (var linePaint = new SKPaint
        {
            IsAntialias = true,
            Color = new SKColor(212, 175, 55, 130),
            StrokeWidth = 2f
        })
        {
            canvas.DrawLine(width / 2f - 110, 298, width / 2f + 110, 298, linePaint);
        }

        // 4. Título del Vale (multi-línea centrado)
        var afterTitleY = DrawWrappedCenteredText(
            canvas,
            titulo,
            _serifBold,
            64,
            cream,
            width / 2f,
            405,
            width - 250,
            78);

        // 5. Descripción del Vale (multi-línea centrado)
        var descStartY = Math.Max(afterTitleY + 42, 545);
        DrawWrappedCenteredText(
            canvas,
            descripcion,
            _sansRegular,
            34,
            goldSoft,
            width / 2f,
            descStartY,
            width - 270,
            48);

        // 6. Sección inferior: Código y Estado
        DrawCenteredLine(canvas, "CÓDIGO DE COMPROBANTE", _sansBold, 22, muted, width / 2f, 872);

        var codeRect = new SKRect((width - 620) / 2f, 898, (width + 620) / 2f, 978);
        using (var codeFill = new SKPaint { IsAntialias = true, Color = darkPill })
        using (var codeBorder = new SKPaint
        {
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 2.5f,
            Color = new SKColor(212, 175, 55, 170)
        })
        {
            canvas.DrawRoundRect(codeRect, 18, 18, codeFill);
            canvas.DrawRoundRect(codeRect, 18, 18, codeBorder);
        }
        DrawCenteredLine(canvas, codigo, _sansBold, 36, cream, width / 2f, 951);

        // Pill de estado (Canjeado / Listo)
        var statusRect = new SKRect((width - 620) / 2f, 1002, (width + 620) / 2f, 1070);
        using (var statusFill = new SKPaint
        {
            IsAntialias = true,
            Color = canjeado ? greenBg : new SKColor(212, 175, 55, 36)
        })
        using (var statusBorder = new SKPaint
        {
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 2.5f,
            Color = canjeado ? greenBorder : gold
        })
        {
            canvas.DrawRoundRect(statusRect, 34, 34, statusFill);
            canvas.DrawRoundRect(statusRect, 34, 34, statusBorder);
        }
        DrawCenteredLine(canvas, estadoTexto, _sansBold, 26, canjeado ? greenText : goldSoft, width / 2f, 1046);

        // 7. Firma inferior (con buen aire sobre el borde punteado en y = 1226)
        DrawCenteredLine(canvas, "Para Candela  •  Con todo mi amor, Fran", _serifBold, 30, cream, width / 2f, 1134);
        DrawCenteredLine(canvas, "Mandame este comprobante por WhatsApp para cobrarlo", _sansRegular, 22, muted, width / 2f, 1175);

        using var snapshot = surface.Snapshot();
        using var data = snapshot.Encode(SKEncodedImageFormat.Png, 100);
        return data.ToArray();
    }

    private static void DrawCenteredLine(
        SKCanvas canvas,
        string text,
        SKTypeface typeface,
        float fontSize,
        SKColor color,
        float centerX,
        float baselineY)
    {
        using var font = new SKFont(typeface, fontSize) { Subpixel = true };
        using var paint = new SKPaint { IsAntialias = true, Color = color };
        canvas.DrawText(text, centerX, baselineY, SKTextAlign.Center, font, paint);
    }

    private static float DrawWrappedCenteredText(
        SKCanvas canvas,
        string text,
        SKTypeface typeface,
        float fontSize,
        SKColor color,
        float centerX,
        float startBaselineY,
        float maxWidth,
        float lineHeight)
    {
        using var font = new SKFont(typeface, fontSize) { Subpixel = true };
        using var paint = new SKPaint { IsAntialias = true, Color = color };

        var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var lines = new List<string>();
        var current = string.Empty;

        foreach (var word in words)
        {
            var test = string.IsNullOrEmpty(current) ? word : $"{current} {word}";
            if (font.MeasureText(test) > maxWidth && !string.IsNullOrEmpty(current))
            {
                lines.Add(current);
                current = word;
            }
            else
            {
                current = test;
            }
        }
        if (!string.IsNullOrEmpty(current))
            lines.Add(current);

        float y = startBaselineY;
        foreach (var line in lines)
        {
            canvas.DrawText(line, centerX, y, SKTextAlign.Center, font, paint);
            y += lineHeight;
        }

        return y;
    }

    private static string LimpiarTextoParaFuente(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto)) return string.Empty;
        var limpio = Regex.Replace(texto, @"[\uD800-\uDBFF][\uDC00-\uDFFF]|[\uFE00-\uFE0F\u200D\u2600-\u27BF]", "");
        return Regex.Replace(limpio, @"\s{2,}", " ").Trim();
    }

    public void Dispose()
    {
        if (_serifBold != SKTypeface.Default) _serifBold.Dispose();
        if (_sansRegular != SKTypeface.Default) _sansRegular.Dispose();
        if (_sansBold != SKTypeface.Default && _sansBold != _sansRegular) _sansBold.Dispose();
    }
}
