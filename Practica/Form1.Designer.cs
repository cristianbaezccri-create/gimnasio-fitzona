namespace Practica
{
    partial class Form1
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
            pnlEncabezado = new Panel();
            lblSubtitulo = new Label();
            lblTitulo = new Label();
            grpCliente = new GroupBox();
            nudEdad = new NumericUpDown();
            lblEdad = new Label();
            lblTelefono = new Label();
            lblNombre = new Label();
            txtTelefono = new TextBox();
            txtNombre = new TextBox();
            grpPlan = new GroupBox();
            rbPremium = new RadioButton();
            rbEstandar = new RadioButton();
            rbBasico = new RadioButton();
            grpServicios = new GroupBox();
            chkSpinning = new CheckBox();
            chkCasillero = new CheckBox();
            chkEntrenador = new CheckBox();
            grpPago = new GroupBox();
            rbTransferencia = new RadioButton();
            rbTarjeta = new RadioButton();
            rbEfectivo = new RadioButton();
            pnlResumen = new Panel();
            lblTotal = new Label();
            lblRecargo = new Label();
            lblDescuento = new Label();
            lblSubtotal = new Label();
            lblTextoTotal = new Label();
            lblTextoRecargo = new Label();
            lblTextoDescuento = new Label();
            lblTextoSubtotal = new Label();
            pnlBotones = new Panel();
            btnSalir = new Button();
            btnLimpiar = new Button();
            btnCalcular = new Button();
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
            pnlEncabezado.BackColor = SystemColors.ActiveCaption;
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(891, 100);
            pnlEncabezado.TabIndex = 0;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblSubtitulo.Location = new Point(325, 58);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(241, 19);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Formulario de inscripcion mensual";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.Location = new Point(348, 18);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(195, 25);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "GIMNASIO FITZONA";
            // 
            // grpCliente
            // 
            grpCliente.Controls.Add(nudEdad);
            grpCliente.Controls.Add(lblEdad);
            grpCliente.Controls.Add(lblTelefono);
            grpCliente.Controls.Add(lblNombre);
            grpCliente.Controls.Add(txtTelefono);
            grpCliente.Controls.Add(txtNombre);
            grpCliente.Location = new Point(23, 115);
            grpCliente.Name = "grpCliente";
            grpCliente.Size = new Size(845, 115);
            grpCliente.TabIndex = 1;
            grpCliente.TabStop = false;
            grpCliente.Text = "Datos del cliente";
            // 
            // nudEdad
            // 
            nudEdad.Location = new Point(496, 70);
            nudEdad.Maximum = new decimal(new int[] { 80, 0, 0, 0 });
            nudEdad.Minimum = new decimal(new int[] { 14, 0, 0, 0 });
            nudEdad.Name = "nudEdad";
            nudEdad.Size = new Size(150, 23);
            nudEdad.TabIndex = 5;
            nudEdad.Value = new decimal(new int[] { 18, 0, 0, 0 });
            // 
            // lblEdad
            // 
            lblEdad.AutoSize = true;
            lblEdad.Location = new Point(420, 73);
            lblEdad.Name = "lblEdad";
            lblEdad.Size = new Size(39, 15);
            lblEdad.TabIndex = 4;
            lblEdad.Text = "Edad:";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(22, 73);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(57, 15);
            lblTelefono.TabIndex = 3;
            lblTelefono.Text = "Teléfono:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(22, 31);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(106, 15);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre completo:";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(198, 70);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(160, 23);
            txtTelefono.TabIndex = 1;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(198, 28);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(448, 23);
            txtNombre.TabIndex = 0;
            // 
            // grpPlan
            // 
            grpPlan.Controls.Add(rbPremium);
            grpPlan.Controls.Add(rbEstandar);
            grpPlan.Controls.Add(rbBasico);
            grpPlan.Location = new Point(23, 240);
            grpPlan.Name = "grpPlan";
            grpPlan.Size = new Size(255, 130);
            grpPlan.TabIndex = 2;
            grpPlan.TabStop = false;
            grpPlan.Text = "Plan";
            // 
            // rbPremium
            // 
            rbPremium.AutoSize = true;
            rbPremium.Location = new Point(20, 90);
            rbPremium.Name = "rbPremium";
            rbPremium.Size = new Size(76, 19);
            rbPremium.TabIndex = 2;
            rbPremium.TabStop = true;
            rbPremium.Text = "Premium";
            rbPremium.UseVisualStyleBackColor = true;
            // 
            // rbEstandar
            // 
            rbEstandar.AutoSize = true;
            rbEstandar.Location = new Point(20, 60);
            rbEstandar.Name = "rbEstandar";
            rbEstandar.Size = new Size(75, 19);
            rbEstandar.TabIndex = 1;
            rbEstandar.TabStop = true;
            rbEstandar.Text = "Estándar";
            rbEstandar.UseVisualStyleBackColor = true;
            // 
            // rbBasico
            // 
            rbBasico.AutoSize = true;
            rbBasico.Location = new Point(20, 30);
            rbBasico.Name = "rbBasico";
            rbBasico.Size = new Size(63, 19);
            rbBasico.TabIndex = 0;
            rbBasico.TabStop = true;
            rbBasico.Text = "Básico";
            rbBasico.UseVisualStyleBackColor = true;
            // 
            // grpServicios
            // 
            grpServicios.Controls.Add(chkSpinning);
            grpServicios.Controls.Add(chkCasillero);
            grpServicios.Controls.Add(chkEntrenador);
            grpServicios.Enabled = false;
            grpServicios.Location = new Point(318, 240);
            grpServicios.Name = "grpServicios";
            grpServicios.Size = new Size(255, 130);
            grpServicios.TabIndex = 3;
            grpServicios.TabStop = false;
            grpServicios.Text = "Servicios";
            // 
            // chkSpinning
            // 
            chkSpinning.AutoSize = true;
            chkSpinning.Location = new Point(24, 90);
            chkSpinning.Name = "chkSpinning";
            chkSpinning.Size = new Size(134, 19);
            chkSpinning.TabIndex = 2;
            chkSpinning.Text = "Clases de spinning";
            chkSpinning.UseVisualStyleBackColor = true;
            // 
            // chkCasillero
            // 
            chkCasillero.AutoSize = true;
            chkCasillero.Location = new Point(24, 60);
            chkCasillero.Name = "chkCasillero";
            chkCasillero.Size = new Size(76, 19);
            chkCasillero.TabIndex = 1;
            chkCasillero.Text = "Casillero";
            chkCasillero.UseVisualStyleBackColor = true;
            // 
            // chkEntrenador
            // 
            chkEntrenador.AutoSize = true;
            chkEntrenador.Location = new Point(24, 30);
            chkEntrenador.Name = "chkEntrenador";
            chkEntrenador.Size = new Size(137, 19);
            chkEntrenador.TabIndex = 0;
            chkEntrenador.Text = "Entrenador personal";
            chkEntrenador.UseVisualStyleBackColor = true;
            // 
            // grpPago
            // 
            grpPago.Controls.Add(rbTransferencia);
            grpPago.Controls.Add(rbTarjeta);
            grpPago.Controls.Add(rbEfectivo);
            grpPago.Location = new Point(613, 240);
            grpPago.Name = "grpPago";
            grpPago.Size = new Size(255, 130);
            grpPago.TabIndex = 4;
            grpPago.TabStop = false;
            grpPago.Text = "Forma de pago";
            // 
            // rbTransferencia
            // 
            rbTransferencia.AutoSize = true;
            rbTransferencia.Location = new Point(24, 90);
            rbTransferencia.Name = "rbTransferencia";
            rbTransferencia.Size = new Size(98, 19);
            rbTransferencia.TabIndex = 2;
            rbTransferencia.TabStop = true;
            rbTransferencia.Text = "Transferencia";
            rbTransferencia.UseVisualStyleBackColor = true;
            // 
            // rbTarjeta
            // 
            rbTarjeta.AutoSize = true;
            rbTarjeta.Location = new Point(24, 60);
            rbTarjeta.Name = "rbTarjeta";
            rbTarjeta.Size = new Size(64, 19);
            rbTarjeta.TabIndex = 1;
            rbTarjeta.TabStop = true;
            rbTarjeta.Text = "Tarjeta";
            rbTarjeta.UseVisualStyleBackColor = true;
            // 
            // rbEfectivo
            // 
            rbEfectivo.AutoSize = true;
            rbEfectivo.Location = new Point(24, 30);
            rbEfectivo.Name = "rbEfectivo";
            rbEfectivo.Size = new Size(71, 19);
            rbEfectivo.TabIndex = 0;
            rbEfectivo.TabStop = true;
            rbEfectivo.Text = "Efectivo";
            rbEfectivo.UseVisualStyleBackColor = true;
            // 
            // pnlResumen
            // 
            pnlResumen.BackColor = SystemColors.AppWorkspace;
            pnlResumen.BorderStyle = BorderStyle.FixedSingle;
            pnlResumen.Controls.Add(lblTotal);
            pnlResumen.Controls.Add(lblRecargo);
            pnlResumen.Controls.Add(lblDescuento);
            pnlResumen.Controls.Add(lblSubtotal);
            pnlResumen.Controls.Add(lblTextoTotal);
            pnlResumen.Controls.Add(lblTextoRecargo);
            pnlResumen.Controls.Add(lblTextoDescuento);
            pnlResumen.Controls.Add(lblTextoSubtotal);
            pnlResumen.Location = new Point(23, 382);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(845, 142);
            pnlResumen.TabIndex = 5;
            pnlResumen.Visible = false;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTotal.Location = new Point(250, 108);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(76, 17);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "RD$ 0.00";
            // 
            // lblRecargo
            // 
            lblRecargo.AutoSize = true;
            lblRecargo.Location = new Point(250, 76);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Size = new Size(62, 15);
            lblRecargo.TabIndex = 6;
            lblRecargo.Text = "RD$ 0.00";
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = true;
            lblDescuento.Location = new Point(250, 46);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(62, 15);
            lblDescuento.TabIndex = 5;
            lblDescuento.Text = "RD$ 0.00";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(250, 16);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(62, 15);
            lblSubtotal.TabIndex = 4;
            lblSubtotal.Text = "RD$ 0.00";
            // 
            // lblTextoTotal
            // 
            lblTextoTotal.AutoSize = true;
            lblTextoTotal.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTextoTotal.Location = new Point(28, 108);
            lblTextoTotal.Name = "lblTextoTotal";
            lblTextoTotal.Size = new Size(115, 17);
            lblTextoTotal.TabIndex = 3;
            lblTextoTotal.Text = "TOTAL A PAGAR:";
            // 
            // lblTextoRecargo
            // 
            lblTextoRecargo.AutoSize = true;
            lblTextoRecargo.Location = new Point(28, 76);
            lblTextoRecargo.Name = "lblTextoRecargo";
            lblTextoRecargo.Size = new Size(57, 15);
            lblTextoRecargo.TabIndex = 2;
            lblTextoRecargo.Text = "Recargo:";
            // 
            // lblTextoDescuento
            // 
            lblTextoDescuento.AutoSize = true;
            lblTextoDescuento.Location = new Point(28, 46);
            lblTextoDescuento.Name = "lblTextoDescuento";
            lblTextoDescuento.Size = new Size(68, 15);
            lblTextoDescuento.TabIndex = 1;
            lblTextoDescuento.Text = "Descuento:";
            // 
            // lblTextoSubtotal
            // 
            lblTextoSubtotal.AutoSize = true;
            lblTextoSubtotal.Location = new Point(28, 16);
            lblTextoSubtotal.Name = "lblTextoSubtotal";
            lblTextoSubtotal.Size = new Size(56, 15);
            lblTextoSubtotal.TabIndex = 0;
            lblTextoSubtotal.Text = "Subtotal:";
            // 
            // pnlBotones
            // 
            pnlBotones.BackColor = SystemColors.ActiveCaption;
            pnlBotones.Controls.Add(btnSalir);
            pnlBotones.Controls.Add(btnLimpiar);
            pnlBotones.Controls.Add(btnCalcular);
            pnlBotones.Dock = DockStyle.Bottom;
            pnlBotones.Location = new Point(0, 568);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(891, 68);
            pnlBotones.TabIndex = 6;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(622, 18);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(100, 32);
            btnSalir.TabIndex = 2;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(395, 18);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(100, 32);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(168, 18);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(100, 32);
            btnCalcular.TabIndex = 0;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(891, 636);
            Controls.Add(pnlBotones);
            Controls.Add(pnlResumen);
            Controls.Add(grpPago);
            Controls.Add(grpServicios);
            Controls.Add(grpPlan);
            Controls.Add(grpCliente);
            Controls.Add(pnlEncabezado);
            Name = "Form1";
            Text = "FitZona - Inscripcion";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            grpCliente.ResumeLayout(false);
            grpCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudEdad).EndInit();
            grpPlan.ResumeLayout(false);
            grpPlan.PerformLayout();
            grpServicios.ResumeLayout(false);
            grpServicios.PerformLayout();
            grpPago.ResumeLayout(false);
            grpPago.PerformLayout();
            pnlResumen.ResumeLayout(false);
            pnlResumen.PerformLayout();
            pnlBotones.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblSubtitulo;
        private Label lblTitulo;
        private GroupBox grpCliente;
        private NumericUpDown nudEdad;
        private Label lblEdad;
        private Label lblTelefono;
        private Label lblNombre;
        private TextBox txtTelefono;
        private TextBox txtNombre;
        private GroupBox grpPlan;
        private RadioButton rbPremium;
        private RadioButton rbEstandar;
        private RadioButton rbBasico;
        private GroupBox grpServicios;
        private CheckBox chkSpinning;
        private CheckBox chkCasillero;
        private CheckBox chkEntrenador;
        private GroupBox grpPago;
        private RadioButton rbTransferencia;
        private RadioButton rbTarjeta;
        private RadioButton rbEfectivo;
        private Panel pnlResumen;
        private Label lblTotal;
        private Label lblRecargo;
        private Label lblDescuento;
        private Label lblSubtotal;
        private Label lblTextoTotal;
        private Label lblTextoRecargo;
        private Label lblTextoDescuento;
        private Label lblTextoSubtotal;
        private Panel pnlBotones;
        private Button btnSalir;
        private Button btnLimpiar;
        private Button btnCalcular;
    }
}