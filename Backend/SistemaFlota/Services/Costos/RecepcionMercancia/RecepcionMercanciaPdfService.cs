
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using SistemaFlota.Services.Pdf.Components;
using SistemaFlota.Services.Pdf.Styles;

namespace SistemaFlota.Services.Pdf.RecepcionMercancia;

public class RecepcionMercanciaPdfService : IRecepcionMercanciaPdfService
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public RecepcionMercanciaPdfService(
        AppDbContext context,
        IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    public async Task<byte[]> GenerarPdfAsync(int idRecepcion)
    {
        var recepcion = await _context.RecepcionesMercancias
            .AsNoTracking()
            .Include(r => r.OrdenCompra)
                .ThenInclude(o => o.Proveedor)
            .Include(r => r.OrdenCompra)
                .ThenInclude(o => o.UsuarioCierreParcial)
            .Include(r => r.Detalles)
                .ThenInclude(d => d.OrdenCompraDetalle)
                    .ThenInclude(od => od.Material)
            .Include(r => r.UsuarioConfirmacion)
            .FirstOrDefaultAsync(r => r.Id == idRecepcion);

        if (recepcion == null)
            throw new Exception("La recepción de mercancía no existe.");

        var empresa = await _context.ConfiguracionEmpresa
            .AsNoTracking()
            .FirstOrDefaultAsync();

        if (empresa == null)
            throw new Exception("No existe la configuración de la empresa.");

        var documento = Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(QuestPDF.Helpers.PageSizes.A4);

                page.MarginHorizontal(30);
                page.MarginVertical(25);

                page.DefaultTextStyle(x => x.FontSize(9));

                ConstruirDocumento(page, recepcion, empresa);
            });
        });

        return documento.GeneratePdf();
    }

    private void ConstruirDocumento(
        PageDescriptor page,
        Models.Costos.RecepcionMercancias.RecepcionMercancia recepcion,
        ConfiguracionEmpresa empresa)
    {
        page.Content()
            .PaddingVertical(10)
            .Column(col =>
            {
                col.Spacing(14);

                // ENCABEZADO
                col.Item().Element(x =>
                    HeaderEmpresa.Dibujar(
                        x,
                        ObtenerLogo(),
                        empresa,
                        "RECEPCIÓN DE MERCANCÍA",
                        "F-GC-009 V2",
                        "30/07/2026",
                        recepcion.NumeroRecepcion));

                // NOTA INICIAL
                col.Item().Element(x =>
                    DibujarNotaInicial(x));

                // INFORMACIÓN GENERAL
                col.Item().Row(row =>
                {
                    row.RelativeItem()
                        .Element(x => DibujarDatosRecepcion(x, recepcion));

                    row.ConstantItem(12);

                    row.RelativeItem()
                        .Element(x => DibujarDatosOrden(x, recepcion));
                });

                // TRANSPORTE
                col.Item().Element(x =>
                    DibujarTransporte(x, recepcion));

                // OBSERVACIONES
                col.Item().Element(x =>
                    DibujarObservacionesGenerales(x, recepcion));

                // HISTORIAL COMPLETO
                DibujarEntregas(col, recepcion);

                // RESUMEN GENERAL
                DibujarResumen(col, recepcion);

                // NOTA FINAL
                col.Item().Element(x =>
                    DibujarNotaFinal(x));
            });

        page.Footer()
            .PaddingTop(10)
            .Element(container =>
                FooterEmpresa.Dibujar(container));
    }

    // NOTA INICIAL

    private void DibujarNotaInicial(IContainer container)
    {
        container
            .Background(PdfColors.GrisClaro)
            .Border(1)
            .BorderColor(PdfColors.GrisClaro)
            .CornerRadius(6)
            .Padding(12)
            .Column(col =>
            {
                col.Spacing(5);

                col.Item()
                    .Text("NOTA")
                    .Bold()
                    .FontSize(9)
                    .FontColor(PdfColors.VerdePrincipal);

                col.Item()
                    .Text(
                        "Las verificaciones consisten en comprobar la documentación, " +
                        "condiciones de transporte y características físicas de la " +
                        "materia prima, de acuerdo con los criterios de calidad " +
                        "definidos en el procedimiento de recepción de materias primas.")
                    .FontSize(8)
                    .FontColor(PdfColors.AzulOscuro);
            });
    }

    // DATOS DE RECEPCIÓN

    private void DibujarDatosRecepcion(
        IContainer container,
        Models.Costos.RecepcionMercancias.RecepcionMercancia recepcion)
    {
        Card.Dibujar(container, "DATOS DE LA RECEPCIÓN", contenido =>
        {
            contenido.Spacing(10);

            contenido.Item().Row(row =>
            {
                row.RelativeItem().Column(c =>
                {
                    c.Item().Text("Número").Style(PdfStyles.Label);
                    c.Item()
                        .Text(recepcion.NumeroRecepcion ?? "-")
                        .Style(PdfStyles.Valor);
                });

                row.RelativeItem().Column(c =>
                {
                    c.Item().Text("Fecha").Style(PdfStyles.Label);
                    c.Item()
                        .Text(recepcion.FechaRecepcion.ToString("dd/MM/yyyy HH:mm"))
                        .Style(PdfStyles.Valor);
                });
            });

            contenido.Item().Row(row =>
            {
                row.RelativeItem().Column(c =>
                {
                    c.Item().Text("Recibe").Style(PdfStyles.Label);
                    c.Item()
                        .Text(recepcion.Recibe ?? "-")
                        .Style(PdfStyles.Valor);
                });

                row.RelativeItem().Column(c =>
                {
                    c.Item().Text("Cargo").Style(PdfStyles.Label);
                    c.Item()
                        .Text(recepcion.Cargo ?? "-")
                        .Style(PdfStyles.Valor);
                });
            });
        });
    }

    // ORDEN DE COMPRA

    private void DibujarDatosOrden(
        IContainer container,
        Models.Costos.RecepcionMercancias.RecepcionMercancia recepcion)
    {
        Card.Dibujar(container, "ORDEN DE COMPRA", contenido =>
        {
            contenido.Spacing(10);

            contenido.Item().Row(row =>
            {
                row.RelativeItem().Column(c =>
                {
                    c.Item().Text("Número").Style(PdfStyles.Label);
                    c.Item()
                        .Text(recepcion.OrdenCompra?.Numero ?? "-")
                        .Style(PdfStyles.Valor);
                });

                row.RelativeItem().Column(c =>
                {
                    c.Item().Text("Proveedor").Style(PdfStyles.Label);
                    c.Item()
                        .Text(recepcion.OrdenCompra?.Proveedor?.Nombre ?? "-")
                        .Style(PdfStyles.Valor)
                        .FontSize(7);
                });
            });

            contenido.Item().Row(row =>
            {
                row.RelativeItem().Column(c =>
                {
                    c.Item().Text("Fecha").Style(PdfStyles.Label);
                    c.Item()
                        .Text(recepcion.OrdenCompra?.FechaOrden.ToString("dd/MM/yyyy") ?? "-")
                        .Style(PdfStyles.Valor);
                });

                row.RelativeItem().Column(c =>
                {
                    c.Item().Text("Entrega").Style(PdfStyles.Label);
                    c.Item()
                        .Text(recepcion.OrdenCompra?.FechaEntrega?.ToString("dd/MM/yyyy") ?? "-")
                        .Style(PdfStyles.Valor);
                });
            });

            contenido.Item().Column(c =>
            {
                c.Item().Text("Estado").Style(PdfStyles.Label);
                c.Item()
                    .Text(recepcion.OrdenCompra?.Estado ?? "-")
                    .Style(PdfStyles.Valor);
            });
        });
    }

    // TRANSPORTE
    private void DibujarTransporte(
        IContainer container,
        Models.Costos.RecepcionMercancias.RecepcionMercancia recepcion)
    {
        Card.Dibujar(container, "INFORMACIÓN DEL TRANSPORTE", contenido =>
        {
            contenido.Spacing(10);

            contenido.Item().Row(row =>
            {
                row.RelativeItem().Column(c =>
                {
                    c.Item().Text("Conductor").Style(PdfStyles.Label);
                    c.Item()
                        .Text(recepcion.Conductor ?? "-")
                        .Style(PdfStyles.Valor);
                });

                row.RelativeItem().Column(c =>
                {
                    c.Item().Text("Transportadora").Style(PdfStyles.Label);
                    c.Item()
                        .Text(recepcion.Transportadora ?? "-")
                        .Style(PdfStyles.Valor);
                });
            });

            contenido.Item().Row(row =>
            {
                row.RelativeItem().Column(c =>
                {
                    c.Item().Text("Tipo documento").Style(PdfStyles.Label);
                    c.Item()
                        .Text(recepcion.TipoDocumento ?? "-")
                        .Style(PdfStyles.Valor);
                });

                row.RelativeItem().Column(c =>
                {
                    c.Item().Text("Embalaje adecuado").Style(PdfStyles.Label);
                    c.Item()
                        .Text(recepcion.EmbalajeAdecuado ? "Sí" : "No")
                        .Style(PdfStyles.Valor);
                });
            });
        });
    }

    // OBSERVACIONES GENERALES

    private void DibujarObservacionesGenerales(
        IContainer container,
        Models.Costos.RecepcionMercancias.RecepcionMercancia recepcion)
    {
        Card.Dibujar(container, "OBSERVACIONES GENERALES", contenido =>
        {
            var observaciones = string.IsNullOrWhiteSpace(recepcion.Observaciones)
                ? "Sin observaciones generales."
                : recepcion.Observaciones.Trim();

            contenido.Item()
                .Text(observaciones)
                .Style(PdfStyles.Valor);
        });
    }

    // HISTORIAL DE ENTREGAS
    private void DibujarEntregas(
        ColumnDescriptor col,
        Models.Costos.RecepcionMercancias.RecepcionMercancia recepcion)
    {
        var entregas = recepcion.Detalles
            .GroupBy(d => d.NumeroEntrega)
            .OrderBy(g => g.Key)
            .ToList();

        col.Item()
            .PaddingTop(5)
            .Text("HISTORIAL DE ENTREGAS")
            .Style(PdfStyles.Subtitulo);

        foreach (var entrega in entregas)
        {
            var detallesEntrega = entrega
                .OrderBy(x => x.Id)
                .ToList();

            if (!detallesEntrega.Any())
                continue;

            var fecha = detallesEntrega.Min(x => x.FechaEntrega);

            var detallesKg = detallesEntrega
                .Where(EsKg)
                .ToList();

            var detallesUnd = detallesEntrega
                .Where(EsUnd)
                .ToList();

            var totalKg = detallesKg.Sum(x => x.CantidadRecibida);
            var totalBultos = detallesKg.Sum(x => x.BultosRecibidos);
            var totalUnidades = detallesUnd.Sum(x => x.UnidadesRecibidas);

            var procesada = detallesEntrega.All(x => x.ProcesadoInventario);

            col.Item()
                .PaddingTop(8)
                .Element(x =>
                {
                    Card.Dibujar(x, $"ENTREGA #{entrega.Key}", contenido =>
                    {
                        contenido.Spacing(10);

                        // FECHA Y ESTADO
                        contenido.Item().Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item()
                                    .Text("Fecha de entrega")
                                    .Style(PdfStyles.Label);

                                c.Item()
                                    .Text(fecha.ToString("dd/MM/yyyy HH:mm"))
                                    .Style(PdfStyles.Valor);
                            });

                            row.RelativeItem().Column(c =>
                            {
                                c.Item()
                                    .Text("Estado de inventario")
                                    .Style(PdfStyles.Label);

                                c.Item()
                                    .Text(procesada
                                        ? "Ingresada a inventario"
                                        : "Pendiente de inventario")
                                    .Style(PdfStyles.Valor);
                            });
                        });

                        // TABLA COMPLETA DE MATERIALES
                        contenido.Item()
                            .PaddingTop(5)
                            .Element(tabla =>
                                TablaRecepcionMercancia.Dibujar(
                                    tabla,
                                    detallesEntrega));

                        // RESUMEN DE LA ENTREGA
                        contenido.Item()
                            .PaddingTop(8)
                            .Background(PdfColors.GrisClaro)
                            .CornerRadius(5)
                            .Padding(10)
                            .Row(row =>
                            {
                                row.RelativeItem().Column(c =>
                                {
                                    c.Item()
                                        .Text("TOTAL KG")
                                        .Style(PdfStyles.Label);

                                    c.Item()
                                        .Text(totalKg.ToString("N2"))
                                        .Style(PdfStyles.Total);
                                });

                                row.RelativeItem().Column(c =>
                                {
                                    c.Item()
                                        .Text("BULTOS")
                                        .Style(PdfStyles.Label);

                                    c.Item()
                                        .Text(totalBultos.ToString("N0"))
                                        .Style(PdfStyles.Total);
                                });

                                row.RelativeItem().Column(c =>
                                {
                                    c.Item()
                                        .Text("TOTAL UND")
                                        .Style(PdfStyles.Label);

                                    c.Item()
                                        .Text(totalUnidades.ToString("N0"))
                                        .Style(PdfStyles.Total);
                                });
                            });

                        contenido.Item()
                            .Text($"Total de lotes registrados: {detallesEntrega.Count}")
                            .FontSize(8)
                            .FontColor(PdfColors.AzulOscuro);
                    });
                });
        }
    }

    // RESUMEN GENERAL

    private void DibujarResumen(
        ColumnDescriptor col,
        Models.Costos.RecepcionMercancias.RecepcionMercancia recepcion)
    {
        var detallesKg = recepcion.Detalles
            .Where(EsKg)
            .ToList();

        var detallesUnd = recepcion.Detalles
            .Where(EsUnd)
            .ToList();

        var totalKg = detallesKg.Sum(x => x.CantidadRecibida);
        var totalBultos = detallesKg.Sum(x => x.BultosRecibidos);
        var totalUnidades = detallesUnd.Sum(x => x.UnidadesRecibidas);

        var totalEntregas = recepcion.Detalles
            .Select(x => x.NumeroEntrega)
            .Distinct()
            .Count();

        col.Item()
            .PaddingTop(10)
            .Element(x =>
            {
                Card.Dibujar(x, "RESUMEN GENERAL DE LA RECEPCIÓN", contenido =>
                {
                    contenido.Spacing(12);

                    // CANTIDADES GENERALES
                    contenido.Item()
                        .Background(PdfColors.GrisClaro)
                        .CornerRadius(5)
                        .Padding(12)
                        .Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item()
                                    .Text("ENTREGAS")
                                    .Style(PdfStyles.Label);

                                c.Item()
                                    .Text(totalEntregas.ToString())
                                    .Style(PdfStyles.Total);
                            });

                            row.RelativeItem().Column(c =>
                            {
                                c.Item()
                                    .Text("TOTAL KG")
                                    .Style(PdfStyles.Label);

                                c.Item()
                                    .Text(totalKg.ToString("N2"))
                                    .Style(PdfStyles.Total);
                            });

                            row.RelativeItem().Column(c =>
                            {
                                c.Item()
                                    .Text("BULTOS")
                                    .Style(PdfStyles.Label);

                                c.Item()
                                    .Text(totalBultos.ToString("N0"))
                                    .Style(PdfStyles.Total);
                            });

                            row.RelativeItem().Column(c =>
                            {
                                c.Item()
                                    .Text("TOTAL UND")
                                    .Style(PdfStyles.Label);

                                c.Item()
                                    .Text(totalUnidades.ToString("N0"))
                                    .Style(PdfStyles.Total);
                            });
                        });

                    // SEPARADOR
                    contenido.Item()
                        .LineHorizontal(1)
                        .LineColor(PdfColors.GrisClaro);

                    // VALORES ECONÓMICOS
                    contenido.Item().Text("VALORES DE LA ORDEN")
                        .Bold()
                        .FontSize(9)
                        .FontColor(PdfColors.AzulOscuro);

                    contenido.Item().Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("Subtotal").Style(PdfStyles.Label);
                            c.Item()
                                .Text($"${recepcion.OrdenCompra?.Subtotal:N2}")
                                .Style(PdfStyles.Valor);
                        });

                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("Impuesto").Style(PdfStyles.Label);
                            c.Item()
                                .Text($"${recepcion.OrdenCompra?.ValorImpuesto:N2}")
                                .Style(PdfStyles.Valor);
                        });

                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("Total").Style(PdfStyles.Label);
                            c.Item()
                                .Text($"${recepcion.OrdenCompra?.TotalPagar:N2}")
                                .Style(PdfStyles.Total);
                        });
                    });

                    // CONFIRMACIÓN Y CIERRE
                    contenido.Item()
                        .LineHorizontal(1)
                        .LineColor(PdfColors.GrisClaro);

                    contenido.Item()
                        .Text("CONFIRMACIÓN Y CIERRE DE LA RECEPCIÓN")
                        .Bold()
                        .FontSize(9)
                        .FontColor(PdfColors.AzulOscuro);

                    contenido.Item().Column(c =>
                    {
                        c.Spacing(5);

                        bool cierreParcial = string.Equals(
                            recepcion.OrdenCompra?.Estado,
                            "Confirmada parcialmente",
                            StringComparison.OrdinalIgnoreCase);

                        if (cierreParcial)
                        {
                            c.Item().Text("Estado: Confirmada parcialmente")
                                .Bold()
                                .FontColor(PdfColors.VerdePrincipal);

                            c.Item().Text(
                                $"Usuario del cierre: {recepcion.OrdenCompra?.UsuarioCierreParcial?.Username ?? "---"}");

                            c.Item().Text(
                                $"Fecha del cierre: {(recepcion.OrdenCompra?.FechaCierreParcial.HasValue == true
                                    ? recepcion.OrdenCompra.FechaCierreParcial.Value.ToString("dd/MM/yyyy HH:mm")
                                    : "---")}");

                            c.Item().Text("Motivo del cierre parcial:")
                                .Bold();

                            c.Item()
                                .Background(PdfColors.GrisClaro)
                                .CornerRadius(5)
                                .Padding(8)
                                .Text(
                                    recepcion.OrdenCompra?.MotivoCierreParcial
                                    ?? "Sin motivo registrado.")
                                .FontSize(8);
                        }
                        else
                        {
                            bool confirmada = recepcion.FechaConfirmacion.HasValue;

                            c.Item().Text(
                                $"Estado: {(confirmada ? "Confirmada" : "Pendiente")}");

                            c.Item().Text(
                                $"Usuario: {recepcion.UsuarioConfirmacion?.Username ?? "---"}");

                            c.Item().Text(
                                $"Fecha: {(recepcion.FechaConfirmacion.HasValue
                                    ? recepcion.FechaConfirmacion.Value.ToString("dd/MM/yyyy HH:mm")
                                    : "---")}");
                        }
                    });
                });
            });
    }

    private void DibujarNotaFinal(IContainer container)
    {
        container
            .PaddingTop(8)
            .Background(PdfColors.GrisClaro)
            .Border(1)
            .BorderColor(PdfColors.GrisClaro)
            .CornerRadius(6)
            .Padding(12)
            .Column(col =>
            {
                col.Spacing(5);

                col.Item()
                    .Text("NOTA")
                    .Bold()
                    .FontSize(9)
                    .FontColor(PdfColors.VerdePrincipal);

                col.Item().Text(text =>
                {
                    text.Span(
                        "Los métodos de verificación de las características y los criterios " +
                        "de cumplimiento a tener en cuenta están definidos en el ")
                        .FontSize(8)
                        .FontColor(PdfColors.AzulOscuro);

                    text.Span("\"procedimiento de Pruebas y Ensayos\"")
                        .Bold()
                        .FontSize(8)
                        .FontColor(PdfColors.AzulOscuro);

                    text.Span(" e ")
                        .FontSize(8)
                        .FontColor(PdfColors.AzulOscuro);

                    text.Span("\"Instructivos para Pruebas y Ensayos\"")
                        .Bold()
                        .FontSize(8)
                        .FontColor(PdfColors.AzulOscuro);

                    text.Span(".")
                        .FontSize(8)
                        .FontColor(PdfColors.AzulOscuro);
                });
            });
    }

    //UNIDADES DE MEDIDA
    private static bool EsKg(
        Models.Costos.RecepcionMercancias.RecepcionMercanciaDetalle detalle)
    {
        return string.Equals(
            detalle.OrdenCompraDetalle?.UnidadMedida?.Trim(),
            "KG",
            StringComparison.OrdinalIgnoreCase);
    }

    private static bool EsUnd(
        Models.Costos.RecepcionMercancias.RecepcionMercanciaDetalle detalle)
    {
        return string.Equals(
            detalle.OrdenCompraDetalle?.UnidadMedida?.Trim(),
            "UND",
            StringComparison.OrdinalIgnoreCase);
    }

    private string ObtenerLogo()
    {
        return Path.Combine(
            _environment.ContentRootPath,
            "wwwroot",
            "config",
            "logo.png");
    }
}
