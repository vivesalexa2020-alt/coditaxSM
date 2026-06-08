namespace TaxisSMG.Vistas
{
    partial class ControlDashboard
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelInicio;
        private System.Windows.Forms.Label lblBienvenida;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Panel panelTurno;
        private System.Windows.Forms.Label lblEstadoTurno;
        private System.Windows.Forms.Button btnIniciarTurno;
        private System.Windows.Forms.TableLayoutPanel tableLayoutCards;

        private System.Windows.Forms.Panel cardIngresos;
        private System.Windows.Forms.Label lblIconoIngresos;
        private System.Windows.Forms.Label lblNumeroIngresos;
        private System.Windows.Forms.Label lblTituloIngresos;

        private System.Windows.Forms.Panel cardViajes;
        private System.Windows.Forms.Label lblIconoViajes;
        private System.Windows.Forms.Label lblNumeroViajes;
        private System.Windows.Forms.Label lblTituloViajes;

        private System.Windows.Forms.Panel cardChoferes;
        private System.Windows.Forms.Label lblIconoChoferes;
        private System.Windows.Forms.Label lblNumeroChoferes;
        private System.Windows.Forms.Label lblTituloChoferes;

        private System.Windows.Forms.Panel cardProgramados;
        private System.Windows.Forms.Label lblIconoProgramados;
        private System.Windows.Forms.Label lblNumeroProgramados;
        private System.Windows.Forms.Label lblTituloProgramados;

        private System.Windows.Forms.Panel cardEnCurso;
        private System.Windows.Forms.Label lblIconoEnCurso;
        private System.Windows.Forms.Label lblNumeroEnCurso;
        private System.Windows.Forms.Label lblTituloEnCurso;

        private System.Windows.Forms.Panel panelGrafica;
        private System.Windows.Forms.Label lblTituloGrafica;
        private System.Windows.Forms.PictureBox picGrafica;

        private System.Windows.Forms.Panel panelAlertas;
        private System.Windows.Forms.Label lblTituloAlertas;
        private System.Windows.Forms.FlowLayoutPanel flowAlertas;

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
            panelInicio = new Panel();
            lblBienvenida = new Label();
            lblSubtitulo = new Label();
            panelTurno = new Panel();
            lblEstadoTurno = new Label();
            btnIniciarTurno = new Button();
            tableLayoutCards = new TableLayoutPanel();
            cardIngresos = new Panel();
            lblIconoIngresos = new Label();
            lblNumeroIngresos = new Label();
            lblTituloIngresos = new Label();
            cardViajes = new Panel();
            lblIconoViajes = new Label();
            lblNumeroViajes = new Label();
            lblTituloViajes = new Label();
            cardChoferes = new Panel();
            lblIconoChoferes = new Label();
            lblNumeroChoferes = new Label();
            lblTituloChoferes = new Label();
            cardProgramados = new Panel();
            lblIconoProgramados = new Label();
            lblNumeroProgramados = new Label();
            lblTituloProgramados = new Label();
            cardEnCurso = new Panel();
            lblIconoEnCurso = new Label();
            lblNumeroEnCurso = new Label();
            lblTituloEnCurso = new Label();
            panelGrafica = new Panel();
            lblTituloGrafica = new Label();
            picGrafica = new PictureBox();
            panelAlertas = new Panel();
            lblTituloAlertas = new Label();
            flowAlertas = new FlowLayoutPanel();
            panelTurno.SuspendLayout();
            panelInicio.SuspendLayout();
            tableLayoutCards.SuspendLayout();
            cardIngresos.SuspendLayout();
            cardViajes.SuspendLayout();
            cardChoferes.SuspendLayout();
            panelGrafica.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picGrafica).BeginInit();
            panelAlertas.SuspendLayout();
            cardProgramados.SuspendLayout();
            cardEnCurso.SuspendLayout();
            SuspendLayout();
            //
            // panelInicio
            //
            panelInicio.AutoScroll = true;
            panelInicio.BackColor = Color.FromArgb(248, 250, 252);
            panelInicio.Controls.Add(lblBienvenida);
            panelInicio.Controls.Add(lblSubtitulo);
            panelInicio.Controls.Add(panelTurno);
            panelInicio.Controls.Add(tableLayoutCards);
            panelInicio.Controls.Add(panelGrafica);
            panelInicio.Controls.Add(panelAlertas);
            panelInicio.Dock = DockStyle.Fill;
            panelInicio.Location = new Point(0, 0);
            panelInicio.Name = "panelInicio";
            panelInicio.Size = new Size(1029, 800);
            panelInicio.TabIndex = 0;
            //
            // lblBienvenida
            //
            lblBienvenida.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblBienvenida.ForeColor = Color.FromArgb(15, 23, 42);
            lblBienvenida.Location = new Point(29, 30);
            lblBienvenida.Name = "lblBienvenida";
            lblBienvenida.Size = new Size(571, 40);
            lblBienvenida.TabIndex = 0;
            lblBienvenida.Text = "Panel de Control";
            //
            // lblSubtitulo
            //
            lblSubtitulo.Font = new Font("Segoe UI", 11F);
            lblSubtitulo.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitulo.Location = new Point(29, 75);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(800, 25);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Resumen del día";
            //
            // panelTurno
            //
            panelTurno.BackColor = Color.FromArgb(255, 247, 237);
            panelTurno.BorderStyle = BorderStyle.FixedSingle;
            panelTurno.Controls.Add(lblEstadoTurno);
            panelTurno.Controls.Add(btnIniciarTurno);
            panelTurno.Location = new Point(29, 105);
            panelTurno.Name = "panelTurno";
            panelTurno.Size = new Size(971, 50);
            panelTurno.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelTurno.TabIndex = 5;
            panelTurno.Visible = false;
            //
            // lblEstadoTurno
            //
            lblEstadoTurno.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblEstadoTurno.ForeColor = Color.FromArgb(180, 83, 9);
            lblEstadoTurno.Location = new Point(16, 13);
            lblEstadoTurno.Name = "lblEstadoTurno";
            lblEstadoTurno.Size = new Size(650, 24);
            lblEstadoTurno.TabIndex = 0;
            lblEstadoTurno.Text = "Estado del turno";
            lblEstadoTurno.TextAlign = ContentAlignment.MiddleLeft;
            //
            // btnIniciarTurno
            //
            btnIniciarTurno.BackColor = Color.FromArgb(130, 10, 35);
            btnIniciarTurno.Cursor = Cursors.Hand;
            btnIniciarTurno.FlatStyle = FlatStyle.Flat;
            btnIniciarTurno.FlatAppearance.BorderSize = 0;
            btnIniciarTurno.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnIniciarTurno.ForeColor = Color.White;
            btnIniciarTurno.Location = new Point(750, 8);
            btnIniciarTurno.Name = "btnIniciarTurno";
            btnIniciarTurno.Size = new Size(200, 34);
            btnIniciarTurno.TabIndex = 1;
            btnIniciarTurno.Text = "INICIAR TURNO";
            btnIniciarTurno.UseVisualStyleBackColor = false;
            //
            // tableLayoutCards
            //
            tableLayoutCards.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutCards.ColumnCount = 3;
            tableLayoutCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tableLayoutCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tableLayoutCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            tableLayoutCards.Controls.Add(cardIngresos, 0, 0);
            tableLayoutCards.Controls.Add(cardViajes, 1, 0);
            tableLayoutCards.Controls.Add(cardChoferes, 2, 0);
            tableLayoutCards.Controls.Add(cardProgramados, 0, 1);
            tableLayoutCards.Controls.Add(cardEnCurso, 1, 1);
            tableLayoutCards.Location = new Point(29, 175);
            tableLayoutCards.Margin = new Padding(3, 4, 3, 4);
            tableLayoutCards.Name = "tableLayoutCards";
            tableLayoutCards.RowCount = 2;
            tableLayoutCards.RowStyles.Add(new RowStyle(SizeType.Absolute, 135F));
            tableLayoutCards.RowStyles.Add(new RowStyle(SizeType.Absolute, 135F));
            tableLayoutCards.Size = new Size(971, 272);
            tableLayoutCards.TabIndex = 2;
            //
            // cardIngresos
            //
            cardIngresos.BackColor = Color.FromArgb(236, 253, 245);
            cardIngresos.Controls.Add(lblIconoIngresos);
            cardIngresos.Controls.Add(lblNumeroIngresos);
            cardIngresos.Controls.Add(lblTituloIngresos);
            cardIngresos.Dock = DockStyle.Fill;
            cardIngresos.Location = new Point(9, 5);
            cardIngresos.Margin = new Padding(9, 5, 9, 5);
            cardIngresos.Name = "cardIngresos";
            cardIngresos.Size = new Size(305, 125);
            cardIngresos.TabIndex = 0;
            //
            // lblIconoIngresos
            //
            lblIconoIngresos.Font = new Font("Segoe UI", 22F);
            lblIconoIngresos.Location = new Point(12, 12);
            lblIconoIngresos.Name = "lblIconoIngresos";
            lblIconoIngresos.Size = new Size(50, 44);
            lblIconoIngresos.TabIndex = 0;
            lblIconoIngresos.Text = "💰";
            lblIconoIngresos.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblNumeroIngresos
            //
            lblNumeroIngresos.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblNumeroIngresos.ForeColor = Color.FromArgb(16, 185, 129);
            lblNumeroIngresos.Location = new Point(70, 10);
            lblNumeroIngresos.Name = "lblNumeroIngresos";
            lblNumeroIngresos.Size = new Size(220, 44);
            lblNumeroIngresos.TabIndex = 1;
            lblNumeroIngresos.Text = "$0.00";
            lblNumeroIngresos.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblTituloIngresos
            //
            lblTituloIngresos.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTituloIngresos.ForeColor = Color.FromArgb(71, 85, 105);
            lblTituloIngresos.Location = new Point(12, 70);
            lblTituloIngresos.Name = "lblTituloIngresos";
            lblTituloIngresos.Size = new Size(280, 35);
            lblTituloIngresos.TabIndex = 2;
            lblTituloIngresos.Text = "Total Ingresos del Día";
            lblTituloIngresos.TextAlign = ContentAlignment.MiddleLeft;
            //
            // cardViajes
            //
            cardViajes.BackColor = Color.FromArgb(239, 246, 255);
            cardViajes.Controls.Add(lblIconoViajes);
            cardViajes.Controls.Add(lblNumeroViajes);
            cardViajes.Controls.Add(lblTituloViajes);
            cardViajes.Dock = DockStyle.Fill;
            cardViajes.Location = new Point(332, 5);
            cardViajes.Margin = new Padding(9, 5, 9, 5);
            cardViajes.Name = "cardViajes";
            cardViajes.Size = new Size(305, 125);
            cardViajes.TabIndex = 1;
            //
            // lblIconoViajes
            //
            lblIconoViajes.Font = new Font("Segoe UI", 22F);
            lblIconoViajes.Location = new Point(12, 12);
            lblIconoViajes.Name = "lblIconoViajes";
            lblIconoViajes.Size = new Size(50, 44);
            lblIconoViajes.TabIndex = 0;
            lblIconoViajes.Text = "🚗";
            lblIconoViajes.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblNumeroViajes
            //
            lblNumeroViajes.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblNumeroViajes.ForeColor = Color.FromArgb(59, 130, 246);
            lblNumeroViajes.Location = new Point(70, 10);
            lblNumeroViajes.Name = "lblNumeroViajes";
            lblNumeroViajes.Size = new Size(220, 44);
            lblNumeroViajes.TabIndex = 1;
            lblNumeroViajes.Text = "0";
            lblNumeroViajes.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblTituloViajes
            //
            lblTituloViajes.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTituloViajes.ForeColor = Color.FromArgb(71, 85, 105);
            lblTituloViajes.Location = new Point(12, 70);
            lblTituloViajes.Name = "lblTituloViajes";
            lblTituloViajes.Size = new Size(280, 35);
            lblTituloViajes.TabIndex = 2;
            lblTituloViajes.Text = "Viajes Completados Hoy";
            lblTituloViajes.TextAlign = ContentAlignment.MiddleLeft;
            //
            // cardChoferes
            //
            cardChoferes.BackColor = Color.FromArgb(255, 247, 237);
            cardChoferes.Controls.Add(lblIconoChoferes);
            cardChoferes.Controls.Add(lblNumeroChoferes);
            cardChoferes.Controls.Add(lblTituloChoferes);
            cardChoferes.Dock = DockStyle.Fill;
            cardChoferes.Location = new Point(655, 5);
            cardChoferes.Margin = new Padding(9, 5, 9, 5);
            cardChoferes.Name = "cardChoferes";
            cardChoferes.Size = new Size(307, 125);
            cardChoferes.TabIndex = 2;
            //
            // lblIconoChoferes
            //
            lblIconoChoferes.Font = new Font("Segoe UI", 22F);
            lblIconoChoferes.Location = new Point(12, 12);
            lblIconoChoferes.Name = "lblIconoChoferes";
            lblIconoChoferes.Size = new Size(50, 44);
            lblIconoChoferes.TabIndex = 0;
            lblIconoChoferes.Text = "👤";
            lblIconoChoferes.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblNumeroChoferes
            //
            lblNumeroChoferes.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblNumeroChoferes.ForeColor = Color.FromArgb(234, 88, 12);
            lblNumeroChoferes.Location = new Point(70, 10);
            lblNumeroChoferes.Name = "lblNumeroChoferes";
            lblNumeroChoferes.Size = new Size(220, 44);
            lblNumeroChoferes.TabIndex = 1;
            lblNumeroChoferes.Text = "0";
            lblNumeroChoferes.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblTituloChoferes
            //
            lblTituloChoferes.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTituloChoferes.ForeColor = Color.FromArgb(71, 85, 105);
            lblTituloChoferes.Location = new Point(12, 70);
            lblTituloChoferes.Name = "lblTituloChoferes";
            lblTituloChoferes.Size = new Size(280, 35);
            lblTituloChoferes.TabIndex = 2;
            lblTituloChoferes.Text = "Choferes Activos en Turno";
            lblTituloChoferes.TextAlign = ContentAlignment.MiddleLeft;
            //
            // cardProgramados
            //
            cardProgramados.BackColor = Color.FromArgb(254, 243, 199);
            cardProgramados.Controls.Add(lblIconoProgramados);
            cardProgramados.Controls.Add(lblNumeroProgramados);
            cardProgramados.Controls.Add(lblTituloProgramados);
            cardProgramados.Dock = DockStyle.Fill;
            cardProgramados.Location = new Point(9, 140);
            cardProgramados.Margin = new Padding(9, 5, 9, 5);
            cardProgramados.Name = "cardProgramados";
            cardProgramados.Size = new Size(305, 125);
            cardProgramados.TabIndex = 3;
            cardProgramados.Visible = false;
            //
            lblIconoProgramados.Font = new Font("Segoe UI", 22F);
            lblIconoProgramados.Location = new Point(12, 12);
            lblIconoProgramados.Name = "lblIconoProgramados";
            lblIconoProgramados.Size = new Size(50, 44);
            lblIconoProgramados.TabIndex = 0;
            lblIconoProgramados.Text = "📅";
            lblIconoProgramados.TextAlign = ContentAlignment.MiddleCenter;
            //
            lblNumeroProgramados.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblNumeroProgramados.ForeColor = Color.FromArgb(217, 119, 6);
            lblNumeroProgramados.Location = new Point(70, 10);
            lblNumeroProgramados.Name = "lblNumeroProgramados";
            lblNumeroProgramados.Size = new Size(220, 44);
            lblNumeroProgramados.TabIndex = 1;
            lblNumeroProgramados.Text = "0";
            lblNumeroProgramados.TextAlign = ContentAlignment.MiddleLeft;
            //
            lblTituloProgramados.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTituloProgramados.ForeColor = Color.FromArgb(71, 85, 105);
            lblTituloProgramados.Location = new Point(12, 70);
            lblTituloProgramados.Name = "lblTituloProgramados";
            lblTituloProgramados.Size = new Size(280, 35);
            lblTituloProgramados.TabIndex = 2;
            lblTituloProgramados.Text = "Viajes Programados Hoy";
            lblTituloProgramados.TextAlign = ContentAlignment.MiddleLeft;
            //
            // cardEnCurso
            //
            cardEnCurso.BackColor = Color.FromArgb(237, 233, 254);
            cardEnCurso.Controls.Add(lblIconoEnCurso);
            cardEnCurso.Controls.Add(lblNumeroEnCurso);
            cardEnCurso.Controls.Add(lblTituloEnCurso);
            cardEnCurso.Dock = DockStyle.Fill;
            cardEnCurso.Location = new Point(332, 140);
            cardEnCurso.Margin = new Padding(9, 5, 9, 5);
            cardEnCurso.Name = "cardEnCurso";
            cardEnCurso.Size = new Size(305, 125);
            cardEnCurso.TabIndex = 4;
            cardEnCurso.Visible = false;
            //
            lblIconoEnCurso.Font = new Font("Segoe UI", 22F);
            lblIconoEnCurso.Location = new Point(12, 12);
            lblIconoEnCurso.Name = "lblIconoEnCurso";
            lblIconoEnCurso.Size = new Size(50, 44);
            lblIconoEnCurso.TabIndex = 0;
            lblIconoEnCurso.Text = "🚀";
            lblIconoEnCurso.TextAlign = ContentAlignment.MiddleCenter;
            //
            lblNumeroEnCurso.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblNumeroEnCurso.ForeColor = Color.FromArgb(124, 58, 237);
            lblNumeroEnCurso.Location = new Point(70, 10);
            lblNumeroEnCurso.Name = "lblNumeroEnCurso";
            lblNumeroEnCurso.Size = new Size(220, 44);
            lblNumeroEnCurso.TabIndex = 1;
            lblNumeroEnCurso.Text = "0";
            lblNumeroEnCurso.TextAlign = ContentAlignment.MiddleLeft;
            //
            lblTituloEnCurso.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTituloEnCurso.ForeColor = Color.FromArgb(71, 85, 105);
            lblTituloEnCurso.Location = new Point(12, 70);
            lblTituloEnCurso.Name = "lblTituloEnCurso";
            lblTituloEnCurso.Size = new Size(280, 35);
            lblTituloEnCurso.TabIndex = 2;
            lblTituloEnCurso.Text = "Viajes en Curso";
            lblTituloEnCurso.TextAlign = ContentAlignment.MiddleLeft;
            //
            // panelGrafica
            //
            panelGrafica.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelGrafica.BackColor = Color.White;
            panelGrafica.BorderStyle = BorderStyle.FixedSingle;
            panelGrafica.Controls.Add(lblTituloGrafica);
            panelGrafica.Controls.Add(picGrafica);
            panelGrafica.Location = new Point(29, 465);
            panelGrafica.Name = "panelGrafica";
            panelGrafica.Size = new Size(971, 180);
            panelGrafica.TabIndex = 3;
            //
            // lblTituloGrafica
            //
            lblTituloGrafica.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTituloGrafica.ForeColor = Color.FromArgb(30, 41, 59);
            lblTituloGrafica.Location = new Point(16, 12);
            lblTituloGrafica.Name = "lblTituloGrafica";
            lblTituloGrafica.Size = new Size(500, 28);
            lblTituloGrafica.TabIndex = 0;
            lblTituloGrafica.Text = "📊 Viajes Realizados en la Última Semana";
            //
            // picGrafica
            //
            picGrafica.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            picGrafica.BackColor = Color.FromArgb(248, 250, 252);
            picGrafica.Location = new Point(16, 45);
            picGrafica.Name = "picGrafica";
            picGrafica.Size = new Size(938, 122);
            picGrafica.TabIndex = 1;
            picGrafica.TabStop = false;
            picGrafica.Paint += picGrafica_Paint;
            //
            // panelAlertas
            //
            panelAlertas.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            panelAlertas.BackColor = Color.White;
            panelAlertas.BorderStyle = BorderStyle.FixedSingle;
            panelAlertas.Controls.Add(lblTituloAlertas);
            panelAlertas.Controls.Add(flowAlertas);
            panelAlertas.Location = new Point(29, 665);
            panelAlertas.Name = "panelAlertas";
            panelAlertas.Size = new Size(971, 175);
            panelAlertas.TabIndex = 4;
            //
            // lblTituloAlertas
            //
            lblTituloAlertas.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTituloAlertas.ForeColor = Color.FromArgb(30, 41, 59);
            lblTituloAlertas.Location = new Point(16, 12);
            lblTituloAlertas.Name = "lblTituloAlertas";
            lblTituloAlertas.Size = new Size(500, 28);
            lblTituloAlertas.TabIndex = 0;
            lblTituloAlertas.Text = "🔔 Alertas del Sistema";
            //
            // flowAlertas
            //
            flowAlertas.AutoScroll = true;
            flowAlertas.BackColor = Color.FromArgb(248, 250, 252);
            flowAlertas.FlowDirection = FlowDirection.TopDown;
            flowAlertas.Location = new Point(16, 45);
            flowAlertas.Name = "flowAlertas";
            flowAlertas.Size = new Size(938, 118);
            flowAlertas.TabIndex = 1;
            flowAlertas.WrapContents = false;
            //
            // ControlDashboard
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            Controls.Add(panelInicio);
            Name = "ControlDashboard";
            Size = new Size(1029, 800);
            panelTurno.ResumeLayout(false);
            panelInicio.ResumeLayout(false);
            tableLayoutCards.ResumeLayout(false);
            cardIngresos.ResumeLayout(false);
            cardViajes.ResumeLayout(false);
            cardChoferes.ResumeLayout(false);
            cardProgramados.ResumeLayout(false);
            cardEnCurso.ResumeLayout(false);
            panelGrafica.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picGrafica).EndInit();
            panelAlertas.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
    }
}
