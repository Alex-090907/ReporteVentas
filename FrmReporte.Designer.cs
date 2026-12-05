namespace ReporteVentas
{
    partial class FrmReporte
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblDesde = new Label();
            dtpDesde = new DateTimePicker();
            lblHasta = new Label();
            dtpHasta = new DateTimePicker();
            lblCliente = new Label();
            txtCliente = new TextBox();
            btnBuscar = new Button();
            dgvVentas = new DataGridView();
            btnExportar = new Button();
            btnImprimir = new Button();
            lblEstado = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvVentas).BeginInit();
            SuspendLayout();
            // 
            // lblDesde
            // 
            lblDesde.AutoSize = true;
            lblDesde.Location = new Point(20, 24);
            lblDesde.Name = "lblDesde";
            lblDesde.Text = "Desde:";
            // 
            // dtpDesde
            // 
            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Location = new Point(75, 20);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(120, 23);
            dtpDesde.TabIndex = 0;
            // 
            // lblHasta
            // 
            lblHasta.AutoSize = true;
            lblHasta.Location = new Point(215, 24);
            lblHasta.Name = "lblHasta";
            lblHasta.Text = "Hasta:";
            // 
            // dtpHasta
            // 
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Location = new Point(270, 20);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(120, 23);
            dtpHasta.TabIndex = 1;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(410, 24);
            lblCliente.Name = "lblCliente";
            lblCliente.Text = "Cliente:";
            // 
            // txtCliente
            // 
            txtCliente.Location = new Point(470, 20);
            txtCliente.MaxLength = 50;
            txtCliente.Name = "txtCliente";
            txtCliente.Size = new Size(250, 23);
            txtCliente.TabIndex = 2;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(750, 16);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(130, 30);
            btnBuscar.TabIndex = 3;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // dgvVentas
            // 
            dgvVentas.AllowUserToAddRows = false;
            dgvVentas.AllowUserToDeleteRows = false;
            dgvVentas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVentas.Location = new Point(20, 62);
            dgvVentas.Name = "dgvVentas";
            dgvVentas.ReadOnly = true;
            dgvVentas.RowHeadersVisible = false;
            dgvVentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVentas.Size = new Size(860, 395);
            dgvVentas.TabIndex = 4;
            // 
            // btnExportar
            // 
            btnExportar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnExportar.Enabled = false;
            btnExportar.Location = new Point(20, 472);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(110, 32);
            btnExportar.TabIndex = 5;
            btnExportar.Text = "Exportar";
            btnExportar.UseVisualStyleBackColor = true;
            btnExportar.Click += btnExportar_Click;
            // 
            // btnImprimir
            // 
            btnImprimir.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnImprimir.Enabled = false;
            btnImprimir.Location = new Point(145, 472);
            btnImprimir.Name = "btnImprimir";
            btnImprimir.Size = new Size(110, 32);
            btnImprimir.TabIndex = 6;
            btnImprimir.Text = "Imprimir";
            btnImprimir.UseVisualStyleBackColor = true;
            btnImprimir.Click += btnImprimir_Click;
            // 
            // lblEstado
            // 
            lblEstado.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(280, 481);
            lblEstado.Name = "lblEstado";
            lblEstado.Text = "Listo.";
            // 
            // FrmReporte
            // 
            AcceptButton = btnBuscar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 520);
            Controls.Add(lblDesde);
            Controls.Add(dtpDesde);
            Controls.Add(lblHasta);
            Controls.Add(dtpHasta);
            Controls.Add(lblCliente);
            Controls.Add(txtCliente);
            Controls.Add(btnBuscar);
            Controls.Add(dgvVentas);
            Controls.Add(btnExportar);
            Controls.Add(btnImprimir);
            Controls.Add(lblEstado);
            MinimumSize = new Size(916, 450);
            Name = "FrmReporte";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reporte de Ventas";
            ((System.ComponentModel.ISupportInitialize)dgvVentas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDesde;
        private DateTimePicker dtpDesde;
        private Label lblHasta;
        private DateTimePicker dtpHasta;
        private Label lblCliente;
        private TextBox txtCliente;
        private Button btnBuscar;
        private DataGridView dgvVentas;
        private Button btnExportar;
        private Button btnImprimir;
        private Label lblEstado;
    }
}