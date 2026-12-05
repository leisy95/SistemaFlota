using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SistemaFlota;
using SistemaFlota.Services.Pdf.EtiquetasQR.Components;

namespace SistemaFlota.Services.ImpresionEtiquetas;

public class EtiquetasPdfService : IEtiquetasPdfService
{
    private readonly AppDbContext _context;

    public EtiquetasPdfService(AppDbContext context)
    {
        _context = context;
    }


    public async Task<byte[]> GenerarAsync(int recepcionId)
    {
        // Cargar recepción con sus detalles
        var recepcion = await _context.RecepcionesMercancias
            .AsNoTracking()
            .Include(x => x.Detalles)
                .ThenInclude(x => x.OrdenCompraDetalle)
                    .ThenInclude(x => x.Material)
            .Include(x => x.OrdenCompra)
                .ThenInclude(x => x.Proveedor)
            .FirstAsync(x => x.Id == recepcionId);

        // Identificar la última entrega
        int ultimaEntregaActual = recepcion.Detalles.Any()
            ? recepcion.Detalles.Max(x => x.NumeroEntrega)
            : 1;

        // Obtener lotes de la última entrega
        var detallesEntregaActual = recepcion.Detalles
            .Where(x =>
                x.NumeroEntrega == ultimaEntregaActual &&
                x.OrdenCompraDetalle != null &&
                string.Equals(
                    x.OrdenCompraDetalle.UnidadMedida?.Trim(),
                    "KG",
                    StringComparison.OrdinalIgnoreCase) &&
                x.BultosRecibidos > 0)
            .OrderBy(x => x.Id)
            .ToList();

            if (!detallesEntregaActual.Any())
            {
                throw new InvalidOperationException(
                    "No hay bultos de materiales en KG para generar etiquetas en esta entrega.");
            }

        // Obtener bultos de entregas anteriores
        var detallesAnteriores = await _context.RecepcionesMercancias
            .AsNoTracking()
            .Where(x => x.OrdenCompraId == recepcion.OrdenCompraId)
            .SelectMany(x => x.Detalles)
            .Where(x => x.NumeroEntrega < ultimaEntregaActual)
            .ToListAsync();

        var document = Document.Create(document =>
        {
            foreach (var detalle in detallesEntregaActual)
            {
                int bultosActuales = (int)detalle.BultosRecibidos;
                int ordenCompraDetalleId = detalle.OrdenCompraDetalleId;

                // Sumar bultos de entregas anteriores
                int bultosAnteriores = detallesAnteriores
                    .Where(x => x.OrdenCompraDetalleId == ordenCompraDetalleId)
                    .Sum(x => (int)x.BultosRecibidos);

                // Sumar bultos de lotes anteriores de esta entrega
                bultosAnteriores += detallesEntregaActual
                    .Where(x =>
                        x.OrdenCompraDetalleId == ordenCompraDetalleId &&
                        x.Id < detalle.Id)
                    .Sum(x => (int)x.BultosRecibidos);

                // Total de bultos de la orden
                int totalBultos = (int)detalle.OrdenCompraDetalle!.Bultos;

                // Código de trazabilidad
                string numeroOrden = recepcion.OrdenCompra!.Numero;

                string ultimosTresOrden = numeroOrden.Length >= 3
                    ? numeroOrden[^3..]
                    : numeroOrden.PadLeft(3, '0');

                string dia = recepcion.FechaRecepcion.ToString("MM");
                string año = recepcion.FechaRecepcion.ToString("yy");

                string lote = detalle.LoteProveedor?.Trim() ?? "";

                string ultimoNumeroLote = "";

                if (!string.IsNullOrWhiteSpace(lote))
                {
                    ultimoNumeroLote = lote
                        .Split('-')
                        .Last()
                        .Trim();
                }

                string codigoFormateado =
                    $"{ultimosTresOrden} · {dia} · {año} · {ultimoNumeroLote}";

                // Generar una página por cada bulto
                for (int i = 1; i <= bultosActuales; i++)
                {
                    int numeroBulto = bultosAnteriores + i;

                    document.Page(page =>
                    {
                        page.Size(100, 50, Unit.Millimetre);
                        page.Margin(2, Unit.Millimetre);

                        page.Content().Element(container =>
                        {
                            EtiquetaComponent.Dibujar(
                                container,
                                recepcion,
                                detalle,
                                numeroBulto,
                                totalBultos,
                                codigoFormateado);
                        });
                    });
                }
            }
        });

        return document.GeneratePdf();
    }


