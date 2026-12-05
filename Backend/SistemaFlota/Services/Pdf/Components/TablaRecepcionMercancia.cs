
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using SistemaFlota.Models.Costos.RecepcionMercancias;
using SistemaFlota.Services.Pdf.Styles;

namespace SistemaFlota.Services.Pdf.Components;

public static class TablaRecepcionMercancia
{
    public static void Dibujar(
        IContainer container,
        IEnumerable<RecepcionMercanciaDetalle> detalles)
    {
        var items = detalles.ToList();

        container.Column(col =>
        {
            col.Item()
                .PaddingBottom(8)
                .Text("MATERIALES RECIBIDOS")
                .Style(PdfStyles.Subtitulo);

            col.Item()
                .Border(1)
                .BorderColor(PdfColors.GrisClaro)
                .CornerRadius(6)
                .Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(3);    // Material
                        columns.RelativeColumn(1.5f); // Color
                        columns.ConstantColumn(42);   // Unidad
                        columns.ConstantColumn(58);   // Cantidad
                        columns.ConstantColumn(48);   // Bultos
                        columns.RelativeColumn(2);    // Lote proveedor
                        columns.RelativeColumn(1.5f); // Estado
                        columns.RelativeColumn(2.5f); // Observaciones
                    });

                    table.Header(header =>
                    {
                        header.Cell().Element(HeaderCell)
                            .Text("Material").Style(PdfStyles.HeaderTabla);

                        header.Cell().Element(HeaderCell)
                            .Text("Color").Style(PdfStyles.HeaderTabla);

                        header.Cell().Element(HeaderCell)
                            .AlignCenter()
                            .Text("Unidad").Style(PdfStyles.HeaderTabla);

                        header.Cell().Element(HeaderCell)
                            .AlignCenter()
                            .Text("Cantidad").Style(PdfStyles.HeaderTabla);

                        header.Cell().Element(HeaderCell)
                            .AlignCenter()
                            .Text("Bultos").Style(PdfStyles.HeaderTabla);

                        header.Cell().Element(HeaderCell)
                            .AlignCenter()
                            .Text("Lote proveedor").Style(PdfStyles.HeaderTabla);

                        header.Cell().Element(HeaderCell)
                            .AlignCenter()
                            .Text("Estado").Style(PdfStyles.HeaderTabla);

                        header.Cell().Element(HeaderCell)
                            .Text("Observaciones").Style(PdfStyles.HeaderTabla);
                    });

                    foreach (var item in items)
                    {
                        string unidad = string.Equals(
                            item.OrdenCompraDetalle?.UnidadMedida?.Trim(),
                            "UND",
                            StringComparison.OrdinalIgnoreCase)
                            ? "UND"
                            : "KG";

                        string cantidad = unidad == "UND"
                            ? item.UnidadesRecibidas.ToString("N0")
                            : item.CantidadRecibida.ToString("N2");

                        string bultos = unidad == "UND"
                            ? "-"
                            : item.BultosRecibidos.ToString("N0");

                        table.Cell().Element(BodyCell)
                            .Text(item.OrdenCompraDetalle?.Material?.NombreMaterial ?? "-")
                            .Style(PdfStyles.CeldaTabla);

                        table.Cell().Element(BodyCell)
                            .Text(item.OrdenCompraDetalle?.Color ?? "-")
                            .Style(PdfStyles.CeldaTabla);

                        table.Cell().Element(BodyCell)
                            .AlignCenter()
                            .Text(unidad)
                            .Style(PdfStyles.CeldaTabla);

                        table.Cell().Element(BodyCell)
                            .AlignRight()
                            .Text(cantidad)
                            .Style(PdfStyles.CeldaTabla);

                        table.Cell().Element(BodyCell)
                            .AlignRight()
                            .Text(bultos)
                            .Style(PdfStyles.CeldaTabla);

                        table.Cell().Element(BodyCell)
                            .Text(item.LoteProveedor ?? "-")
                            .Style(PdfStyles.CeldaTabla);

                        table.Cell().Element(BodyCell)
                            .AlignCenter()
                            .Text(item.EstadoMaterial ?? "-")
                            .Style(PdfStyles.CeldaTabla);

                        table.Cell().Element(BodyCell)
                            .Text(string.IsNullOrWhiteSpace(item.Observaciones)
                                ? "-"
                                : item.Observaciones)
                            .Style(PdfStyles.CeldaTabla);
                    }
                });
        });
    }

    private static IContainer HeaderCell(IContainer container)
    {
        return container
            .Background(PdfColors.AzulOscuro)
            .BorderBottom(1)
            .BorderColor(PdfColors.GrisClaro)
            .PaddingVertical(7)
            .PaddingHorizontal(3)
            .AlignCenter()
            .AlignMiddle();
    }

    private static IContainer BodyCell(IContainer container)
    {
        return container
            .BorderBottom(1)
            .BorderColor(PdfColors.GrisClaro)
            .PaddingVertical(5)
            .PaddingHorizontal(4);
    }
}
