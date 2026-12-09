
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using SistemaFlota.DTOs.InventarioBodega.DashboardBodega;

namespace SistemaFlota.Services.InventarioBodega.DashboardBodega.MovimientoInventarioExcel
{
    public class MovimientosInventarioExcelService
        : IMovimientosInventarioExcelService
    {
        private readonly AppDbContext _context;

        public MovimientosInventarioExcelService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<byte[]> ExportarExcelAsync(
            MovimientoInventarioFiltroDto filtros)
        {
            // CONSULTA BASE
            var query = _context.MovimientosInventarioBodega
                .AsNoTracking()
                .AsQueryable();

            // FILTROS
            if (filtros.FechaInicio.HasValue)
            {
                var fechaInicio = filtros.FechaInicio.Value
                    .Date.ToUniversalTime();

                query = query.Where(m =>
                    m.Fecha >= fechaInicio);
            }

            if (filtros.FechaFin.HasValue)
            {
                var fechaFin = filtros.FechaFin.Value
                    .Date.AddDays(1)
                    .ToUniversalTime();

                query = query.Where(m =>
                    m.Fecha < fechaFin);
            }

            if (!string.IsNullOrWhiteSpace(filtros.Referencia))
            {
                var referencia = filtros.Referencia.Trim();

                query = query.Where(m =>
                    m.Referencia.Contains(referencia));
            }

            if (!string.IsNullOrWhiteSpace(filtros.Tipo))
            {
                var tipo = filtros.Tipo.Trim();

                query = query.Where(m =>
                    m.Tipo.Contains(tipo));
            }

            if (!string.IsNullOrWhiteSpace(filtros.Usuario))
            {
                var usuario = filtros.Usuario.Trim();

                query = query.Where(m =>
                    m.Usuario != null &&
                    m.Usuario.Contains(usuario));
            }

            if (!string.IsNullOrWhiteSpace(filtros.Cliente))
            {
                var cliente = filtros.Cliente.Trim();

                query = query.Where(m =>
                    m.Cliente != null &&
                    m.Cliente.Nombre.Contains(cliente));
            }

            if (!string.IsNullOrWhiteSpace(filtros.ReferenciaImpresa))
            {
                var referenciaImpresa =
                    filtros.ReferenciaImpresa.Trim();

                query = query.Where(m =>
                    m.InventarioBodega != null &&
                    m.InventarioBodega.ReferenciaImpresa != null &&
                    m.InventarioBodega.ReferenciaImpresa
                        .Contains(referenciaImpresa));
            }

            // OBTENER TODOS LOS REGISTROS FILTRADOS
            // SIN PAGINACIÓN
            var movimientos = await query
                .OrderByDescending(m => m.Fecha)
                .ThenByDescending(m => m.Id)
                .Select(m => new
                {
                    m.Fecha,
                    m.Referencia,
                    m.ReferenciaPeso,
                    m.Tipo,
                    m.Peso,
                    m.Usuario,

                    Cliente = m.Cliente != null
                        ? m.Cliente.Nombre
                        : null,

                    ReferenciaImpresa =
                        m.InventarioBodega != null
                            ? m.InventarioBodega.ReferenciaImpresa
                            : null,

                    m.Observacion
                })
                .ToListAsync();

            // GENERAR LIBRO EXCEL
            using var workbook = new XLWorkbook();

            var ws = workbook.Worksheets.Add("Movimientos");

            const int columnas = 9;
            const int filaEncabezado = 7;

            // INFORMACIÓN DEL REPORTE
            ws.Range("A1:I1").Merge();
            ws.Cell("A1").Value = "REPORTE DE MOVIMIENTOS DE INVENTARIO";

            ws.Range("A2:I2").Merge();
            ws.Cell("A2").Value =
                $"Fecha de generación: {DateTime.Now:dd/MM/yyyy HH:mm}";

            ws.Range("A3:I3").Merge();
            ws.Cell("A3").Value =
                $"Fecha inicial: {filtros.FechaInicio?.ToString("dd/MM/yyyy") ?? "Todas"}";

            ws.Range("A4:I4").Merge();
            ws.Cell("A4").Value =
                $"Fecha final: {filtros.FechaFin?.ToString("dd/MM/yyyy") ?? "Todas"}";

            ws.Range("A5:I5").Merge();
            ws.Cell("A5").Value =
                $"Tipo: {filtros.Tipo ?? "Todos"} | " +
                $"Referencia: {filtros.Referencia ?? "Todas"} | " +
                $"Usuario: {filtros.Usuario ?? "Todos"} | " +
                $"Cliente: {filtros.Cliente ?? "Todos"}";

            // ESTILO DEL TÍTULO
            var titulo = ws.Range("A1:I1");

            titulo.Style.Font.Bold = true;
            titulo.Style.Font.FontSize = 18;
            titulo.Style.Font.FontColor = XLColor.White;
            titulo.Style.Fill.BackgroundColor =
                XLColor.FromHtml("#17365D");

            titulo.Style.Alignment.Horizontal =
                XLAlignmentHorizontalValues.Center;

            titulo.Style.Alignment.Vertical =
                XLAlignmentVerticalValues.Center;

            ws.Row(1).Height = 32;

            // ENCABEZADOS
            var encabezados = new[]
            {
                "Fecha",
                "Referencia",
                "Referencia peso",
                "Tipo de movimiento",
                "Peso (kg)",
                "Usuario",
                "Cliente",
                "Referencia impresa",
                "Observación"
            };

            for (int i = 0; i < encabezados.Length; i++)
            {
                ws.Cell(filaEncabezado, i + 1).Value =
                    encabezados[i];
            }

            var rangoEncabezado = ws.Range(
                filaEncabezado, 1,
                filaEncabezado, columnas);

            rangoEncabezado.Style.Font.Bold = true;
            rangoEncabezado.Style.Font.FontColor = XLColor.White;
            rangoEncabezado.Style.Fill.BackgroundColor =
                XLColor.FromHtml("#1F4E78");

            rangoEncabezado.Style.Alignment.Horizontal =
                XLAlignmentHorizontalValues.Center;

            rangoEncabezado.Style.Alignment.Vertical =
                XLAlignmentVerticalValues.Center;

            rangoEncabezado.Style.Alignment.WrapText = true;

            ws.Row(filaEncabezado).Height = 28;

            // CARGAR INFORMACIÓN
            int fila = filaEncabezado + 1;
            decimal totalPeso = 0;

            foreach (var movimiento in movimientos)
            {
                ws.Cell(fila, 1).Value = movimiento.Fecha;
                ws.Cell(fila, 1).Style.DateFormat.Format =
                    "dd/MM/yyyy HH:mm";

                ws.Cell(fila, 2).Value = movimiento.Referencia;
                ws.Cell(fila, 3).Value = movimiento.ReferenciaPeso;
                ws.Cell(fila, 4).Value = ObtenerNombreTipo(movimiento.Tipo);
                ws.Cell(fila, 5).Value = movimiento.Peso;
                ws.Cell(fila, 6).Value = movimiento.Usuario;
                ws.Cell(fila, 7).Value = movimiento.Cliente ?? "";
                ws.Cell(fila, 8).Value = movimiento.ReferenciaImpresa ?? "";
                ws.Cell(fila, 9).Value = movimiento.Observacion ?? "";

                totalPeso += movimiento.Peso;

                fila++;
            }

            // FORMATO NUMÉRICO
            ws.Column(5).Style.NumberFormat.Format = "#,##0.00";

            // TOTAL GENERAL
            int filaTotal = fila + 1;

            ws.Cell(filaTotal, 4).Value = "TOTAL PESO:";
            ws.Cell(filaTotal, 5).Value = totalPeso;

            var total = ws.Range(
                filaTotal, 4,
                filaTotal, 5);

            total.Style.Font.Bold = true;
            total.Style.Fill.BackgroundColor =
                XLColor.FromHtml("#D9EAD3");

            ws.Cell(filaTotal, 5).Style.NumberFormat.Format =
                "#,##0.00";

            // ANCHOS DE COLUMNAS
            ws.Column(1).Width = 20;
            ws.Column(2).Width = 25;
            ws.Column(3).Width = 25;
            ws.Column(4).Width = 23;
            ws.Column(5).Width = 16;
            ws.Column(6).Width = 22;
            ws.Column(7).Width = 28;
            ws.Column(8).Width = 28;
            ws.Column(9).Width = 45;

            // PRESENTACIÓN
            ws.Columns(1, columnas).Style.Alignment.Vertical =
                XLAlignmentVerticalValues.Center;

            ws.Column(9).Style.Alignment.WrapText = true;

            ws.SheetView.FreezeRows(filaEncabezado);

            ws.Range(
                filaEncabezado, 1,
                Math.Max(filaTotal, filaEncabezado), columnas
            ).SetAutoFilter();

            // EXPORTAR A MEMORIA
            using var stream = new MemoryStream();

            workbook.SaveAs(stream);

            return stream.ToArray();
        }

        private static string ObtenerNombreTipo(string? tipo)
        {
            return tipo?.ToLowerInvariant() switch
            {
                "inicial" => "Inventario inicial",
                "entrada" => "Entrada",
                "salida" => "Salida",
                "devolucion" => "Devolución",
                "eliminado" => "Eliminado",
                "ajuste" => "Ajuste",
                _ => tipo ?? "Sin tipo"
            };
        }
    }
}
