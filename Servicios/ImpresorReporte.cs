using System.Drawing.Printing;

namespace ReporteVentas.Servicios
{
    /// <summary>Dibuja el informe con logotipo, encabezados y número de página.</summary>
    public class ImpresorReporte
    {
        private const int AltoFila = 20;
        private static readonly int[] Anchos = { 70, 80, 300, 100, 90, 110 };
        private static readonly string[] Titulos = { "Pedido", "Fecha", "Cliente", "Subtotal", "Impuesto", "Total" };

        private readonly List<VentaReporte> _ventas;
        private readonly string _filtros;
        private int _indice;
        private int _pagina;

        public ImpresorReporte(List<VentaReporte> ventas, string filtros)
        {
            _ventas = ventas;
            _filtros = filtros;
        }

        public PrintDocument CrearDocumento()
        {
            var documento = new PrintDocument { DocumentName = "Reporte de Ventas" };
            documento.DefaultPageSettings.Margins = new Margins(50, 50, 50, 50);
            documento.BeginPrint += (s, e) => { _indice = 0; _pagina = 0; };
            documento.PrintPage += DibujarPagina;
            return documento;
        }

        private void DibujarPagina(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics!;
            Rectangle m = e.MarginBounds;
            using var fuente = new Font("Segoe UI", 9);
            using var negrita = new Font("Segoe UI", 9, FontStyle.Bold);
            using var titulo = new Font("Segoe UI", 16, FontStyle.Bold);

            int filasPorPagina = (m.Height - 165) / AltoFila;
            int paginas = (int)Math.Ceiling(_ventas.Count / (double)filasPorPagina);
            _pagina++;

            // Logotipo y encabezado
            g.FillRectangle(Brushes.SteelBlue, m.Left, m.Top, 50, 50);
            g.DrawString("AW", titulo, Brushes.White, m.Left + 6, m.Top + 10);
            g.DrawString("Reporte de Ventas", titulo, Brushes.Black, m.Left + 65, m.Top);
            g.DrawString(_filtros, fuente, Brushes.DimGray, m.Left + 65, m.Top + 32);

            float escala = m.Width / 750f;
            float y = m.Top + 80;

            g.FillRectangle(Brushes.LightSteelBlue, m.Left, y, m.Width, AltoFila);
            DibujarFila(g, negrita, Titulos, m.Left, y, escala);
            y += 35;

            for (int i = 0; i < filasPorPagina && _indice < _ventas.Count; i++, _indice++)
            {
                var v = _ventas[_indice];
                string[] datos =
                {
                    v.Pedido.ToString(), v.Fecha.ToShortDateString(), v.Cliente,
                    v.Subtotal.ToString("N2"), v.Impuesto.ToString("N2"), v.Total.ToString("N2")
                };
                DibujarFila(g, fuente, datos, m.Left, y, escala);
                y += AltoFila;
            }

            e.HasMorePages = _indice < _ventas.Count;

            if (!e.HasMorePages)
            {
                g.DrawLine(Pens.Black, m.Left, y + 2, m.Right, y + 2);
                g.DrawString($"Registros: {_ventas.Count}    Total general: {_ventas.Sum(v => v.Total):N2}",
                    negrita, Brushes.Black, m.Left, y + 6);
            }

            g.DrawString($"Página {_pagina} de {paginas}", fuente, Brushes.Black, m.Right - 100, m.Bottom - 18);
        }

        private static void DibujarFila(Graphics g, Font fuente, string[] datos, float x, float y, float escala)
        {
            using var formato = new StringFormat(StringFormatFlags.NoWrap)
            {
                Trimming = StringTrimming.EllipsisCharacter
            };

            for (int i = 0; i < datos.Length; i++)
            {
                formato.Alignment = i >= 3 ? StringAlignment.Far : StringAlignment.Near;
                float ancho = Anchos[i] * escala;
                g.DrawString(datos[i], fuente, Brushes.Black, new RectangleF(x, y + 2, ancho - 4, AltoFila), formato);
                x += ancho;
            }
        }
    }
}