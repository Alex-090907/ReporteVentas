using ReporteVentas.Servicios;

namespace ReporteVentas
{
    public partial class FrmReporte : Form
    {
        private readonly VentaServicio _servicio = new();
        private List<VentaReporte> _ventas = new();
        private string _filtros = "";

        public FrmReporte()
        {
            InitializeComponent();
            dtpDesde.Value = new DateTime(2000, 1, 1);
            dtpHasta.Value = DateTime.Today;
        }

        private void btnBuscar_Click(object? sender, EventArgs e)
        {
            if (dtpDesde.Value.Date > dtpHasta.Value.Date)
            {
                MessageBox.Show("La fecha 'Desde' no puede ser mayor que 'Hasta'.");
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                lblEstado.Text = "Buscando...";

                _ventas = _servicio.Buscar(dtpDesde.Value, dtpHasta.Value, txtCliente.Text);
                _filtros = $"Desde {dtpDesde.Value:d} hasta {dtpHasta.Value:d}   Cliente: " +
                    (string.IsNullOrWhiteSpace(txtCliente.Text) ? "Todos" : txtCliente.Text.Trim());

                dgvVentas.DataSource = _ventas;
                foreach (string columna in new[] { "Subtotal", "Impuesto", "Total" })
                    dgvVentas.Columns[columna]!.DefaultCellStyle.Format = "N2";

                lblEstado.Text = $"{_ventas.Count} registros. Total: {_ventas.Sum(v => v.Total):N2}";
            }
            catch (Exception ex)
            {
                _ventas = new();
                dgvVentas.DataSource = null;
                lblEstado.Text = "Error al consultar.";
                MessageBox.Show(ex.Message, "Error");
            }
            finally
            {
                btnExportar.Enabled = btnImprimir.Enabled = _ventas.Count > 0;
                Cursor = Cursors.Default;
            }
        }

        private void btnExportar_Click(object? sender, EventArgs e)
        {
            using var dialogo = new SaveFileDialog
            {
                Filter = "Archivo CSV (*.csv)|*.csv",
                FileName = "ReporteVentas.csv"
            };
            if (dialogo.ShowDialog() != DialogResult.OK) return;

            try
            {
                new ExportadorCsv().Exportar(_ventas, dialogo.FileName);
                lblEstado.Text = "Reporte exportado.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al exportar");
            }
        }

        private void btnImprimir_Click(object? sender, EventArgs e)
        {
            if (_ventas.Count > 2000 && MessageBox.Show(
                "Son muchos registros y puede tardar. ¿Continuar?", "Imprimir",
                MessageBoxButtons.YesNo) == DialogResult.No) return;

            try
            {
                using var documento = new ImpresorReporte(_ventas, _filtros).CrearDocumento();
                using var vista = new PrintPreviewDialog { Document = documento, Width = 900, Height = 700 };
                vista.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al imprimir");
            }
        }
    }
}