    // Para generar todas las etiquetas cuando ya esten confirmadas

    public async Task<byte[]> GenerarTodasAsync(int recepcionId)
    {
        var recepcion = await _context.RecepcionesMercancias
            .AsNoTracking()
            .Include(x => x.Detalles)
                .ThenInclude(x => x.OrdenCompraDetalle)
                    .ThenInclude(x => x.Material)
            .Include(x => x.OrdenCompra)
                .ThenInclude(x => x.Proveedor)
            .FirstOrDefaultAsync(x => x.Id == recepcionId);

        if (recepcion == null)
            throw new InvalidOperationException(
                "La recepción solicitada no existe.");

        if (recepcion.OrdenCompra == null)
            throw new InvalidOperationException(
                "La recepción no tiene una orden de compra asociada.");

        // Obtener exclusivamente los detalles KG con bultos.
        var todosLosDetalles = recepcion.Detalles
            .Where(x =>
                x.OrdenCompraDetalle != null &&
                string.Equals(
                    x.OrdenCompraDetalle.UnidadMedida?.Trim(),
                    "KG",
                    StringComparison.OrdinalIgnoreCase) &&
                x.BultosRecibidos > 0)
            .OrderBy(x => x.NumeroEntrega)
            .ThenBy(x => x.Id)
            .ToList();

        if (!todosLosDetalles.Any())
            throw new InvalidOperationException(
                "Esta recepción no tiene bultos de materiales en KG para generar etiquetas.");

        var document = Document.Create(document =>
        {
            foreach (var detalle in todosLosDetalles)
            {
                int bultosActuales = (int)detalle.BultosRecibidos;

                if (bultosActuales <= 0)
                    continue;

                int ordenCompraDetalleId = detalle.OrdenCompraDetalleId;

                // Acumular bultos de entregas anteriores del mismo detalle.
                int bultosAnteriores = todosLosDetalles
                    .Where(x =>
                        x.OrdenCompraDetalleId == ordenCompraDetalleId &&
                        (
                            x.NumeroEntrega < detalle.NumeroEntrega ||
                            (x.NumeroEntrega == detalle.NumeroEntrega &&
                             x.Id < detalle.Id)
                        ))
                    .Sum(x => (int)x.BultosRecibidos);

                int totalBultos = (int)detalle.OrdenCompraDetalle!.Bultos;

                string numeroOrden = recepcion.OrdenCompra.Numero;

                string ultimosTresOrden = numeroOrden.Length >= 3
                    ? numeroOrden[^3..]
                    : numeroOrden.PadLeft(3, '0');

                string dia = recepcion.OrdenCompra.FechaOrden.ToString("dd");
                string año = recepcion.OrdenCompra.FechaOrden.ToString("yy");

                string lote = detalle.LoteProveedor?.Trim() ?? "";

                string ultimoNumeroLote = !string.IsNullOrWhiteSpace(lote)
                    ? lote.Split('-').Last().Trim()
                    : "";

                string codigoFormateado =
                    $"{ultimosTresOrden} · {dia} · {año} · {ultimoNumeroLote}";

                for (int i = 1; i <= bultosActuales; i++)
                {
                    int numeroBulto = bultosAnteriores + i;

                    document.Page(page =>
                    {
                        page.Size(100, 50, Unit.Millimetre);
                        page.Margin(2, Unit.Millimetre);

                        page.Content().Element(container =>
                        {
                            EtiquetaComponent.Dibujar(
                                container,
                                recepcion,
                                detalle,
                                numeroBulto,
                                totalBultos,
                                codigoFormateado);
                        });
                    });
                }
            }
        });

        return document.GeneratePdf();
    }


}