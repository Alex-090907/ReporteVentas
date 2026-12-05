using Microsoft.EntityFrameworkCore;
using ReporteVentas.Datos;

namespace ReporteVentas.Servicios
{
    /// <summary>Consulta las ventas con filtros (LINQ parametrizado).</summary>
    public class VentaServicio
    {
        public List<VentaReporte> Buscar(DateTime desde, DateTime hasta, string cliente)
        {
            using var db = new AdventureWorksContext();

            DateTime inicio = desde.Date;
            DateTime fin = hasta.Date.AddDays(1);

            var consulta = db.SalesOrderHeaders
                .AsNoTracking()
                .Where(v => v.OrderDate >= inicio && v.OrderDate < fin);

            if (!string.IsNullOrWhiteSpace(cliente))
            {
                string texto = cliente.Trim();
                consulta = consulta.Where(v => v.Customer.Person != null &&
                    (v.Customer.Person.FirstName + " " + v.Customer.Person.LastName).Contains(texto));
            }

            return consulta
                .OrderBy(v => v.OrderDate)
                .Select(v => new VentaReporte
                {
                    Pedido = v.SalesOrderId,
                    Fecha = v.OrderDate,
                    Cliente = v.Customer.Person == null
                        ? "Sin nombre"
                        : v.Customer.Person.FirstName + " " + v.Customer.Person.LastName,
                    Subtotal = v.SubTotal,
                    Impuesto = v.TaxAmt,
                    Total = v.TotalDue
                })
                .ToList();
        }
    }
}