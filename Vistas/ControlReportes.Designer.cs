namespace TaxisSMG.Vistas
{
    partial class ControlReportes
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            var dgvStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            var dgvStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            panelFiltros = new System.Windows.Forms.Panel();
            btnGenerarPDF = new System.Windows.Forms.Button();
            btnBuscar = new System.Windows.Forms.Button();
            btnLimpiar = new System.Windows.Forms.Button();
            lblFiltroOperador = new System.Windows.Forms.Label();
            cmbOperadores = new System.Windows.Forms.ComboBox();
            lblFiltroTaxista = new System.Windows.Forms.Label();
            cmbTaxistas = new System.Windows.Forms.ComboBox();
            lblFin = new System.Windows.Forms.Label();
            dtpFin = new System.Windows.Forms.DateTimePicker();
            lblInicio = new System.Windows.Forms.Label();
            dtpInicio = new System.Windows.Forms.DateTimePicker();
            panelKpis = new System.Windows.Forms.Panel();
            cardComisiones = new System.Windows.Forms.Panel();
            lblComisionesValor = new System.Windows.Forms.Label();
            lblComisionesTitulo = new System.Windows.Forms.Label();
            cardCancelaciones = new System.Windows.Forms.Panel();
            lblCancelacionesValor = new System.Windows.Forms.Label();
            lblCancelacionesTitulo = new System.Windows.Forms.Label();
            cardMontoTotal = new System.Windows.Forms.Panel();
            lblMontoTotalValor = new System.Windows.Forms.Label();
            lblMontoTotalTitulo = new System.Windows.Forms.Label();
            cardTotalViajes = new System.Windows.Forms.Panel();
            lblTotalViajesValor = new System.Windows.Forms.Label();
            lblTotalViajesTitulo = new System.Windows.Forms.Label();
            dgvViajes = new System.Windows.Forms.DataGridView();
            panelFiltros.SuspendLayout();
            panelKpis.SuspendLayout();
            cardComisiones.SuspendLayout();
            cardCancelaciones.SuspendLayout();
            cardMontoTotal.SuspendLayout();
            cardTotalViajes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvViajes).BeginInit();
            SuspendLayout();

            // panelFiltros
            panelFiltros.BackColor = System.Drawing.Color.White;
            panelFiltros.Controls.Add(btnGenerarPDF);
            panelFiltros.Controls.Add(btnBuscar);
            panelFiltros.Controls.Add(btnLimpiar);
            panelFiltros.Controls.Add(lblFiltroOperador);
            panelFiltros.Controls.Add(cmbOperadores);
            panelFiltros.Controls.Add(lblFiltroTaxista);
            panelFiltros.Controls.Add(cmbTaxistas);
            panelFiltros.Controls.Add(lblFin);
            panelFiltros.Controls.Add(dtpFin);
            panelFiltros.Controls.Add(lblInicio);
            panelFiltros.Controls.Add(dtpInicio);
            panelFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            panelFiltros.Location = new System.Drawing.Point(0, 0);
            panelFiltros.Name = "panelFiltros";
            panelFiltros.Size = new System.Drawing.Size(900, 85);
            panelFiltros.TabIndex = 0;

            // lblInicio
            lblInicio.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            lblInicio.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblInicio.Location = new System.Drawing.Point(15, 10);
            lblInicio.Name = "lblInicio";
            lblInicio.Size = new System.Drawing.Size(130, 18);
            lblInicio.TabIndex = 0;
            lblInicio.Text = "Fecha Inicio";

            // dtpInicio
            dtpInicio.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpInicio.Location = new System.Drawing.Point(15, 30);
            dtpInicio.Name = "dtpInicio";
            dtpInicio.Size = new System.Drawing.Size(130, 23);
            dtpInicio.TabIndex = 1;

            // lblFin
            lblFin.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            lblFin.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblFin.Location = new System.Drawing.Point(160, 10);
            lblFin.Name = "lblFin";
            lblFin.Size = new System.Drawing.Size(130, 18);
            lblFin.TabIndex = 2;
            lblFin.Text = "Fecha Fin";

            // dtpFin
            dtpFin.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpFin.Location = new System.Drawing.Point(160, 30);
            dtpFin.Name = "dtpFin";
            dtpFin.Size = new System.Drawing.Size(130, 23);
            dtpFin.TabIndex = 3;

            // lblFiltroTaxista
            lblFiltroTaxista.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            lblFiltroTaxista.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblFiltroTaxista.Location = new System.Drawing.Point(310, 10);
            lblFiltroTaxista.Name = "lblFiltroTaxista";
            lblFiltroTaxista.Size = new System.Drawing.Size(190, 18);
            lblFiltroTaxista.TabIndex = 4;
            lblFiltroTaxista.Text = "Chofer";

            // cmbTaxistas
            cmbTaxistas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbTaxistas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cmbTaxistas.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            cmbTaxistas.Location = new System.Drawing.Point(310, 30);
            cmbTaxistas.Name = "cmbTaxistas";
            cmbTaxistas.Size = new System.Drawing.Size(190, 25);
            cmbTaxistas.TabIndex = 5;

            // lblFiltroOperador
            lblFiltroOperador.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            lblFiltroOperador.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblFiltroOperador.Location = new System.Drawing.Point(515, 10);
            lblFiltroOperador.Name = "lblFiltroOperador";
            lblFiltroOperador.Size = new System.Drawing.Size(160, 18);
            lblFiltroOperador.TabIndex = 6;
            lblFiltroOperador.Text = "Operador de Despacho";

            // cmbOperadores
            cmbOperadores.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbOperadores.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cmbOperadores.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            cmbOperadores.Location = new System.Drawing.Point(515, 30);
            cmbOperadores.Name = "cmbOperadores";
            cmbOperadores.Size = new System.Drawing.Size(160, 25);
            cmbOperadores.TabIndex = 7;

            // btnBuscar
            btnBuscar.BackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            btnBuscar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBuscar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnBuscar.ForeColor = System.Drawing.Color.White;
            btnBuscar.Location = new System.Drawing.Point(700, 10);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new System.Drawing.Size(90, 30);
            btnBuscar.TabIndex = 8;
            btnBuscar.Text = "BUSCAR";
            btnBuscar.UseVisualStyleBackColor = false;

            // btnLimpiar
            btnLimpiar.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            btnLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnLimpiar.ForeColor = System.Drawing.Color.White;
            btnLimpiar.Location = new System.Drawing.Point(700, 46);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new System.Drawing.Size(90, 28);
            btnLimpiar.TabIndex = 9;
            btnLimpiar.Text = "LIMPIAR";
            btnLimpiar.UseVisualStyleBackColor = false;

            // btnGenerarPDF
            btnGenerarPDF.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            btnGenerarPDF.Cursor = System.Windows.Forms.Cursors.Hand;
            btnGenerarPDF.FlatAppearance.BorderSize = 0;
            btnGenerarPDF.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnGenerarPDF.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnGenerarPDF.ForeColor = System.Drawing.Color.White;
            btnGenerarPDF.Location = new System.Drawing.Point(800, 46);
            btnGenerarPDF.Name = "btnGenerarPDF";
            btnGenerarPDF.Size = new System.Drawing.Size(90, 28);
            btnGenerarPDF.TabIndex = 11;
            btnGenerarPDF.Text = "REPORTE";
            btnGenerarPDF.UseVisualStyleBackColor = false;

            // panelKpis
            panelKpis.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            panelKpis.Controls.Add(cardTotalViajes);
            panelKpis.Controls.Add(cardMontoTotal);
            panelKpis.Controls.Add(cardCancelaciones);
            panelKpis.Controls.Add(cardComisiones);
            panelKpis.Dock = System.Windows.Forms.DockStyle.Top;
            panelKpis.Location = new System.Drawing.Point(0, 85);
            panelKpis.Name = "panelKpis";
            panelKpis.Size = new System.Drawing.Size(900, 85);
            panelKpis.TabIndex = 1;

            // cardTotalViajes
            cardTotalViajes.BackColor = System.Drawing.Color.White;
            cardTotalViajes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            cardTotalViajes.Controls.Add(lblTotalViajesValor);
            cardTotalViajes.Controls.Add(lblTotalViajesTitulo);
            cardTotalViajes.Location = new System.Drawing.Point(15, 12);
            cardTotalViajes.Name = "cardTotalViajes";
            cardTotalViajes.Size = new System.Drawing.Size(210, 60);
            cardTotalViajes.TabIndex = 0;

            lblTotalViajesTitulo.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            lblTotalViajesTitulo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblTotalViajesTitulo.Location = new System.Drawing.Point(10, 6);
            lblTotalViajesTitulo.Name = "lblTotalViajesTitulo";
            lblTotalViajesTitulo.Size = new System.Drawing.Size(190, 15);
            lblTotalViajesTitulo.TabIndex = 0;
            lblTotalViajesTitulo.Text = "VIAJES REALIZADOS";

            lblTotalViajesValor.Font = new System.Drawing.Font("Segoe UI Black", 14F, System.Drawing.FontStyle.Bold);
            lblTotalViajesValor.ForeColor = System.Drawing.Color.FromArgb(59, 130, 246);
            lblTotalViajesValor.Location = new System.Drawing.Point(10, 25);
            lblTotalViajesValor.Name = "lblTotalViajesValor";
            lblTotalViajesValor.Size = new System.Drawing.Size(190, 25);
            lblTotalViajesValor.TabIndex = 1;
            lblTotalViajesValor.Text = "0";

            // cardMontoTotal
            cardMontoTotal.BackColor = System.Drawing.Color.White;
            cardMontoTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            cardMontoTotal.Controls.Add(lblMontoTotalValor);
            cardMontoTotal.Controls.Add(lblMontoTotalTitulo);
            cardMontoTotal.Location = new System.Drawing.Point(240, 12);
            cardMontoTotal.Name = "cardMontoTotal";
            cardMontoTotal.Size = new System.Drawing.Size(210, 60);
            cardMontoTotal.TabIndex = 1;

            lblMontoTotalTitulo.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            lblMontoTotalTitulo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblMontoTotalTitulo.Location = new System.Drawing.Point(10, 6);
            lblMontoTotalTitulo.Name = "lblMontoTotalTitulo";
            lblMontoTotalTitulo.Size = new System.Drawing.Size(190, 15);
            lblMontoTotalTitulo.TabIndex = 0;
            lblMontoTotalTitulo.Text = "MONTO TOTAL";

            lblMontoTotalValor.Font = new System.Drawing.Font("Segoe UI Black", 14F, System.Drawing.FontStyle.Bold);
            lblMontoTotalValor.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129);
            lblMontoTotalValor.Location = new System.Drawing.Point(10, 25);
            lblMontoTotalValor.Name = "lblMontoTotalValor";
            lblMontoTotalValor.Size = new System.Drawing.Size(190, 25);
            lblMontoTotalValor.TabIndex = 1;
            lblMontoTotalValor.Text = "$0.00";

            // cardCancelaciones
            cardCancelaciones.BackColor = System.Drawing.Color.White;
            cardCancelaciones.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            cardCancelaciones.Controls.Add(lblCancelacionesValor);
            cardCancelaciones.Controls.Add(lblCancelacionesTitulo);
            cardCancelaciones.Location = new System.Drawing.Point(465, 12);
            cardCancelaciones.Name = "cardCancelaciones";
            cardCancelaciones.Size = new System.Drawing.Size(210, 60);
            cardCancelaciones.TabIndex = 2;

            lblCancelacionesTitulo.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            lblCancelacionesTitulo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblCancelacionesTitulo.Location = new System.Drawing.Point(10, 6);
            lblCancelacionesTitulo.Name = "lblCancelacionesTitulo";
            lblCancelacionesTitulo.Size = new System.Drawing.Size(190, 15);
            lblCancelacionesTitulo.TabIndex = 0;
            lblCancelacionesTitulo.Text = "CANCELACIONES";

            lblCancelacionesValor.Font = new System.Drawing.Font("Segoe UI Black", 14F, System.Drawing.FontStyle.Bold);
            lblCancelacionesValor.ForeColor = System.Drawing.Color.FromArgb(239, 68, 68);
            lblCancelacionesValor.Location = new System.Drawing.Point(10, 25);
            lblCancelacionesValor.Name = "lblCancelacionesValor";
            lblCancelacionesValor.Size = new System.Drawing.Size(190, 25);
            lblCancelacionesValor.TabIndex = 1;
            lblCancelacionesValor.Text = "0";

            // cardComisiones
            cardComisiones.BackColor = System.Drawing.Color.White;
            cardComisiones.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            cardComisiones.Controls.Add(lblComisionesValor);
            cardComisiones.Controls.Add(lblComisionesTitulo);
            cardComisiones.Location = new System.Drawing.Point(690, 12);
            cardComisiones.Name = "cardComisiones";
            cardComisiones.Size = new System.Drawing.Size(195, 60);
            cardComisiones.TabIndex = 3;

            lblComisionesTitulo.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            lblComisionesTitulo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblComisionesTitulo.Location = new System.Drawing.Point(10, 6);
            lblComisionesTitulo.Name = "lblComisionesTitulo";
            lblComisionesTitulo.Size = new System.Drawing.Size(175, 15);
            lblComisionesTitulo.TabIndex = 0;
            lblComisionesTitulo.Text = "COMISIONES COBRADAS";

            lblComisionesValor.Font = new System.Drawing.Font("Segoe UI Black", 14F, System.Drawing.FontStyle.Bold);
            lblComisionesValor.ForeColor = System.Drawing.Color.FromArgb(147, 51, 234);
            lblComisionesValor.Location = new System.Drawing.Point(10, 25);
            lblComisionesValor.Name = "lblComisionesValor";
            lblComisionesValor.Size = new System.Drawing.Size(175, 25);
            lblComisionesValor.TabIndex = 1;
            lblComisionesValor.Text = "$0.00";

            // dgvViajes
            dgvViajes.AllowUserToAddRows = false;
            dgvViajes.AllowUserToDeleteRows = false;
            dgvViajes.BackgroundColor = System.Drawing.Color.White;
            dgvViajes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvViajes.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dgvStyle1.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            dgvStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            dgvStyle1.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dgvStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            dgvStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dgvStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvViajes.ColumnHeadersDefaultCellStyle = dgvStyle1;
            dgvViajes.ColumnHeadersHeight = 35;
            dgvViajes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dgvStyle2.BackColor = System.Drawing.SystemColors.Window;
            dgvStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dgvStyle2.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dgvStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(16, 185, 129);
            dgvStyle2.SelectionForeColor = System.Drawing.Color.White;
            dgvStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvViajes.DefaultCellStyle = dgvStyle2;
            dgvViajes.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvViajes.EnableHeadersVisualStyles = false;
            dgvViajes.Location = new System.Drawing.Point(0, 170);
            dgvViajes.MultiSelect = false;
            dgvViajes.Name = "dgvViajes";
            dgvViajes.ReadOnly = true;
            dgvViajes.RowHeadersVisible = false;
            dgvViajes.RowTemplate.Height = 32;
            dgvViajes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvViajes.Size = new System.Drawing.Size(900, 430);
            dgvViajes.TabIndex = 2;

            // ControlReportes
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(dgvViajes);
            Controls.Add(panelKpis);
            Controls.Add(panelFiltros);
            Name = "ControlReportes";
            Size = new System.Drawing.Size(900, 600);
            panelFiltros.ResumeLayout(false);
            panelKpis.ResumeLayout(false);
            cardComisiones.ResumeLayout(false);
            cardCancelaciones.ResumeLayout(false);
            cardMontoTotal.ResumeLayout(false);
            cardTotalViajes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvViajes).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelFiltros;
        private System.Windows.Forms.DateTimePicker dtpInicio;
        private System.Windows.Forms.Label lblInicio;
        private System.Windows.Forms.Label lblFin;
        private System.Windows.Forms.DateTimePicker dtpFin;
        private System.Windows.Forms.Label lblFiltroTaxista;
        private System.Windows.Forms.ComboBox cmbTaxistas;
        private System.Windows.Forms.Label lblFiltroOperador;
        private System.Windows.Forms.ComboBox cmbOperadores;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnGenerarPDF;
        private System.Windows.Forms.Panel panelKpis;
        private System.Windows.Forms.Panel cardTotalViajes;
        private System.Windows.Forms.Label lblTotalViajesTitulo;
        private System.Windows.Forms.Label lblTotalViajesValor;
        private System.Windows.Forms.Panel cardMontoTotal;
        private System.Windows.Forms.Label lblMontoTotalTitulo;
        private System.Windows.Forms.Label lblMontoTotalValor;
        private System.Windows.Forms.Panel cardCancelaciones;
        private System.Windows.Forms.Label lblCancelacionesTitulo;
        private System.Windows.Forms.Label lblCancelacionesValor;
        private System.Windows.Forms.Panel cardComisiones;
        private System.Windows.Forms.Label lblComisionesTitulo;
        private System.Windows.Forms.Label lblComisionesValor;
        private System.Windows.Forms.DataGridView dgvViajes;
    }
}
