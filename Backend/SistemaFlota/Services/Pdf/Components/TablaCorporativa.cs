
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using SistemaFlota.Models.Costos.OrdenesCompras;
using SistemaFlota.Services.Pdf.Styles;
using System.Globalization;

namespace SistemaFlota.Services.Pdf.Components;

public static class TablaCorporativa
{
    private static readonly CultureInfo Cultura = new("es-CO");

    public static void Dibujar(
        IContainer container,
        IEnumerable<OrdenCompraDetalle> detalles)
    {
        var lista = detalles.ToList();

        container.Column(col =>
        {
            col.Item()
                .PaddingBottom(8)
                .Text("MATERIALES")
                .Style(PdfStyles.Subtitulo);

            col.Item()
                .Border(1)
                .BorderColor(PdfColors.GrisClaro)
                .CornerRadius(6)
                .Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(3);
                        columns.ConstantColumn(42);
                        columns.ConstantColumn(65);
                        columns.ConstantColumn(55);
                        columns.ConstantColumn(55);
                        columns.ConstantColumn(82);
                        columns.ConstantColumn(88);
                        columns.ConstantColumn(90);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Element(HeaderCell)
                            .Text("Material")
                            .Style(PdfStyles.HeaderTabla);

                        header.Cell().Element(HeaderCell)
                            .AlignCenter()
                            .Text("Unidad")
                            .Style(PdfStyles.HeaderTabla);

                        header.Cell().Element(HeaderCell)
                            .AlignRight()
                            .Text("Cantidad")
                            .Style(PdfStyles.HeaderTabla);

                        header.Cell().Element(HeaderCell)
                            .AlignRight()
                            .Text("KG/Bulto")
                            .Style(PdfStyles.HeaderTabla);

                        header.Cell().Element(HeaderCell)
                            .AlignRight()
                            .Text("Bultos")
                            .Style(PdfStyles.HeaderTabla);

                        header.Cell().Element(HeaderCell)
                            .AlignRight()
                            .Text("Costo Unit.")
                            .Style(PdfStyles.HeaderTabla);

                        header.Cell().Element(HeaderCell)
                            .AlignRight()
                            .Text("Subtotal")
                            .Style(PdfStyles.HeaderTabla);

                        header.Cell().Element(HeaderCell)
                            .AlignCenter()
                            .Text("Color")
                            .Style(PdfStyles.HeaderTabla);
                    });

                    foreach (var item in lista)
                    {
                        bool esKg = string.IsNullOrWhiteSpace(item.UnidadMedida)
                            || item.UnidadMedida == "KG";

                        string unidad = esKg ? "KG" : "UND";

                        string cantidad = esKg
                            ? item.CantidadKg.ToString("N2", Cultura)
                            : item.CantidadUnidades.ToString("N0", Cultura);

                        string kgBulto = esKg
                            ? item.KgPorBulto.ToString("N2", Cultura)
                            : "-";

                        string bultos = esKg
                            ? item.Bultos.ToString("N0", Cultura)
                            : "-";

                        string costo = esKg
                            ? item.CostoKg.ToString("C0", Cultura)
                            : item.CostoUnidad.ToString("C0", Cultura);

                        table.Cell().Element(BodyCell)
                            .Text(item.Material?.DescripcionCompra ?? "-")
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
                            .Text(kgBulto)
                            .Style(PdfStyles.CeldaTabla);

                        table.Cell().Element(BodyCell)
                            .AlignRight()
                            .Text(bultos)
                            .Style(PdfStyles.CeldaTabla);

                        table.Cell().Element(BodyCell)
                            .AlignRight()
                            .Text(costo)
                            .Style(PdfStyles.CeldaTabla);

                        table.Cell().Element(BodyCell)
                            .AlignRight()
                            .Text(item.Subtotal.ToString("C0", Cultura))
                            .Style(PdfStyles.CeldaTabla);

                        table.Cell().Element(BodyCell)
                            .AlignCenter()
                            .Text(item.Color ?? "-")
                            .Style(PdfStyles.CeldaTabla);
                    }
                });
        });
    }

    public static IContainer HeaderCell(IContainer container)
    {
        return container
            .Background(PdfColors.VerdePrincipal)
            .BorderBottom(1)
            .BorderColor(PdfColors.GrisClaro)
            .PaddingVertical(6)
            .PaddingHorizontal(4)
            .AlignCenter()
            .AlignMiddle();
    }

    public static IContainer BodyCell(IContainer container)
    {
        return container
            .BorderBottom(1)
            .BorderColor(PdfColors.GrisClaro)
            .PaddingVertical(5)
            .PaddingHorizontal(4);
    }
}
