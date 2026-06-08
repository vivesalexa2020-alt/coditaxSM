namespace TaxisSMG.Vistas
{
    partial class ControlCierreTurno
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelEncabezado;
        private System.Windows.Forms.Panel panelTarjetas;
        private System.Windows.Forms.Panel panelAcciones;
        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.Panel panelPendientes;

        private System.Windows.Forms.Label lblTituloPrincipal;
        private System.Windows.Forms.Label lblFechaTurno;

        private System.Windows.Forms.Panel cardViajes;
        private System.Windows.Forms.Panel cardPasajeros;
        private System.Windows.Forms.Panel cardIngresos;
        private System.Windows.Forms.Panel cardPendientes;
        private System.Windows.Forms.Label lblTotalViajes;
        private System.Windows.Forms.Label lblTotalPasajeros;
        private System.Windows.Forms.Label lblTotalIngresos;
        private System.Windows.Forms.Label lblPendientes;
        private System.Windows.Forms.Label lblCapViajes;
        private System.Windows.Forms.Label lblCapPasajeros;
        private System.Windows.Forms.Label lblCapIngresos;
        private System.Windows.Forms.Label lblCapPendientes;

        private System.Windows.Forms.Panel cardCompletados;
        private System.Windows.Forms.Panel cardCancelados;
        private System.Windows.Forms.Panel cardPaquetes;
        private System.Windows.Forms.Label lblTotalCompletados;
        private System.Windows.Forms.Label lblTotalCancelados;
        private System.Windows.Forms.Label lblTotalPaquetes;
        private System.Windows.Forms.Label lblCapCompletados;
        private System.Windows.Forms.Label lblCapCancelados;
        private System.Windows.Forms.Label lblCapPaquetes;

        private System.Windows.Forms.Panel panelInfoTurno;
        private System.Windows.Forms.Panel panelHistorialAdmin;
        private System.Windows.Forms.DataGridView dgvHistorialTurnos;
        private System.Windows.Forms.Label lblHistorialTitulo;
        private System.Windows.Forms.ComboBox cmbFiltroOperadorHist;
        private System.Windows.Forms.Label lblFiltroOpHist;
        private System.Windows.Forms.Label lblFiltroFechaDesdeHist;
        private System.Windows.Forms.DateTimePicker dtpHistDesde;
        private System.Windows.Forms.Label lblFiltroFechaHastaHist;
        private System.Windows.Forms.DateTimePicker dtpHistHasta;
        private System.Windows.Forms.Button btnFiltrarHistorial;
        private System.Windows.Forms.Button btnExportarHistorial;
        private System.Windows.Forms.Label lblInfoTurno;
        private System.Windows.Forms.DataGridView dgvViajes;
        private System.Windows.Forms.Label lblAlertaPendientes;
        private System.Windows.Forms.Label lblGridTitulo;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnCerrarTurno;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            var headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            var cellStyle = new System.Windows.Forms.DataGridViewCellStyle();

            panelEncabezado = new System.Windows.Forms.Panel();
            panelTarjetas = new System.Windows.Forms.Panel();
            panelAcciones = new System.Windows.Forms.Panel();
            panelGrid = new System.Windows.Forms.Panel();
            panelPendientes = new System.Windows.Forms.Panel();
            panelInfoTurno = new System.Windows.Forms.Panel();
            panelHistorialAdmin = new System.Windows.Forms.Panel();
            dgvHistorialTurnos = new System.Windows.Forms.DataGridView();
            lblHistorialTitulo = new System.Windows.Forms.Label();
            cmbFiltroOperadorHist = new System.Windows.Forms.ComboBox();
            lblFiltroOpHist = new System.Windows.Forms.Label();
            lblFiltroFechaDesdeHist = new System.Windows.Forms.Label();
            dtpHistDesde = new System.Windows.Forms.DateTimePicker();
            lblFiltroFechaHastaHist = new System.Windows.Forms.Label();
            dtpHistHasta = new System.Windows.Forms.DateTimePicker();
            btnFiltrarHistorial = new System.Windows.Forms.Button();
            btnExportarHistorial = new System.Windows.Forms.Button();

            lblTituloPrincipal = new System.Windows.Forms.Label();
            lblFechaTurno = new System.Windows.Forms.Label();
            lblAlertaPendientes = new System.Windows.Forms.Label();
            lblGridTitulo = new System.Windows.Forms.Label();

            cardViajes = new System.Windows.Forms.Panel();
            cardPasajeros = new System.Windows.Forms.Panel();
            cardIngresos = new System.Windows.Forms.Panel();
            cardPendientes = new System.Windows.Forms.Panel();

            lblTotalViajes = new System.Windows.Forms.Label();
            lblTotalPasajeros = new System.Windows.Forms.Label();
            lblTotalIngresos = new System.Windows.Forms.Label();
            lblPendientes = new System.Windows.Forms.Label();
            lblCapViajes = new System.Windows.Forms.Label();
            lblCapPasajeros = new System.Windows.Forms.Label();
            lblCapIngresos = new System.Windows.Forms.Label();
            lblCapPendientes = new System.Windows.Forms.Label();

            cardCompletados = new System.Windows.Forms.Panel();
            cardCancelados = new System.Windows.Forms.Panel();
            cardPaquetes = new System.Windows.Forms.Panel();
            lblTotalCompletados = new System.Windows.Forms.Label();
            lblTotalCancelados = new System.Windows.Forms.Label();
            lblTotalPaquetes = new System.Windows.Forms.Label();
            lblCapCompletados = new System.Windows.Forms.Label();
            lblCapCancelados = new System.Windows.Forms.Label();
            lblCapPaquetes = new System.Windows.Forms.Label();

            btnActualizar = new System.Windows.Forms.Button();
            btnCerrarTurno = new System.Windows.Forms.Button();
            dgvViajes = new System.Windows.Forms.DataGridView();

            lblInfoTurno = new System.Windows.Forms.Label();

            panelEncabezado.SuspendLayout();
            panelTarjetas.SuspendLayout();
            panelAcciones.SuspendLayout();
            panelGrid.SuspendLayout();
            panelPendientes.SuspendLayout();
            panelInfoTurno.SuspendLayout();
            panelHistorialAdmin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvViajes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHistorialTurnos).BeginInit();
            SuspendLayout();

            // panelInfoTurno
            panelInfoTurno.BackColor = System.Drawing.Color.FromArgb(240, 248, 255);
            panelInfoTurno.Controls.Add(lblInfoTurno);
            panelInfoTurno.Dock = System.Windows.Forms.DockStyle.Top;
            panelInfoTurno.Height = 35;
            panelInfoTurno.Padding = new System.Windows.Forms.Padding(15, 0, 15, 0);

            lblInfoTurno.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblInfoTurno.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            lblInfoTurno.Dock = System.Windows.Forms.DockStyle.Fill;
            lblInfoTurno.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblInfoTurno.Text = "Operador: —  |  Inicio: --:--  |  Cierre: --:--  |  Horas: --";

            // panelEncabezado
            panelEncabezado.BackColor = System.Drawing.Color.FromArgb(80, 10, 25);
            panelEncabezado.Controls.Add(lblFechaTurno);
            panelEncabezado.Controls.Add(lblTituloPrincipal);
            panelEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            panelEncabezado.Height = 50;
            panelEncabezado.Padding = new System.Windows.Forms.Padding(20, 0, 20, 0);

            lblTituloPrincipal.Font = new System.Drawing.Font("Segoe UI Black", 14F, System.Drawing.FontStyle.Bold);
            lblTituloPrincipal.ForeColor = System.Drawing.Color.White;
            lblTituloPrincipal.Location = new System.Drawing.Point(20, 5);
            lblTituloPrincipal.Size = new System.Drawing.Size(400, 22);
            lblTituloPrincipal.Text = "CIERRE DE TURNO";

            lblFechaTurno.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblFechaTurno.ForeColor = System.Drawing.Color.FromArgb(255, 180, 180);
            lblFechaTurno.Location = new System.Drawing.Point(20, 28);
            lblFechaTurno.Size = new System.Drawing.Size(500, 18);
            lblFechaTurno.Text = "Turno del: --";

            // panelTarjetas
            panelTarjetas.BackColor = System.Drawing.Color.FromArgb(255, 248, 248);
            panelTarjetas.Dock = System.Windows.Forms.DockStyle.Top;
            panelTarjetas.Height = 150;
            panelTarjetas.Padding = new System.Windows.Forms.Padding(10, 8, 10, 6);

            cardViajes.BackColor = System.Drawing.Color.White;
            cardViajes.Size = new System.Drawing.Size(185, 75);
            cardViajes.Location = new System.Drawing.Point(10, 8);
            cardViajes.Controls.Add(lblCapViajes);
            cardViajes.Controls.Add(lblTotalViajes);

            lblCapViajes.Text = "VIAJES HOY";
            lblCapViajes.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            lblCapViajes.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblCapViajes.Location = new System.Drawing.Point(8, 8);
            lblCapViajes.Size = new System.Drawing.Size(168, 14);

            lblTotalViajes.Text = "0";
            lblTotalViajes.Font = new System.Drawing.Font("Segoe UI Black", 24F, System.Drawing.FontStyle.Bold);
            lblTotalViajes.ForeColor = System.Drawing.Color.FromArgb(80, 10, 25);
            lblTotalViajes.Location = new System.Drawing.Point(8, 24);
            lblTotalViajes.Size = new System.Drawing.Size(168, 38);

            cardPasajeros.BackColor = System.Drawing.Color.White;
            cardPasajeros.Size = new System.Drawing.Size(185, 75);
            cardPasajeros.Location = new System.Drawing.Point(203, 8);
            cardPasajeros.Controls.Add(lblCapPasajeros);
            cardPasajeros.Controls.Add(lblTotalPasajeros);

            lblCapPasajeros.Text = "PASAJEROS TOTALES";
            lblCapPasajeros.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            lblCapPasajeros.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblCapPasajeros.Location = new System.Drawing.Point(8, 8);
            lblCapPasajeros.Size = new System.Drawing.Size(168, 14);

            lblTotalPasajeros.Text = "0";
            lblTotalPasajeros.Font = new System.Drawing.Font("Segoe UI Black", 24F, System.Drawing.FontStyle.Bold);
            lblTotalPasajeros.ForeColor = System.Drawing.Color.FromArgb(80, 10, 25);
            lblTotalPasajeros.Location = new System.Drawing.Point(8, 24);
            lblTotalPasajeros.Size = new System.Drawing.Size(168, 38);

            cardIngresos.BackColor = System.Drawing.Color.White;
            cardIngresos.Size = new System.Drawing.Size(200, 75);
            cardIngresos.Location = new System.Drawing.Point(396, 8);
            cardIngresos.Controls.Add(lblCapIngresos);
            cardIngresos.Controls.Add(lblTotalIngresos);

            lblCapIngresos.Text = "INGRESOS DEL TURNO";
            lblCapIngresos.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            lblCapIngresos.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblCapIngresos.Location = new System.Drawing.Point(8, 8);
            lblCapIngresos.Size = new System.Drawing.Size(184, 14);

            lblTotalIngresos.Text = "$0.00";
            lblTotalIngresos.Font = new System.Drawing.Font("Segoe UI Black", 18F, System.Drawing.FontStyle.Bold);
            lblTotalIngresos.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            lblTotalIngresos.Location = new System.Drawing.Point(8, 24);
            lblTotalIngresos.Size = new System.Drawing.Size(184, 34);

            cardPendientes.BackColor = System.Drawing.Color.White;
            cardPendientes.Size = new System.Drawing.Size(170, 75);
            cardPendientes.Location = new System.Drawing.Point(604, 8);
            cardPendientes.Controls.Add(lblCapPendientes);
            cardPendientes.Controls.Add(lblPendientes);

            lblCapPendientes.Text = "PENDIENTES";
            lblCapPendientes.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            lblCapPendientes.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblCapPendientes.Location = new System.Drawing.Point(8, 8);
            lblCapPendientes.Size = new System.Drawing.Size(154, 14);

            lblPendientes.Text = "0";
            lblPendientes.Font = new System.Drawing.Font("Segoe UI Black", 24F, System.Drawing.FontStyle.Bold);
            lblPendientes.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            lblPendientes.Location = new System.Drawing.Point(8, 24);
            lblPendientes.Size = new System.Drawing.Size(154, 38);

            panelTarjetas.Controls.AddRange(new System.Windows.Forms.Control[]
            { cardViajes, cardPasajeros, cardIngresos, cardPendientes,
              cardCompletados, cardCancelados, cardPaquetes });
            //
            // cardCompletados
            //
            cardCompletados.BackColor = System.Drawing.Color.White;
            cardCompletados.Size = new System.Drawing.Size(185, 58);
            cardCompletados.Location = new System.Drawing.Point(10, 83);
            cardCompletados.Controls.Add(lblCapCompletados);
            cardCompletados.Controls.Add(lblTotalCompletados);

            lblCapCompletados.Text = "COMPLETADOS";
            lblCapCompletados.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            lblCapCompletados.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblCapCompletados.Location = new System.Drawing.Point(8, 6);
            lblCapCompletados.Size = new System.Drawing.Size(168, 14);

            lblTotalCompletados.Text = "0";
            lblTotalCompletados.Font = new System.Drawing.Font("Segoe UI Black", 20F, System.Drawing.FontStyle.Bold);
            lblTotalCompletados.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129);
            lblTotalCompletados.Location = new System.Drawing.Point(8, 22);
            lblTotalCompletados.Size = new System.Drawing.Size(168, 30);
            //
            // cardCancelados
            //
            cardCancelados.BackColor = System.Drawing.Color.White;
            cardCancelados.Size = new System.Drawing.Size(185, 58);
            cardCancelados.Location = new System.Drawing.Point(203, 83);
            cardCancelados.Controls.Add(lblCapCancelados);
            cardCancelados.Controls.Add(lblTotalCancelados);

            lblCapCancelados.Text = "CANCELADOS";
            lblCapCancelados.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            lblCapCancelados.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblCapCancelados.Location = new System.Drawing.Point(8, 6);
            lblCapCancelados.Size = new System.Drawing.Size(168, 14);

            lblTotalCancelados.Text = "0";
            lblTotalCancelados.Font = new System.Drawing.Font("Segoe UI Black", 20F, System.Drawing.FontStyle.Bold);
            lblTotalCancelados.ForeColor = System.Drawing.Color.FromArgb(239, 68, 68);
            lblTotalCancelados.Location = new System.Drawing.Point(8, 22);
            lblTotalCancelados.Size = new System.Drawing.Size(168, 30);
            //
            // cardPaquetes
            //
            cardPaquetes.BackColor = System.Drawing.Color.White;
            cardPaquetes.Size = new System.Drawing.Size(200, 58);
            cardPaquetes.Location = new System.Drawing.Point(396, 83);
            cardPaquetes.Controls.Add(lblCapPaquetes);
            cardPaquetes.Controls.Add(lblTotalPaquetes);

            lblCapPaquetes.Text = "PAQUETES REG / ENT";
            lblCapPaquetes.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            lblCapPaquetes.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblCapPaquetes.Location = new System.Drawing.Point(8, 6);
            lblCapPaquetes.Size = new System.Drawing.Size(184, 14);

            lblTotalPaquetes.Text = "0 / 0";
            lblTotalPaquetes.Font = new System.Drawing.Font("Segoe UI Black", 14F, System.Drawing.FontStyle.Bold);
            lblTotalPaquetes.ForeColor = System.Drawing.Color.FromArgb(59, 130, 246);
            lblTotalPaquetes.Location = new System.Drawing.Point(8, 22);
            lblTotalPaquetes.Size = new System.Drawing.Size(184, 28);

            // panelPendientes
            panelPendientes.BackColor = System.Drawing.Color.FromArgb(254, 249, 195);
            panelPendientes.Dock = System.Windows.Forms.DockStyle.Top;
            panelPendientes.Height = 30;
            panelPendientes.Controls.Add(lblAlertaPendientes);

            lblAlertaPendientes.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            lblAlertaPendientes.ForeColor = System.Drawing.Color.FromArgb(133, 77, 14);
            lblAlertaPendientes.Location = new System.Drawing.Point(12, 5);
            lblAlertaPendientes.Size = new System.Drawing.Size(850, 20);
            lblAlertaPendientes.Text = "";
            lblAlertaPendientes.Visible = false;

            // panelHistorialAdmin
            panelHistorialAdmin.BackColor = System.Drawing.Color.White;
            panelHistorialAdmin.Dock = System.Windows.Forms.DockStyle.Fill;
            panelHistorialAdmin.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            panelHistorialAdmin.Visible = false;

            lblHistorialTitulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblHistorialTitulo.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblHistorialTitulo.Location = new System.Drawing.Point(10, 4);
            lblHistorialTitulo.Size = new System.Drawing.Size(300, 20);
            lblHistorialTitulo.Text = "HISTORIAL DE TURNOS";

            lblFiltroOpHist.Text = "Operador";
            lblFiltroOpHist.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblFiltroOpHist.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblFiltroOpHist.Location = new System.Drawing.Point(10, 28);
            lblFiltroOpHist.Size = new System.Drawing.Size(120, 16);
            lblFiltroOpHist.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            cmbFiltroOperadorHist.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbFiltroOperadorHist.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cmbFiltroOperadorHist.Font = new System.Drawing.Font("Segoe UI", 9F);
            cmbFiltroOperadorHist.Location = new System.Drawing.Point(10, 46);
            cmbFiltroOperadorHist.Size = new System.Drawing.Size(160, 23);

            lblFiltroFechaDesdeHist.Text = "Desde";
            lblFiltroFechaDesdeHist.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblFiltroFechaDesdeHist.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblFiltroFechaDesdeHist.Location = new System.Drawing.Point(180, 28);
            lblFiltroFechaDesdeHist.Size = new System.Drawing.Size(100, 16);

            dtpHistDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpHistDesde.Font = new System.Drawing.Font("Segoe UI", 9F);
            dtpHistDesde.Location = new System.Drawing.Point(180, 46);
            dtpHistDesde.Size = new System.Drawing.Size(110, 23);

            lblFiltroFechaHastaHist.Text = "Hasta";
            lblFiltroFechaHastaHist.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblFiltroFechaHastaHist.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblFiltroFechaHastaHist.Location = new System.Drawing.Point(300, 28);
            lblFiltroFechaHastaHist.Size = new System.Drawing.Size(100, 16);

            dtpHistHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpHistHasta.Font = new System.Drawing.Font("Segoe UI", 9F);
            dtpHistHasta.Location = new System.Drawing.Point(300, 46);
            dtpHistHasta.Size = new System.Drawing.Size(110, 23);
            dtpHistHasta.Value = DateTime.Today;

            btnFiltrarHistorial.BackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            btnFiltrarHistorial.Cursor = System.Windows.Forms.Cursors.Hand;
            btnFiltrarHistorial.FlatAppearance.BorderSize = 0;
            btnFiltrarHistorial.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnFiltrarHistorial.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            btnFiltrarHistorial.ForeColor = System.Drawing.Color.White;
            btnFiltrarHistorial.Location = new System.Drawing.Point(420, 44);
            btnFiltrarHistorial.Size = new System.Drawing.Size(90, 28);
            btnFiltrarHistorial.Text = "FILTRAR";
            btnFiltrarHistorial.UseVisualStyleBackColor = false;

            btnExportarHistorial.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
            btnExportarHistorial.Cursor = System.Windows.Forms.Cursors.Hand;
            btnExportarHistorial.FlatAppearance.BorderSize = 0;
            btnExportarHistorial.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnExportarHistorial.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            btnExportarHistorial.ForeColor = System.Drawing.Color.White;
            btnExportarHistorial.Location = new System.Drawing.Point(520, 44);
            btnExportarHistorial.Size = new System.Drawing.Size(120, 28);
            btnExportarHistorial.Text = "EXPORTAR PDF";
            btnExportarHistorial.UseVisualStyleBackColor = false;

            dgvHistorialTurnos.AllowUserToAddRows = false;
            dgvHistorialTurnos.AllowUserToDeleteRows = false;
            dgvHistorialTurnos.BackgroundColor = System.Drawing.Color.White;
            dgvHistorialTurnos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvHistorialTurnos.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvHistorialTurnos.ColumnHeadersHeight = 32;
            dgvHistorialTurnos.EnableHeadersVisualStyles = false;
            dgvHistorialTurnos.Location = new System.Drawing.Point(10, 80);
            dgvHistorialTurnos.MultiSelect = false;
            dgvHistorialTurnos.ReadOnly = true;
            dgvHistorialTurnos.RowHeadersVisible = false;
            dgvHistorialTurnos.RowTemplate.Height = 28;
            dgvHistorialTurnos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvHistorialTurnos.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom
                                        | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvHistorialTurnos.Size = new System.Drawing.Size(870, 450);

            var hHeader = new System.Windows.Forms.DataGridViewCellStyle();
            hHeader.BackColor = System.Drawing.Color.FromArgb(80, 10, 25);
            hHeader.ForeColor = System.Drawing.Color.White;
            hHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            dgvHistorialTurnos.ColumnHeadersDefaultCellStyle = hHeader;

            var hCell = new System.Windows.Forms.DataGridViewCellStyle();
            hCell.Font = new System.Drawing.Font("Segoe UI", 9F);
            hCell.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            hCell.SelectionBackColor = System.Drawing.Color.FromArgb(130, 10, 35);
            hCell.SelectionForeColor = System.Drawing.Color.White;
            dgvHistorialTurnos.DefaultCellStyle = hCell;

            dgvHistorialTurnos.Columns.Add("colOpNombre", "Operador");
            dgvHistorialTurnos.Columns.Add("colInicio", "Inicio");
            dgvHistorialTurnos.Columns.Add("colFin", "Fin");
            dgvHistorialTurnos.Columns.Add("colDuracion", "Duracion");
            dgvHistorialTurnos.Columns.Add("colEstadoTurno", "Estado");
            dgvHistorialTurnos.Columns.Add("colUnidades", "Unidades");
            dgvHistorialTurnos.Columns.Add("colIngresos", "Ingresos $");
            dgvHistorialTurnos.Columns.Add("colViajes", "Viajes");
            dgvHistorialTurnos.Columns.Add("colPasajeros", "Pasaj.");
            dgvHistorialTurnos.Columns.Add("colPaquetes", "Paq.");

            dgvHistorialTurnos.Columns["colOpNombre"].Width = 140;
            dgvHistorialTurnos.Columns["colInicio"].Width = 120;
            dgvHistorialTurnos.Columns["colFin"].Width = 120;
            dgvHistorialTurnos.Columns["colDuracion"].Width = 70;
            dgvHistorialTurnos.Columns["colEstadoTurno"].Width = 70;
            dgvHistorialTurnos.Columns["colUnidades"].Width = 70;
            dgvHistorialTurnos.Columns["colIngresos"].Width = 90;
            dgvHistorialTurnos.Columns["colViajes"].Width = 50;
            dgvHistorialTurnos.Columns["colPasajeros"].Width = 50;
            dgvHistorialTurnos.Columns["colPaquetes"].AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;

            panelHistorialAdmin.Controls.Add(lblHistorialTitulo);
            panelHistorialAdmin.Controls.Add(lblFiltroOpHist);
            panelHistorialAdmin.Controls.Add(cmbFiltroOperadorHist);
            panelHistorialAdmin.Controls.Add(lblFiltroFechaDesdeHist);
            panelHistorialAdmin.Controls.Add(dtpHistDesde);
            panelHistorialAdmin.Controls.Add(lblFiltroFechaHastaHist);
            panelHistorialAdmin.Controls.Add(dtpHistHasta);
            panelHistorialAdmin.Controls.Add(btnFiltrarHistorial);
            panelHistorialAdmin.Controls.Add(btnExportarHistorial);
            panelHistorialAdmin.Controls.Add(dgvHistorialTurnos);

            // panelGrid
            panelGrid.BackColor = System.Drawing.Color.White;
            panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            panelGrid.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            panelGrid.Controls.Add(dgvViajes);
            panelGrid.Controls.Add(lblGridTitulo);

            lblGridTitulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblGridTitulo.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblGridTitulo.Location = new System.Drawing.Point(10, 4);
            lblGridTitulo.Size = new System.Drawing.Size(300, 20);
            lblGridTitulo.Text = "Detalle de Viajes del Turno";

            headerStyle.BackColor = System.Drawing.Color.FromArgb(80, 10, 25);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);

            cellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(130, 10, 35);
            cellStyle.SelectionForeColor = System.Drawing.Color.White;

            dgvViajes.AllowUserToAddRows = false;
            dgvViajes.AllowUserToDeleteRows = false;
            dgvViajes.BackgroundColor = System.Drawing.Color.White;
            dgvViajes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvViajes.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvViajes.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvViajes.ColumnHeadersHeight = 32;
            dgvViajes.DefaultCellStyle = cellStyle;
            dgvViajes.EnableHeadersVisualStyles = false;
            dgvViajes.Location = new System.Drawing.Point(10, 26);
            dgvViajes.MultiSelect = false;
            dgvViajes.ReadOnly = true;
            dgvViajes.RowHeadersVisible = false;
            dgvViajes.RowTemplate.Height = 28;
            dgvViajes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvViajes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom
                              | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvViajes.Size = new System.Drawing.Size(870, 200);

            // panelAcciones
            panelAcciones.BackColor = System.Drawing.Color.White;
            panelAcciones.Dock = System.Windows.Forms.DockStyle.Bottom;
            panelAcciones.Height = 55;
            panelAcciones.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            panelAcciones.Controls.Add(btnCerrarTurno);
            panelAcciones.Controls.Add(btnActualizar);

            btnCerrarTurno.BackColor = System.Drawing.Color.FromArgb(130, 10, 35);
            btnCerrarTurno.Cursor = System.Windows.Forms.Cursors.Hand;
            btnCerrarTurno.FlatAppearance.BorderSize = 0;
            btnCerrarTurno.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCerrarTurno.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnCerrarTurno.ForeColor = System.Drawing.Color.White;
            btnCerrarTurno.Size = new System.Drawing.Size(380, 38);
            btnCerrarTurno.Location = new System.Drawing.Point(400, 8);
            btnCerrarTurno.Text = "CERRAR TURNO";
            btnCerrarTurno.UseVisualStyleBackColor = false;

            btnActualizar.BackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            btnActualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnActualizar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnActualizar.ForeColor = System.Drawing.Color.White;
            btnActualizar.Size = new System.Drawing.Size(160, 38);
            btnActualizar.Location = new System.Drawing.Point(10, 8);
            btnActualizar.Text = "ACTUALIZAR";
            btnActualizar.UseVisualStyleBackColor = false;

            // ControlCierreTurno
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(255, 248, 248);
            Controls.Add(panelHistorialAdmin);
            Controls.Add(panelGrid);
            Controls.Add(panelPendientes);
            Controls.Add(panelTarjetas);
            Controls.Add(panelEncabezado);
            Controls.Add(panelInfoTurno);
            Controls.Add(panelAcciones);
            Name = "ControlCierreTurno";
            Size = new System.Drawing.Size(900, 600);

            panelEncabezado.ResumeLayout(false);
            panelTarjetas.ResumeLayout(false);
            panelAcciones.ResumeLayout(false);
            panelGrid.ResumeLayout(false);
            panelPendientes.ResumeLayout(false);
            panelInfoTurno.ResumeLayout(false);
            panelHistorialAdmin.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvViajes).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvHistorialTurnos).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}
