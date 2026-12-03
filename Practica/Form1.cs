using System;
using System.Windows.Forms;

namespace Practica
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            grpServicios.Enabled = false;
            pnlResumen.Visible = false;

            rbBasico.CheckedChanged += Plan_CheckedChanged;
            rbEstandar.CheckedChanged += Plan_CheckedChanged;
            rbPremium.CheckedChanged += Plan_CheckedChanged;

            btnCalcular.Click += btnCalcular_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnSalir.Click += btnSalir_Click;
        }

        private void Plan_CheckedChanged(object sender, EventArgs e)
        {
            bool hayPlanSeleccionado = rbBasico.Checked || rbEstandar.Checked || rbPremium.Checked;
            grpServicios.Enabled = hayPlanSeleccionado;

            if (!hayPlanSeleccionado)
            {
                chkEntrenador.Checked = false;
                chkCasillero.Checked = false;
                chkSpinning.Checked = false;
            }
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Debes ingresar el nombre completo del cliente.", "Campo requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Debes ingresar el teléfono del cliente.", "Campo requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus();
                return;
            }

            if (nudEdad.Value < 14 || nudEdad.Value > 80)
            {
                MessageBox.Show("La edad debe estar entre 14 y 80 años.", "Edad fuera de rango", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudEdad.Focus();
                return;
            }

            if (!rbBasico.Checked && !rbEstandar.Checked && !rbPremium.Checked)
            {
                MessageBox.Show("Selecciona un plan antes de calcular.", "Plan requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!rbEfectivo.Checked && !rbTarjeta.Checked && !rbTransferencia.Checked)
            {
                MessageBox.Show("Selecciona una forma de pago antes de calcular.", "Forma de pago requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal subtotal = 0m;

            if (rbBasico.Checked)
                subtotal += 1200m;
            else if (rbEstandar.Checked)
                subtotal += 1800m;
            else if (rbPremium.Checked)
                subtotal += 2500m;

            if (chkEntrenador.Checked)
                subtotal += 1000m;

            if (chkCasillero.Checked)
                subtotal += 300m;

            if (chkSpinning.Checked)
                subtotal += 500m;

            decimal descuento = rbEfectivo.Checked ? subtotal * 0.05m : 0m;
            decimal recargo = rbTarjeta.Checked ? subtotal * 0.03m : 0m;
            decimal total = subtotal - descuento + recargo;

            lblSubtotal.Text = $"RD$ {subtotal:N2}";
            lblDescuento.Text = $"RD$ {descuento:N2}";
            lblRecargo.Text = $"RD$ {recargo:N2}";
            lblTotal.Text = $"RD$ {total:N2}";

            pnlResumen.Visible = true;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            nudEdad.Value = 18;

            rbBasico.Checked = false;
            rbEstandar.Checked = false;
            rbPremium.Checked = false;

            chkEntrenador.Checked = false;
            chkCasillero.Checked = false;
            chkSpinning.Checked = false;
            grpServicios.Enabled = false;

            rbEfectivo.Checked = false;
            rbTarjeta.Checked = false;
            rbTransferencia.Checked = false;

            lblSubtotal.Text = "RD$ 0.00";
            lblDescuento.Text = "RD$ 0.00";
            lblRecargo.Text = "RD$ 0.00";
            lblTotal.Text = "RD$ 0.00";

            pnlResumen.Visible = false;
            txtNombre.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}