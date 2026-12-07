using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SistemaFlota.DTOs.Produccion.ControlRetal.InventarioRetal;
using InventarioRetalModelo =
    SistemaFlota.Models.Produccion.ControlRetal.InventariosRetal.InventarioRetal;
using SistemaFlota.Services.Pdf.Components;
using SistemaFlota.Services.Pdf.Styles;

namespace SistemaFlota.Services.Produccion.ControlRetal.InventarioRetal.InventarioRetalPdf
{
    public class InventarioRetalPdfService : IInventarioRetalPdfService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public InventarioRetalPdfService(
            AppDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GENERAR PDF DE INVENTARIO DE RETAL
        public async Task<byte[]> GenerarPdfAsync(
            ConsultarInventarioRetalDto filtros)
        {
            var inventario = await ObtenerInventario(filtros);

            var empresa = await _context.ConfiguracionEmpresa
                .AsNoTracking()
                .FirstOrDefaultAsync();

            var logo = ObtenerLogo();
            var marcaAgua = ObtenerMarcaAgua();

            var documento = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(25);
                    page.DefaultTextStyle(x => x.FontSize(8));

                    // MARCA DE AGUA
                    page.Background()
                        .Element(container =>
                            MarcaAgua.Dibujar(container, marcaAgua));

                    // CONTENIDO
                    page.Content().Column(col =>
                    {
                        // ENCABEZADO CORPORATIVO
                        col.Item().Element(container =>
                            HeaderEmpresa.Dibujar(
                                container,
                                logo,
                                empresa!,
                                "REPORTE DE INVENTARIO DE RETAL",
                                "F-GC-028 V1",
                                "CONTROL DE PRODUCCIÓN",
                                $"TOTAL: {inventario.Count}"
                            ));

                        col.Item().PaddingTop(15).Column(contenido =>
                        {
                            // FILTROS
                            DibujarFiltros(contenido, filtros);

                            // TABLA
                            contenido.Item()
                                .PaddingTop(12)
                                .Element(container =>
                                    DibujarTabla(container, inventario));

                            // RESUMEN
                            contenido.Item()
                                .PaddingTop(15)
                                .Element(container =>
                                    DibujarResumen(container, inventario));
                        });
                    });

                    // PIE DE PÁGINA
                    page.Footer()
                        .Element(container =>
                            FooterEmpresa.Dibujar(
                                container,
                                "Layas Software - Inventario de Retal"));
                });
            });

            return documento.GeneratePdf();
        }

        // CONSULTAR TODOS LOS REGISTROS FILTRADOS
        // CONSULTAR INVENTARIO
        private async Task<List<InventarioRetalModelo>> ObtenerInventario(
            ConsultarInventarioRetalDto filtros)
        {
            var query = _context.InventariosRetal.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(filtros.Material))
            {
                var material = filtros.Material.Trim();

                query = query.Where(x =>
                    x.Material.Contains(material));
            }

            if (!string.IsNullOrWhiteSpace(filtros.Densidad))
            {
                var densidad = filtros.Densidad.Trim();

                query = query.Where(x =>
                    x.Densidad.Contains(densidad));
            }

            if (!string.IsNullOrWhiteSpace(filtros.Color))
            {
                var color = filtros.Color.Trim();

                query = query.Where(x =>
                    x.Color.Contains(color));
            }

            if (!string.IsNullOrWhiteSpace(filtros.Estado))
            {
                var estado = filtros.Estado.Trim();

                query = query.Where(x =>
                    x.Estado == estado);
            }

            return await query
                .OrderBy(x => x.Material)
                .ThenBy(x => x.Densidad)
                .ThenBy(x => x.Color)
                .ToListAsync();
        }

        // FILTROS APLICADOS
        private void DibujarFiltros(
            ColumnDescriptor col,
            ConsultarInventarioRetalDto filtros)
        {
            col.Item().Text("FILTROS APLICADOS")
                .Bold()
                .FontSize(9)
                .FontColor(Color.FromHex(PdfColors.VerdeOscuro));

            col.Item().PaddingTop(5).Border(0.5f)
                .BorderColor(Color.FromHex(PdfColors.GrisClaro))
                .Padding(8)
                .Column(f =>
                {
                    f.Item().Row(row =>
                    {
                        AgregarFiltro(row, "Material", filtros.Material);
                        AgregarFiltro(row, "Densidad", filtros.Densidad);
                    });

                    f.Item().PaddingTop(5).Row(row =>
                    {
                        AgregarFiltro(row, "Color", filtros.Color);
                        AgregarFiltro(row, "Estado", filtros.Estado);
                    });
                });
        }

        // AGREGAR FILTRO
        private void AgregarFiltro(
            RowDescriptor row,
            string titulo,
            string? valor)
        {
            row.RelativeItem().Column(col =>
            {
                col.Item().Text(titulo.ToUpper())
                    .Bold()
                    .FontSize(7)
                    .FontColor(Color.FromHex(PdfColors.GrisOscuro));

                col.Item().Text(
                    string.IsNullOrWhiteSpace(valor) ? "Todos" : valor)
                    .FontSize(8);
            });
        }

        // TABLA DE INVENTARIO
        // TABLA
        private void DibujarTabla(
            IContainer container,
            List<InventarioRetalModelo> inventario)
        {
            container.Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(1.5f); // Material
                    columns.RelativeColumn(1);    // Densidad
                    columns.RelativeColumn(1.2f);  // Color
                    columns.RelativeColumn(1.2f);  // Entradas
                    columns.RelativeColumn(1.2f);  // Salidas
                    columns.RelativeColumn(1.2f);  // Stock
                    columns.RelativeColumn(1.1f);  // Estado
                });

                // ENCABEZADOS
                table.Header(header =>
                {
                    string[] titulos =
                    {
                        "MATERIAL",
                        "DENSIDAD",
                        "COLOR",
                        "ENTRADAS\nKG",
                        "SALIDAS\nKG",
                        "STOCK\nKG",
                        "ESTADO"
                    };

                    foreach (var titulo in titulos)
                    {
                        header.Cell()
                            .Element(EstiloEncabezado)
                            .Text(titulo)
                            .FontColor(Colors.White)
                            .Bold()
                            .FontSize(6.5f);
                    }
                });

                // REGISTROS
                if (inventario.Count == 0)
                {
                    table.Cell()
                        .ColumnSpan(7)
                        .Padding(15)
                        .AlignCenter()
                        .Text("No hay registros de inventario para los filtros seleccionados.")
                        .FontColor(Colors.Grey.Darken1);
                }
                else
                {
                    for (int i = 0; i < inventario.Count; i++)
                    {
                        var item = inventario[i];

                        Celda(table, item.Material, i);
                        Celda(table, item.Densidad, i);
                        Celda(table, item.Color, i);
                        Celda(table, item.TotalEntradasKg.ToString("N3"), i);
                        Celda(table, item.TotalSalidasKg.ToString("N3"), i);
                        Celda(table, item.StockActualKg.ToString("N3"), i);
                        Celda(table, item.Estado, i);
                    }
                }
            });
        }

        // CELDA
        private void Celda(
            TableDescriptor table,
            string valor,
            int indice)
        {
            table.Cell()
                .Element(container => EstiloCelda(container, indice))
                .Text(valor)
                .FontSize(6.5f);
        }

        // ESTILO ENCABEZADO
        private IContainer EstiloEncabezado(IContainer container) =>
            container
                .Background(Color.FromHex(PdfColors.VerdeOscuro))
                .Border(0.5f)
                .BorderColor(Colors.White)
                .PaddingVertical(8)
                .PaddingHorizontal(3)
                .AlignCenter()
                .AlignMiddle();

        // ESTILO CELDAS
        private IContainer EstiloCelda(
            IContainer container,
            int indice) =>
            container
                .Background(
                    indice % 2 == 0
                        ? Colors.White
                        : Colors.Grey.Lighten4)
                .BorderBottom(0.5f)
                .BorderColor(Colors.Grey.Lighten2)
                .PaddingVertical(7)
                .PaddingHorizontal(3)
                .AlignMiddle();

        // RESUMEN
        private void DibujarResumen(
            IContainer container,
            List<InventarioRetalModelo> inventario)
        {
            var totalEntradas = inventario.Sum(x => x.TotalEntradasKg);
            var totalSalidas = inventario.Sum(x => x.TotalSalidasKg);
            var stockActual = inventario.Sum(x => x.StockActualKg);

            container
                .Border(0.5f)
                .BorderColor(Color.FromHex(PdfColors.GrisClaro))
                .Padding(10)
                .Column(col =>
                {
                    col.Item().Text("RESUMEN DEL INVENTARIO")
                        .Bold()
                        .FontSize(9)
                        .FontColor(Color.FromHex(PdfColors.VerdeOscuro));

                    col.Item().PaddingTop(8).Row(row =>
                    {
                        ResumenItem(row, "REFERENCIAS", inventario.Count.ToString("N0"));
                        ResumenItem(row, "ENTRADAS KG", totalEntradas.ToString("N3"));
                    });

                    col.Item().PaddingTop(8).Row(row =>
                    {
                        ResumenItem(row, "SALIDAS KG", totalSalidas.ToString("N3"));
                        ResumenItem(row, "STOCK ACTUAL KG", stockActual.ToString("N3"));
                    });
                });
        }

        // TARJETA RESUMEN
        private void ResumenItem(
            RowDescriptor row,
            string titulo,
            string valor)
        {
            row.RelativeItem().Column(col =>
            {
                col.Item().Text(titulo)
                    .FontSize(7)
                    .Bold()
                    .FontColor(Color.FromHex(PdfColors.GrisOscuro));

                col.Item().Text(valor)
                    .FontSize(10)
                    .Bold()
                    .FontColor(Color.FromHex(PdfColors.VerdeOscuro));
            });
        }

        // RUTAS
        private string ObtenerLogo()
        {
            var ruta = Path.Combine(
                _environment.WebRootPath ?? "wwwroot",
                "config",
                "logo.png");

            return File.Exists(ruta) ? ruta : string.Empty;
        }

        private string ObtenerMarcaAgua()
        {
            var ruta = Path.Combine(
                _environment.WebRootPath ?? "wwwroot",
                "config",
                "iguana3.png");

            return File.Exists(ruta) ? ruta : string.Empty;
        }
    }
}
