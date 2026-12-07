
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SistemaFlota.Services.Pdf.Styles;

namespace SistemaFlota.Services.Pdf.Components
{
    public static class HeaderEmpresa
    {
        public static void Dibujar(
            IContainer container,
            string logo,
            ConfiguracionEmpresa empresa,
            string tituloDocumento,
            string codigoFormato,
            string fechaFormato,
            string numeroDocumento)
        {
            container
                .BackgroundLinearGradient(
                    0,
                    new[]
                    {
                        Color.FromHex(PdfColors.VerdePrincipal),
                        Color.FromHex(PdfColors.VerdeOscuro)
                    })
                .Padding(15)
                .Row(row =>
                {
                    // LOGO
                    row.ConstantItem(110)
                        .Background(Colors.White)
                        .CornerRadius(7)
                        .Padding(9)
                        .AlignMiddle()
                        .Element(x =>
                        {
                            if (File.Exists(logo))
                            {
                                x.Image(logo).FitArea();
                            }
                            else
                            {
                                x.AlignCenter()
                                    .AlignMiddle()
                                    .Text("LOGO")
                                    .Bold()
                                    .FontSize(12)
                                    .FontColor(PdfColors.AzulOscuro);
                            }
                        });

                    row.ConstantItem(18);

                    // INFORMACIÓN DE LA EMPRESA
                    row.RelativeItem()
                        .AlignMiddle()
                        .Column(col =>
                        {
                            col.Spacing(3);

                            col.Item()
                                .Text(empresa.NombreEmpresa.ToUpper())
                                .FontSize(15)
                                .Bold()
                                .FontColor(Colors.White);

                            col.Item()
                                .Text($"NIT: {empresa.NIT}")
                                .FontSize(9)
                                .FontColor(Colors.White);

                            col.Item()
                                .Text(empresa.Direccion)
                                .FontSize(9)
                                .FontColor(Colors.White);

                            col.Item()
                                .Text($"Tel: {empresa.Telefono}")
                                .FontSize(9)
                                .FontColor(Colors.White);

                            col.Item()
                                .Text(empresa.Email)
                                .FontSize(9)
                                .FontColor(Colors.White);

                            if (!string.IsNullOrWhiteSpace(empresa.SitioWeb))
                            {
                                col.Item()
                                    .Text(empresa.SitioWeb)
                                    .FontSize(9)
                                    .FontColor(Colors.White);
                            }

                            col.Item()
                                .Text("Dosquebradas - Risaralda")
                                .FontSize(9)
                                .FontColor(Colors.White);
                        });

                    row.ConstantItem(18);

                    // PANEL DEL DOCUMENTO
                    row.ConstantItem(150)
                        .Background(Colors.White)
                        .CornerRadius(7)
                        .Padding(10)
                        .AlignMiddle()
                        .Column(col =>
                        {
                            col.Spacing(6);

                            // CATEGORÍA / CÓDIGO
                            col.Item()
                                .AlignCenter()
                                .Text(string.IsNullOrWhiteSpace(codigoFormato)
                                    ? "GECOBAGS"
                                    : codigoFormato.ToUpper())
                                .FontSize(9)
                                .Bold()
                                .FontColor(PdfColors.VerdePrincipal);

                            col.Item()
                                .LineHorizontal(1)
                                .LineColor(PdfColors.GrisClaro);

                            // TÍTULO DEL DOCUMENTO
                            col.Item()
                                .AlignCenter()
                                .Text(tituloDocumento.ToUpper())
                                .FontSize(10)
                                .Bold()
                                .FontColor(PdfColors.AzulOscuro);

                            // FECHA (SI EXISTE)
                            if (!string.IsNullOrWhiteSpace(fechaFormato))
                            {
                                col.Item()
                                    .AlignCenter()
                                    .Text(fechaFormato)
                                    .FontSize(8)
                                    .FontColor(PdfColors.AzulOscuro);
                            }

                            col.Item()
                                .LineHorizontal(1)
                                .LineColor(PdfColors.GrisClaro);

                            // NÚMERO / TOTAL
                            col.Item()
                                .AlignCenter()
                                .Text(numeroDocumento)
                                .FontSize(13)
                                .Bold()
                                .FontColor(PdfColors.AzulOscuro);
                        });
                });
        }
    }
}
