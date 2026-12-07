
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SistemaFlota.DTOs.Produccion.ControlRetal.MovimientoRetal;
using SistemaFlota.Services.Pdf.Components;
using SistemaFlota.Services.Pdf.Styles;

namespace SistemaFlota.Services.Produccion.ControlRetal.MovimentoRetal.MovimientosRetalPdf
{
    public class MovimientoRetalPdfService : IMovimientoRetalPdfService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public MovimientoRetalPdfService(
            AppDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<byte[]> GenerarPdfAsync(
            ConsultarMovimientosRetalDto filtros)
        {
            var movimientos = await ObtenerMovimientos(filtros);

            var empresa = await _context.ConfiguracionEmpresa
                .FirstOrDefaultAsync();

            if (empresa == null)
                throw new Exception(
                    "No existe la configuración de la empresa.");

            var pdf = Document.Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(20);
                    page.DefaultTextStyle(x => x.FontSize(8));

                    ConstruirDocumento(
                        page,
                        movimientos,
                        empresa,
                        filtros);
                });
            });

            return pdf.GeneratePdf();
        }

        // CONSULTAR MOVIMIENTOS CON FILTROS

        private async Task<List<Models.Produccion.ControlRetal.MovimientoRetal>>
            ObtenerMovimientos(ConsultarMovimientosRetalDto filtros)
        {
            var query = _context.MovimientosRetal
                .AsNoTracking()
                .AsQueryable();

            if (filtros.NumeroOrden.HasValue)
            {
                query = query.Where(x =>
                    x.NumeroOrden == filtros.NumeroOrden.Value);
            }

            if (!string.IsNullOrWhiteSpace(filtros.Proceso))
            {
                var proceso = filtros.Proceso.Trim();

                query = query.Where(x =>
                    x.Proceso == proceso);
            }

            if (!string.IsNullOrWhiteSpace(filtros.Referencia))
            {
                var referencia = filtros.Referencia.Trim();

                query = query.Where(x =>
                    x.Referencia.Contains(referencia));
            }

            if (!string.IsNullOrWhiteSpace(filtros.NombreOperario))
            {
                var operario = filtros.NombreOperario.Trim();

                query = query.Where(x =>
                    x.NombreOperario.Contains(operario));
            }

            if (!string.IsNullOrWhiteSpace(filtros.Turno))
            {
                var turno = filtros.Turno.Trim();

                query = query.Where(x =>
                    x.Turno == turno);
            }

            if (!string.IsNullOrWhiteSpace(filtros.UsuarioRegistro))
            {
                var usuario = filtros.UsuarioRegistro.Trim();

                query = query.Where(x =>
                    x.UsuarioRegistro != null &&
                    x.UsuarioRegistro.Contains(usuario));
            }

            if (filtros.FechaInicio.HasValue)
            {
                var fechaInicio = filtros.FechaInicio.Value.Date;

                query = query.Where(x =>
                    x.FechaRegistro >= fechaInicio);
            }

            if (filtros.FechaFin.HasValue)
            {
                var fechaFin = filtros.FechaFin.Value.Date.AddDays(1);

                query = query.Where(x =>
                    x.FechaRegistro < fechaFin);
            }

            return await query
                .OrderByDescending(x => x.FechaRegistro)
                .ThenByDescending(x => x.Id)
                .ToListAsync();
        }

        // RUTAS DE IMÁGENES

        private string ObtenerMarcaAgua()
        {
            return Path.Combine(
                _environment.ContentRootPath,
                "wwwroot",
                "config",
                "iguana3.png");
        }

        private string ObtenerLogo(string? logo)
        {
            return Path.Combine(
                _environment.ContentRootPath,
                "wwwroot",
                "config",
                "logo.png");
        }

        // CONSTRUIR DOCUMENTO

        private void ConstruirDocumento(
            PageDescriptor page,
            List<Models.Produccion.ControlRetal.MovimientoRetal> movimientos,
            ConfiguracionEmpresa empresa,
            ConsultarMovimientosRetalDto filtros)
        {
            decimal totalKg = movimientos.Sum(x => x.CantidadKg);

            // MARCA DE AGUA
            page.Background()
                .Element(container =>
                    MarcaAgua.Dibujar(
                        container,
                        ObtenerMarcaAgua()));

            // CONTENIDO DEL DOCUMENTO
            page.Content()
                .Column(col =>
                {
                    // ENCABEZADO CORPORATIVO
                    // SOLO SE MUESTRA UNA VEZ, EN LA PRIMERA PÁGINA

                    col.Item()
                        .Element(container =>
                        {
                            HeaderEmpresa.Dibujar(
                                container,
                                ObtenerLogo(empresa.Logo),
                                empresa,
                                "REPORTE DE MOVIMIENTOS DE RETAL",
                                "F-GC-027 V2",
                                "CONTROL DE PRODUCCIÓN",
                                $"TOTAL: {movimientos.Count}");
                        });

                    // CONTENIDO DEL REPORTE
                    col.Item()
                        .PaddingTop(15)
                        .Column(contenido =>
                        {
                            // FILTROS APLICADOS

                            contenido.Item()
                                .Column(info =>
                                {
                                    // TÍTULO
                                    info.Item()
                                        .PaddingBottom(8)
                                        .Row(row =>
                                        {
                                            row.ConstantItem(5)
                                                .Height(20)
                                                .Background(PdfColors.VerdePrincipal);

                                            row.ConstantItem(10);

                                            row.RelativeItem()
                                                .AlignMiddle()
                                                .Text("FILTROS APLICADOS")
                                                .FontSize(13)
                                                .Bold()
                                                .FontColor(PdfColors.AzulOscuro);

                                            row.AutoItem()
                                                .Background(PdfColors.VerdePrincipal)
                                                .CornerRadius(12)
                                                .PaddingHorizontal(12)
                                                .PaddingVertical(5)
                                                .Text($"{movimientos.Count} REGISTROS")
                                                .FontSize(9)
                                                .Bold()
                                                .FontColor(Colors.White);
                                        });

                                    info.Item()
                                        .LineHorizontal(1)
                                        .LineColor(PdfColors.VerdePrincipal);

                                    // PRIMERA FILA
                                    info.Item()
                                        .PaddingVertical(10)
                                        .Row(row =>
                                        {
                                            // FECHA GENERACIÓN
                                            row.RelativeItem()
                                                .Column(c =>
                                                {
                                                    c.Item()
                                                        .Text("FECHA DE GENERACIÓN")
                                                        .FontSize(7)
                                                        .Bold()
                                                        .FontColor(Colors.Grey.Darken1);

                                                    c.Item()
                                                        .Text(DateTime.Now.ToString("dd/MM/yyyy HH:mm"))
                                                        .FontSize(9)
                                                        .Bold()
                                                        .FontColor(PdfColors.AzulOscuro);
                                                });

                                            // FECHA INICIAL
                                            row.RelativeItem()
                                                .Column(c =>
                                                {
                                                    c.Item()
                                                        .Text("FECHA INICIAL")
                                                        .FontSize(7)
                                                        .Bold()
                                                        .FontColor(Colors.Grey.Darken1);

                                                    c.Item()
                                                        .Text(filtros.FechaInicio?.ToString("dd/MM/yyyy") ?? "Todas")
                                                        .FontSize(9)
                                                        .Bold()
                                                        .FontColor(PdfColors.AzulOscuro);
                                                });

                                            // FECHA FINAL
                                            row.RelativeItem()
                                                .Column(c =>
                                                {
                                                    c.Item()
                                                        .Text("FECHA FINAL")
                                                        .FontSize(7)
                                                        .Bold()
                                                        .FontColor(Colors.Grey.Darken1);

                                                    c.Item()
                                                        .Text(filtros.FechaFin?.ToString("dd/MM/yyyy") ?? "Todas")
                                                        .FontSize(9)
                                                        .Bold()
                                                        .FontColor(PdfColors.AzulOscuro);
                                                });

                                            // PROCESO
                                            row.RelativeItem()
                                                .Column(c =>
                                                {
                                                    c.Item()
                                                        .Text("PROCESO")
                                                        .FontSize(7)
                                                        .Bold()
                                                        .FontColor(Colors.Grey.Darken1);

                                                    c.Item()
                                                        .Text(
                                                            string.IsNullOrWhiteSpace(filtros.Proceso)
                                                                ? "Todos"
                                                                : filtros.Proceso)
                                                        .FontSize(9)
                                                        .Bold()
                                                        .FontColor(PdfColors.AzulOscuro);
                                                });
                                        });

                                    info.Item()
                                        .LineHorizontal(0.6f)
                                        .LineColor(Colors.Grey.Lighten2);

                                    // SEGUNDA FILA
                                    info.Item()
                                        .PaddingVertical(10)
                                        .Row(row =>
                                        {
                                            // ORDEN
                                            row.RelativeItem()
                                                .Column(c =>
                                                {
                                                    c.Item()
                                                        .Text("NÚMERO DE ORDEN")
                                                        .FontSize(7)
                                                        .Bold()
                                                        .FontColor(Colors.Grey.Darken1);

                                                    c.Item()
                                                        .Text(filtros.NumeroOrden?.ToString() ?? "Todas")
                                                        .FontSize(9)
                                                        .Bold()
                                                        .FontColor(PdfColors.AzulOscuro);
                                                });

                                            // TURNO
                                            row.RelativeItem()
                                                .Column(c =>
                                                {
                                                    c.Item()
                                                        .Text("TURNO")
                                                        .FontSize(7)
                                                        .Bold()
                                                        .FontColor(Colors.Grey.Darken1);

                                                    c.Item()
                                                        .Text(
                                                            string.IsNullOrWhiteSpace(filtros.Turno)
                                                                ? "Todos"
                                                                : filtros.Turno)
                                                        .FontSize(9)
                                                        .Bold()
                                                        .FontColor(PdfColors.AzulOscuro);
                                                });

                                            // REFERENCIA
                                            row.RelativeItem()
                                                .Column(c =>
                                                {
                                                    c.Item()
                                                        .Text("REFERENCIA")
                                                        .FontSize(7)
                                                        .Bold()
                                                        .FontColor(Colors.Grey.Darken1);

                                                    c.Item()
                                                        .Text(
                                                            string.IsNullOrWhiteSpace(filtros.Referencia)
                                                                ? "Todas"
                                                                : filtros.Referencia)
                                                        .FontSize(9)
                                                        .Bold()
                                                        .FontColor(PdfColors.AzulOscuro);
                                                });

                                            // OPERARIO
                                            row.RelativeItem()
                                                .Column(c =>
                                                {
                                                    c.Item()
                                                        .Text("OPERARIO")
                                                        .FontSize(7)
                                                        .Bold()
                                                        .FontColor(Colors.Grey.Darken1);

                                                    c.Item()
                                                        .Text(
                                                            string.IsNullOrWhiteSpace(filtros.NombreOperario)
                                                                ? "Todos"
                                                                : filtros.NombreOperario)
                                                        .FontSize(9)
                                                        .Bold()
                                                        .FontColor(PdfColors.AzulOscuro);
                                                });
                                        });
                                });

                            // TABLA DE MOVIMIENTOS

                            contenido.Item()
                                .PaddingTop(12)
                                .Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.ConstantColumn(38);
                                        columns.RelativeColumn(1.2f);
                                        columns.RelativeColumn(2.2f);
                                        columns.RelativeColumn(1.1f);
                                        columns.RelativeColumn(1.1f);
                                        columns.RelativeColumn(0.9f);
                                        columns.RelativeColumn(1.1f);
                                        columns.ConstantColumn(48);
                                        columns.RelativeColumn(1.5f);
                                        columns.ConstantColumn(40);
                                        columns.RelativeColumn(1.3f);
                                    });

                                    // ENCABEZADOS
                                    string[] encabezados =
                                    {
                                        "OP",
                                        "PROCESO",
                                        "REFERENCIA",
                                        "TIPO",
                                        "ORIGEN",
                                        "DENSIDAD",
                                        "COLOR",
                                        "KG",
                                        "OPERARIO",
                                        "TURNO",
                                        "FECHA"
                                    };

                                    foreach (var encabezado in encabezados)
                                    {
                                        table.Cell()
                                            .Element(EstiloEncabezado)
                                            .Text(encabezado)
                                            .FontColor(Colors.White)
                                            .FontSize(7)
                                            .Bold();
                                    }

                                    // REGISTROS
                                    for (int i = 0; i < movimientos.Count; i++)
                                    {
                                        var movimiento = movimientos[i];

                                        table.Cell()
                                            .Element(c => EstiloCelda(c, i))
                                            .Text(movimiento.NumeroOrden.ToString());

                                        table.Cell()
                                            .Element(c => EstiloCelda(c, i))
                                            .Text(movimiento.Proceso ?? "-");

                                        table.Cell()
                                            .Element(c => EstiloCelda(c, i))
                                            .Text(movimiento.Referencia ?? "-");

                                        table.Cell()
                                            .Element(c => EstiloCelda(c, i))
                                            .Text(movimiento.Tipo ?? "-");

                                        table.Cell()
                                            .Element(c => EstiloCelda(c, i))
                                            .Text(movimiento.Origen ?? "-");

                                        table.Cell()
                                            .Element(c => EstiloCelda(c, i))
                                            .Text(movimiento.Densidad ?? "-");

                                        table.Cell()
                                            .Element(c => EstiloCelda(c, i))
                                            .Text(movimiento.ColorNombre ?? "-");

                                        table.Cell()
                                            .Element(c => EstiloCelda(c, i))
                                            .AlignRight()
                                            .Text($"{movimiento.CantidadKg:N2}");

                                        table.Cell()
                                            .Element(c => EstiloCelda(c, i))
                                            .Text(movimiento.NombreOperario ?? "-");

                                        table.Cell()
                                            .Element(c => EstiloCelda(c, i))
                                            .AlignCenter()
                                            .Text(movimiento.Turno ?? "-");

                                        table.Cell()
                                            .Element(c => EstiloCelda(c, i))
                                            .Text(movimiento.FechaRegistro.ToString("dd/MM/yy HH:mm"));
                                    }

                                    // SIN RESULTADOS
                                    if (movimientos.Count == 0)
                                    {
                                        table.Cell()
                                            .ColumnSpan(11)
                                            .Padding(15)
                                            .AlignCenter()
                                            .Text("No hay movimientos de retal para los filtros seleccionados.")
                                            .FontSize(9)
                                            .FontColor(Colors.Grey.Darken1);
                                    }
                                });

                            // RESUMEN DE TOTALES

                            contenido.Item()
                                .PaddingTop(18)
                                .AlignRight()
                                .Row(row =>
                                {
                                    // TOTAL REGISTROS
                                    row.ConstantItem(230)
                                        .Border(1)
                                        .BorderColor(Colors.Grey.Lighten2)
                                        .CornerRadius(8)
                                        .Padding(10)
                                        .Row(card =>
                                        {
                                            card.ConstantItem(42)
                                                .Height(42)
                                                .Background(PdfColors.AzulOscuro)
                                                .CornerRadius(21)
                                                .AlignCenter()
                                                .AlignMiddle()
                                                .Text("REG")
                                                .FontSize(9)
                                                .Bold()
                                                .FontColor(Colors.White);

                                            card.ConstantItem(10);

                                            card.RelativeItem()
                                                .AlignMiddle()
                                                .Column(c =>
                                                {
                                                    c.Item()
                                                        .Text("TOTAL DE REGISTROS")
                                                        .FontSize(9)
                                                        .Bold()
                                                        .FontColor(PdfColors.AzulOscuro);

                                                    c.Item()
                                                        .AlignCenter()
                                                        .Text(movimientos.Count.ToString())
                                                        .FontSize(20)
                                                        .Bold()
                                                        .FontColor(PdfColors.AzulOscuro);
                                                });
                                        });

                                    row.ConstantItem(12);

                                    // TOTAL KG
                                    row.ConstantItem(230)
                                        .Border(1)
                                        .BorderColor(PdfColors.VerdePrincipal)
                                        .CornerRadius(8)
                                        .Padding(10)
                                        .Row(card =>
                                        {
                                            card.ConstantItem(42)
                                                .Height(42)
                                                .Background(PdfColors.VerdePrincipal)
                                                .CornerRadius(21)
                                                .AlignCenter()
                                                .AlignMiddle()
                                                .Text("KG")
                                                .FontSize(11)
                                                .Bold()
                                                .FontColor(Colors.White);

                                            card.ConstantItem(10);

                                            card.RelativeItem()
                                                .AlignMiddle()
                                                .Column(c =>
                                                {
                                                    c.Item()
                                                        .Text("TOTAL KILOGRAMOS")
                                                        .FontSize(9)
                                                        .Bold()
                                                        .FontColor(Colors.Green.Darken3);

                                                    c.Item()
                                                        .AlignCenter()
                                                        .Text($"{totalKg:N2} kg")
                                                        .FontSize(19)
                                                        .Bold()
                                                        .FontColor(Colors.Green.Darken2);
                                                });
                                        });
                                });
                        });
                });

            page.Footer()
                .Element(container =>
                    FooterEmpresa.Dibujar(
                        container,
                        "Layas Software - Reporte de Movimientos de Retal"));
        }

        // ESTILO ENCABEZADO TABLA

        private IContainer EstiloEncabezado(IContainer container)
        {
            return container
                .Background(PdfColors.AzulOscuro)
                .Border(0.5f)
                .BorderColor(Colors.White)
                .PaddingVertical(8)
                .PaddingHorizontal(4)
                .AlignCenter()
                .AlignMiddle();
        }

        // ESTILO FILAS ALTERNADAS

        private IContainer EstiloCelda(
            IContainer container,
            int indice)
        {
            return container
                .Background(
                    indice % 2 == 0
                        ? Colors.White
                        : Colors.Grey.Lighten4)
                .BorderBottom(0.5f)
                .BorderColor(Colors.Grey.Lighten2)
                .PaddingVertical(6)
                .PaddingHorizontal(4)
                .AlignMiddle();
        }
    }
}
