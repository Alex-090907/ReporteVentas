namespace ReporteVentas.Servicios
{
    /// <summary>Fila que se muestra en el reporte.</summary>
    public class VentaReporte
    {
        public int Pedido { get; set; }
        public DateTime Fecha { get; set; }
        public string Cliente { get; set; } = "";
        public decimal Subtotal { get; set; }
        public decimal Impuesto { get; set; }
        public decimal Total { get; set; }
    }
}