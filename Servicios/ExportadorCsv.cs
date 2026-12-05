using System.Globalization;
using System.IO;
using System.Text;

namespace ReporteVentas.Servicios
{
    /// <summary>Exporta el reporte a CSV (se abre en Excel).</summary>
    public class ExportadorCsv
    {
        public void Exportar(List<VentaReporte> ventas, string ruta)
        {
            string s = CultureInfo.CurrentCulture.TextInfo.ListSeparator;
            var texto = new StringBuilder();
            texto.AppendLine(string.Join(s, "Pedido", "Fecha", "Cliente", "Subtotal", "Impuesto", "Total"));

            foreach (var v in ventas)
            {
                string cliente = "\"" + v.Cliente.Replace("\"", "\"\"") + "\"";
                texto.AppendLine(string.Join(s, v.Pedido, v.Fecha.ToShortDateString(), cliente,
                    v.Subtotal.ToString("F2"), v.Impuesto.ToString("F2"), v.Total.ToString("F2")));
            }

            File.WriteAllText(ruta, texto.ToString(), new UTF8Encoding(true));
        }
    }
}