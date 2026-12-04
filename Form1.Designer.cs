namespace FitZonaInscripcion
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.GroupBox grpCliente;
        private System.Windows.Forms.GroupBox grpPlan;
        private System.Windows.Forms.GroupBox grpServicios;
        private System.Windows.Forms.GroupBox grpPago;
        private System.Windows.Forms.Panel pnlResumen;
        private System.Windows.Forms.Panel pnlBotones;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblEdad;
        private System.Windows.Forms.NumericUpDown nudEdad;
        private System.Windows.Forms.RadioButton rbBasico;
        private System.Windows.Forms.RadioButton rbEstandar;
        private System.Windows.Forms.RadioButton rbPremium;
        private System.Windows.Forms.CheckBox chkEntrenador;
        private System.Windows.Forms.CheckBox chkCasillero;
        private System.Windows.Forms.CheckBox chkSpinning;
        private System.Windows.Forms.RadioButton rbEfectivo;
        private System.Windows.Forms.RadioButton rbTarjeta;
        private System.Windows.Forms.RadioButton rbTransferencia;
        private System.Windows.Forms.Label lblEtiquetaSubtotal;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblEtiquetaDescuento;
        private System.Windows.Forms.Label lblDescuento;
        private System.Windows.Forms.Label lblEtiquetaRecargo;
        private System.Windows.Forms.Label lblRecargo;
        private System.Windows.Forms.Label lblEtiquetaTotal;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnSalir;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlEncabezado = new System.Windows.Forms.Panel();
            lblTitulo = new System.Windows.Forms.Label();
            lblSubtitulo = new System.Windows.Forms.Label();
            grpCliente = new System.Windows.Forms.GroupBox();
            lblNombre = new System.Windows.Forms.Label();
            txtNombre = new System.Windows.Forms.TextBox();
            lblTelefono = new System.Windows.Forms.Label();
            txtTelefono = new System.Windows.Forms.TextBox();
            lblEdad = new System.Windows.Forms.Label();
            nudEdad = new System.Windows.Forms.NumericUpDown();
            grpPlan = new System.Windows.Forms.GroupBox();
            rbBasico = new System.Windows.Forms.RadioButton();
            rbEstandar = new System.Windows.Forms.RadioButton();
            rbPremium = new System.Windows.Forms.RadioButton();
            grpServicios = new System.Windows.Forms.GroupBox();
            chkEntrenador = new System.Windows.Forms.CheckBox();
            chkCasillero = new System.Windows.Forms.CheckBox();
            chkSpinning = new System.Windows.Forms.CheckBox();
            grpPago = new System.Windows.Forms.GroupBox();
            rbEfectivo = new System.Windows.Forms.RadioButton();
            rbTarjeta = new System.Windows.Forms.RadioButton();
            rbTransferencia = new System.Windows.Forms.RadioButton();
            pnlResumen = new System.Windows.Forms.Panel();
            lblEtiquetaSubtotal = new System.Windows.Forms.Label();
            lblSubtotal = new System.Windows.Forms.Label();
            lblEtiquetaDescuento = new System.Windows.Forms.Label();
            lblDescuento = new System.Windows.Forms.Label();
            lblEtiquetaRecargo = new System.Windows.Forms.Label();
            lblRecargo = new System.Windows.Forms.Label();
            lblEtiquetaTotal = new System.Windows.Forms.Label();
            lblTotal = new System.Windows.Forms.Label();
            pnlBotones = new System.Windows.Forms.Panel();
            btnCalcular = new System.Windows.Forms.Button();
            btnLimpiar = new System.Windows.Forms.Button();
            btnSalir = new System.Windows.Forms.Button();
            pnlEncabezado.SuspendLayout();
            grpCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudEdad).BeginInit();
            grpPlan.SuspendLayout();
            grpServicios.SuspendLayout();
            grpPago.SuspendLayout();
            pnlResumen.SuspendLayout();
            pnlBotones.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = System.Drawing.Color.Purple;
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.Location = new System.Drawing.Point(16, 14);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new System.Drawing.Size(728, 76);
            pnlEncabezado.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new System.Drawing.Font("Cooper Black", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = System.Drawing.Color.White;
            lblTitulo.Location = new System.Drawing.Point(10, 10);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new System.Drawing.Size(708, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "GIMNASIO FITZONA";
            lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.BackColor = System.Drawing.Color.FromArgb(255, 128, 255);
            lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
            lblSubtitulo.Location = new System.Drawing.Point(10, 42);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new System.Drawing.Size(708, 24);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Formulario de inscripción mensual";
            lblSubtitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpCliente
            // 
            grpCliente.Controls.Add(lblNombre);
            grpCliente.Controls.Add(txtNombre);
            grpCliente.Controls.Add(lblTelefono);
            grpCliente.Controls.Add(txtTelefono);
            grpCliente.Controls.Add(lblEdad);
            grpCliente.Controls.Add(nudEdad);
            grpCliente.Font = new System.Drawing.Font("Gabriola", 14.25F, System.Drawing.FontStyle.Bold);
            grpCliente.ForeColor = System.Drawing.Color.White;
            grpCliente.Location = new System.Drawing.Point(16, 102);
            grpCliente.Name = "grpCliente";
            grpCliente.Size = new System.Drawing.Size(728, 105);
            grpCliente.TabIndex = 1;
            grpCliente.TabStop = false;
            grpCliente.Text = "Datos del cliente";
            // 
            // lblNombre
            // 
            lblNombre.Location = new System.Drawing.Point(18, 32);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new System.Drawing.Size(135, 24);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre completo:";
            // 
            // txtNombre
            // 
            txtNombre.BackColor = System.Drawing.Color.FromArgb(192, 0, 192);
            txtNombre.Location = new System.Drawing.Point(155, 29);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new System.Drawing.Size(480, 40);
            txtNombre.TabIndex = 1;
            // 
            // lblTelefono
            // 
            lblTelefono.Location = new System.Drawing.Point(18, 68);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new System.Drawing.Size(135, 24);
            lblTelefono.TabIndex = 2;
            lblTelefono.Text = "Teléfono:";
            // 
            // txtTelefono
            // 
            txtTelefono.BackColor = System.Drawing.Color.FromArgb(192, 0, 192);
            txtTelefono.Location = new System.Drawing.Point(155, 65);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new System.Drawing.Size(230, 40);
            txtTelefono.TabIndex = 3;
            // 
            // lblEdad
            // 
            lblEdad.Location = new System.Drawing.Point(455, 68);
            lblEdad.Name = "lblEdad";
            lblEdad.Size = new System.Drawing.Size(55, 24);
            lblEdad.TabIndex = 4;
            lblEdad.Text = "Edad:";
            // 
            // nudEdad
            // 
            nudEdad.BackColor = System.Drawing.Color.FromArgb(192, 0, 192);
            nudEdad.ForeColor = System.Drawing.Color.White;
            nudEdad.Location = new System.Drawing.Point(515, 65);
            nudEdad.Maximum = new decimal(new int[] { 80, 0, 0, 0 });
            nudEdad.Minimum = new decimal(new int[] { 14, 0, 0, 0 });
            nudEdad.Name = "nudEdad";
            nudEdad.Size = new System.Drawing.Size(120, 40);
            nudEdad.TabIndex = 5;
            nudEdad.Value = new decimal(new int[] { 14, 0, 0, 0 });
            // 
            // grpPlan
            // 
            grpPlan.Controls.Add(rbBasico);
            grpPlan.Controls.Add(rbEstandar);
            grpPlan.Controls.Add(rbPremium);
            grpPlan.Font = new System.Drawing.Font("Gabriola", 14.25F, System.Drawing.FontStyle.Bold);
            grpPlan.ForeColor = System.Drawing.Color.White;
            grpPlan.Location = new System.Drawing.Point(16, 219);
            grpPlan.Name = "grpPlan";
            grpPlan.Size = new System.Drawing.Size(232, 135);
            grpPlan.TabIndex = 2;
            grpPlan.TabStop = false;
            grpPlan.Text = "Plan";
            // 
            // rbBasico
            // 
            rbBasico.Location = new System.Drawing.Point(18, 30);
            rbBasico.Name = "rbBasico";
            rbBasico.Size = new System.Drawing.Size(190, 34);
            rbBasico.TabIndex = 0;
            rbBasico.Text = "Básico";
            rbBasico.CheckedChanged += Plan_CheckedChanged;
            // 
            // rbEstandar
            // 
            rbEstandar.Location = new System.Drawing.Point(18, 61);
            rbEstandar.Name = "rbEstandar";
            rbEstandar.Size = new System.Drawing.Size(190, 37);
            rbEstandar.TabIndex = 1;
            rbEstandar.Text = "Estándar";
            rbEstandar.CheckedChanged += Plan_CheckedChanged;
            // 
            // rbPremium
            // 
            rbPremium.Location = new System.Drawing.Point(18, 94);
            rbPremium.Name = "rbPremium";
            rbPremium.Size = new System.Drawing.Size(190, 35);
            rbPremium.TabIndex = 2;
            rbPremium.Text = "Premium";
            rbPremium.CheckedChanged += Plan_CheckedChanged;
            // 
            // grpServicios
            // 
            grpServicios.Controls.Add(chkEntrenador);
            grpServicios.Controls.Add(chkCasillero);
            grpServicios.Controls.Add(chkSpinning);
            grpServicios.Font = new System.Drawing.Font("Gabriola", 14.25F, System.Drawing.FontStyle.Bold);
            grpServicios.ForeColor = System.Drawing.Color.White;
            grpServicios.Location = new System.Drawing.Point(260, 219);
            grpServicios.Name = "grpServicios";
            grpServicios.Size = new System.Drawing.Size(256, 135);
            grpServicios.TabIndex = 3;
            grpServicios.TabStop = false;
            grpServicios.Text = "Servicios";
            // 
            // chkEntrenador
            // 
            chkEntrenador.Location = new System.Drawing.Point(18, 30);
            chkEntrenador.Name = "chkEntrenador";
            chkEntrenador.Size = new System.Drawing.Size(220, 34);
            chkEntrenador.TabIndex = 0;
            chkEntrenador.Text = "Entrenador personal";
            // 
            // chkCasillero
            // 
            chkCasillero.Location = new System.Drawing.Point(18, 62);
            chkCasillero.Name = "chkCasillero";
            chkCasillero.Size = new System.Drawing.Size(220, 36);
            chkCasillero.TabIndex = 1;
            chkCasillero.Text = "Casillero";
            // 
            // chkSpinning
            // 
            chkSpinning.Location = new System.Drawing.Point(18, 94);
            chkSpinning.Name = "chkSpinning";
            chkSpinning.Size = new System.Drawing.Size(220, 35);
            chkSpinning.TabIndex = 2;
            chkSpinning.Text = "Clases de spinning";
            // 
            // grpPago
            // 
            grpPago.Controls.Add(rbEfectivo);
            grpPago.Controls.Add(rbTarjeta);
            grpPago.Controls.Add(rbTransferencia);
            grpPago.Font = new System.Drawing.Font("Gabriola", 14.25F, System.Drawing.FontStyle.Bold);
            grpPago.ForeColor = System.Drawing.Color.White;
            grpPago.Location = new System.Drawing.Point(528, 219);
            grpPago.Name = "grpPago";
            grpPago.Size = new System.Drawing.Size(216, 135);
            grpPago.TabIndex = 4;
            grpPago.TabStop = false;
            grpPago.Text = "Forma de pago";
            // 
            // rbEfectivo
            // 
            rbEfectivo.Location = new System.Drawing.Point(18, 30);
            rbEfectivo.Name = "rbEfectivo";
            rbEfectivo.Size = new System.Drawing.Size(180, 34);
            rbEfectivo.TabIndex = 0;
            rbEfectivo.Text = "Efectivo";
            // 
            // rbTarjeta
            // 
            rbTarjeta.Location = new System.Drawing.Point(18, 62);
            rbTarjeta.Name = "rbTarjeta";
            rbTarjeta.Size = new System.Drawing.Size(180, 36);
            rbTarjeta.TabIndex = 1;
            rbTarjeta.Text = "Tarjeta";
            // 
            // rbTransferencia
            // 
            rbTransferencia.Location = new System.Drawing.Point(18, 94);
            rbTransferencia.Name = "rbTransferencia";
            rbTransferencia.Size = new System.Drawing.Size(180, 35);
            rbTransferencia.TabIndex = 2;
            rbTransferencia.Text = "Transferencia";
            // 
            // pnlResumen
            // 
            pnlResumen.BackColor = System.Drawing.Color.Fuchsia;
            pnlResumen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlResumen.Controls.Add(lblEtiquetaSubtotal);
            pnlResumen.Controls.Add(lblSubtotal);
            pnlResumen.Controls.Add(lblEtiquetaDescuento);
            pnlResumen.Controls.Add(lblDescuento);
            pnlResumen.Controls.Add(lblEtiquetaRecargo);
            pnlResumen.Controls.Add(lblRecargo);
            pnlResumen.Controls.Add(lblEtiquetaTotal);
            pnlResumen.Controls.Add(lblTotal);
            pnlResumen.Font = new System.Drawing.Font("Gabriola", 12F);
            pnlResumen.ForeColor = System.Drawing.Color.White;
            pnlResumen.Location = new System.Drawing.Point(16, 366);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new System.Drawing.Size(728, 165);
            pnlResumen.TabIndex = 5;
            // 
            // lblEtiquetaSubtotal
            // 
            lblEtiquetaSubtotal.Font = new System.Drawing.Font("Gabriola", 14.25F);
            lblEtiquetaSubtotal.Location = new System.Drawing.Point(22, 16);
            lblEtiquetaSubtotal.Name = "lblEtiquetaSubtotal";
            lblEtiquetaSubtotal.Size = new System.Drawing.Size(160, 26);
            lblEtiquetaSubtotal.TabIndex = 0;
            lblEtiquetaSubtotal.Text = "Subtotal:";
            // 
            // lblSubtotal
            // 
            lblSubtotal.Font = new System.Drawing.Font("Gabriola", 14.25F);
            lblSubtotal.Location = new System.Drawing.Point(195, 16);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new System.Drawing.Size(220, 26);
            lblSubtotal.TabIndex = 1;
            lblSubtotal.Text = "RD$ 0.00";
            // 
            // lblEtiquetaDescuento
            // 
            lblEtiquetaDescuento.Font = new System.Drawing.Font("Gabriola", 14.25F);
            lblEtiquetaDescuento.Location = new System.Drawing.Point(22, 46);
            lblEtiquetaDescuento.Name = "lblEtiquetaDescuento";
            lblEtiquetaDescuento.Size = new System.Drawing.Size(160, 26);
            lblEtiquetaDescuento.TabIndex = 2;
            lblEtiquetaDescuento.Text = "Descuento:";
            // 
            // lblDescuento
            // 
            lblDescuento.Font = new System.Drawing.Font("Gabriola", 14.25F);
            lblDescuento.Location = new System.Drawing.Point(195, 46);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new System.Drawing.Size(220, 26);
            lblDescuento.TabIndex = 3;
            lblDescuento.Text = "RD$ 0.00";
            // 
            // lblEtiquetaRecargo
            // 
            lblEtiquetaRecargo.Font = new System.Drawing.Font("Gabriola", 14.25F);
            lblEtiquetaRecargo.Location = new System.Drawing.Point(22, 76);
            lblEtiquetaRecargo.Name = "lblEtiquetaRecargo";
            lblEtiquetaRecargo.Size = new System.Drawing.Size(160, 26);
            lblEtiquetaRecargo.TabIndex = 4;
            lblEtiquetaRecargo.Text = "Recargo:";
            // 
            // lblRecargo
            // 
            lblRecargo.Font = new System.Drawing.Font("Gabriola", 14.25F);
            lblRecargo.Location = new System.Drawing.Point(195, 76);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Size = new System.Drawing.Size(220, 26);
            lblRecargo.TabIndex = 5;
            lblRecargo.Text = "RD$ 0.00";
            // 
            // lblEtiquetaTotal
            // 
            lblEtiquetaTotal.Font = new System.Drawing.Font("Gabriola", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblEtiquetaTotal.ForeColor = System.Drawing.Color.White;
            lblEtiquetaTotal.Location = new System.Drawing.Point(14, 113);
            lblEtiquetaTotal.Name = "lblEtiquetaTotal";
            lblEtiquetaTotal.Size = new System.Drawing.Size(175, 34);
            lblEtiquetaTotal.TabIndex = 6;
            lblEtiquetaTotal.Text = "TOTAL A PAGAR:";
            // 
            // lblTotal
            // 
            lblTotal.Font = new System.Drawing.Font("Gabriola", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblTotal.ForeColor = System.Drawing.Color.White;
            lblTotal.Location = new System.Drawing.Point(195, 113);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new System.Drawing.Size(147, 61);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "RD$ 0.00";
            // 
            // pnlBotones
            // 
            pnlBotones.BackColor = System.Drawing.Color.FromArgb(192, 0, 192);
            pnlBotones.Controls.Add(btnCalcular);
            pnlBotones.Controls.Add(btnLimpiar);
            pnlBotones.Controls.Add(btnSalir);
            pnlBotones.Location = new System.Drawing.Point(16, 543);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new System.Drawing.Size(728, 60);
            pnlBotones.TabIndex = 6;
            // 
            // btnCalcular
            // 
            btnCalcular.BackColor = System.Drawing.Color.FromArgb(255, 128, 255);
            btnCalcular.Font = new System.Drawing.Font("Gabriola", 12F, System.Drawing.FontStyle.Bold);
            btnCalcular.Location = new System.Drawing.Point(85, 12);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new System.Drawing.Size(160, 36);
            btnCalcular.TabIndex = 0;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = false;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = System.Drawing.Color.FromArgb(255, 128, 255);
            btnLimpiar.Font = new System.Drawing.Font("Gabriola", 12F, System.Drawing.FontStyle.Bold);
            btnLimpiar.Location = new System.Drawing.Point(284, 12);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new System.Drawing.Size(160, 36);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = System.Drawing.Color.FromArgb(255, 128, 255);
            btnSalir.Font = new System.Drawing.Font("Gabriola", 12F, System.Drawing.FontStyle.Bold);
            btnSalir.Location = new System.Drawing.Point(483, 12);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new System.Drawing.Size(160, 36);
            btnSalir.TabIndex = 2;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(192, 0, 192);
            ClientSize = new System.Drawing.Size(760, 620);
            Controls.Add(pnlEncabezado);
            Controls.Add(grpCliente);
            Controls.Add(grpPlan);
            Controls.Add(grpServicios);
            Controls.Add(grpPago);
            Controls.Add(pnlResumen);
            Controls.Add(pnlBotones);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "FitZona - Inscripción";
            pnlEncabezado.ResumeLayout(false);
            grpCliente.ResumeLayout(false);
            grpCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudEdad).EndInit();
            grpPlan.ResumeLayout(false);
            grpServicios.ResumeLayout(false);
            grpPago.ResumeLayout(false);
            pnlResumen.ResumeLayout(false);
            pnlBotones.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
