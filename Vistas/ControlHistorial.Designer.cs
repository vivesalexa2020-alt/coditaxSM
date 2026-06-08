namespace TaxisSMG.Vistas
{
    partial class ControlHistorial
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.panelFiltros = new System.Windows.Forms.Panel();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.dtpFechaDesde = new System.Windows.Forms.DateTimePicker();
            this.dtpFechaHasta = new System.Windows.Forms.DateTimePicker();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.dgvHistorial = new System.Windows.Forms.DataGridView();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblCompletados = new System.Windows.Forms.Label();
            this.lblCancelados = new System.Windows.Forms.Label();
            this.lblIngresos = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            // 
            // panelFiltros
            //
            this.panelFiltros.BackColor = System.Drawing.Color.White;
            this.panelFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFiltros.Height = 80;
            this.panelFiltros.Padding = new System.Windows.Forms.Padding(20, 15, 20, 10);
            // 
            // lblTitulo
            //
            this.lblTitulo = new System.Windows.Forms.Label();
            lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblTitulo.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblTitulo.Location = new System.Drawing.Point(20, 15);
            lblTitulo.Size = new System.Drawing.Size(300, 30);
            lblTitulo.Text = "HISTORIAL DE VIAJES";
            this.panelFiltros.Controls.Add(lblTitulo);
            // 
            // lblBuscar
            //
            this.lblBuscar = new System.Windows.Forms.Label();
            lblBuscar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            lblBuscar.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblBuscar.Location = new System.Drawing.Point(20, 50);
            lblBuscar.Size = new System.Drawing.Size(60, 20);
            lblBuscar.Text = "Buscar";
            this.panelFiltros.Controls.Add(lblBuscar);
            // 
            // txtBuscar
            //
            this.txtBuscar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtBuscar.Location = new System.Drawing.Point(80, 47);
            this.txtBuscar.Size = new System.Drawing.Size(180, 25);
            this.txtBuscar.PlaceholderText = "Folio, taxista, placa...";
            this.panelFiltros.Controls.Add(this.txtBuscar);
            // 
            // lblDesde
            //
            this.lblDesde = new System.Windows.Forms.Label();
            lblDesde.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            lblDesde.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblDesde.Location = new System.Drawing.Point(280, 50);
            lblDesde.Size = new System.Drawing.Size(45, 20);
            lblDesde.Text = "Desde";
            this.panelFiltros.Controls.Add(lblDesde);
            // 
            // dtpFechaDesde
            //
            this.dtpFechaDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaDesde.Location = new System.Drawing.Point(325, 47);
            this.dtpFechaDesde.Size = new System.Drawing.Size(130, 25);
            this.dtpFechaDesde.Value = new System.DateTime(2026, 5, 7, 0, 0, 0, 0);
            this.panelFiltros.Controls.Add(this.dtpFechaDesde);
            // 
            // lblHasta
            //
            this.lblHasta = new System.Windows.Forms.Label();
            lblHasta.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            lblHasta.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblHasta.Location = new System.Drawing.Point(475, 50);
            lblHasta.Size = new System.Drawing.Size(45, 20);
            lblHasta.Text = "Hasta";
            this.panelFiltros.Controls.Add(lblHasta);
            // 
            // dtpFechaHasta
            //
            this.dtpFechaHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaHasta.Location = new System.Drawing.Point(520, 47);
            this.dtpFechaHasta.Size = new System.Drawing.Size(130, 25);
            this.dtpFechaHasta.Value = new System.DateTime(2026, 6, 6, 0, 0, 0, 0);
            this.panelFiltros.Controls.Add(this.dtpFechaHasta);
            // 
            // lblEstado
            //
            this.lblEstadoLabel = new System.Windows.Forms.Label();
            lblEstadoLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            lblEstadoLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblEstadoLabel.Location = new System.Drawing.Point(670, 50);
            lblEstadoLabel.Size = new System.Drawing.Size(45, 20);
            lblEstadoLabel.Text = "Estado";
            this.panelFiltros.Controls.Add(lblEstadoLabel);
            // 
            // cmbEstado
            //
            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.Items.AddRange(new object[] { "Todos", "Programado", "En Curso", "Completado", "Cancelado" });
            this.cmbEstado.Location = new System.Drawing.Point(715, 47);
            this.cmbEstado.Size = new System.Drawing.Size(130, 25);
            this.cmbEstado.SelectedIndex = 0;
            this.panelFiltros.Controls.Add(this.cmbEstado);
            // 
            // btnBuscar
            //
            this.btnBuscar.BackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.btnBuscar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuscar.FlatAppearance.BorderSize = 0;
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnBuscar.ForeColor = System.Drawing.Color.White;
            this.btnBuscar.Location = new System.Drawing.Point(865, 47);
            this.btnBuscar.Size = new System.Drawing.Size(100, 30);
            this.btnBuscar.Text = "BUSCAR";
            this.btnBuscar.UseVisualStyleBackColor = false;
            this.panelFiltros.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.panelFiltros);
            // 
            // dgvHistorial
            //
            this.dgvHistorial.AllowUserToAddRows = false;
            this.dgvHistorial.AllowUserToDeleteRows = false;
            this.dgvHistorial.AutoGenerateColumns = true;
            this.dgvHistorial.BackgroundColor = System.Drawing.Color.White;
            this.dgvHistorial.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvHistorial.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHistorial.MultiSelect = false;
            this.dgvHistorial.ReadOnly = true;
            this.dgvHistorial.RowHeadersVisible = false;
            this.dgvHistorial.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHistorial.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.Controls.Add(this.dgvHistorial);
            // 
            // panelFooter
            //
            this.panelFooter = new System.Windows.Forms.Panel();
            panelFooter.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            panelFooter.Height = 50;
            panelFooter.Padding = new System.Windows.Forms.Padding(15, 8, 15, 8);
            // 
            // lblTotal
            //
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTotal.Location = new System.Drawing.Point(15, 8);
            // 
            // lblCompletados
            //
            this.lblCompletados.AutoSize = true;
            this.lblCompletados.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCompletados.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.lblCompletados.Location = new System.Drawing.Point(220, 8);
            // 
            // lblCancelados
            //
            this.lblCancelados.AutoSize = true;
            this.lblCancelados.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCancelados.ForeColor = System.Drawing.Color.FromArgb(239, 68, 68);
            this.lblCancelados.Location = new System.Drawing.Point(420, 8);
            // 
            // lblIngresos
            //
            this.lblIngresos.AutoSize = true;
            this.lblIngresos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblIngresos.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblIngresos.Location = new System.Drawing.Point(620, 8);
            panelFooter.Controls.Add(this.lblTotal);
            panelFooter.Controls.Add(this.lblCompletados);
            panelFooter.Controls.Add(this.lblCancelados);
            panelFooter.Controls.Add(this.lblIngresos);
            this.Controls.Add(panelFooter);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelFiltros;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.DateTimePicker dtpFechaDesde;
        private System.Windows.Forms.DateTimePicker dtpFechaHasta;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.DataGridView dgvHistorial;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblCompletados;
        private System.Windows.Forms.Label lblCancelados;
        private System.Windows.Forms.Label lblIngresos;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.Label lblDesde;
        private System.Windows.Forms.Label lblHasta;
        private System.Windows.Forms.Label lblEstadoLabel;
        private System.Windows.Forms.Panel panelFooter;
    }
}
