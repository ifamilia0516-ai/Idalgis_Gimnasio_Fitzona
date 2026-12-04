using System;
using System.Drawing;
using System.Globalization;
using System.ComponentModel;
using System.Windows.Forms;

namespace FitZonaInscripcion
{
    public partial class Form1 : Form
    {
        private readonly CultureInfo _culturaRd = new CultureInfo("es-DO");

        public Form1()
        {
            InitializeComponent();
            // Mantiene todos los controles visibles en el diseñador de Visual Studio.
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                EstablecerEstadoInicial();
            }
        }



        private void EstablecerEstadoInicial()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            nudEdad.Value = nudEdad.Minimum;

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

            lblSubtotal.Text = FormatearMoneda(0m);
            lblDescuento.Text = FormatearMoneda(0m);
            lblRecargo.Text = FormatearMoneda(0m);
            lblTotal.Text = FormatearMoneda(0m);
            pnlResumen.Visible = false;

            txtNombre.Focus();
        }

        private void Plan_CheckedChanged(object sender, EventArgs e)
        {
            bool planSeleccionado = rbBasico.Checked || rbEstandar.Checked || rbPremium.Checked;
            grpServicios.Enabled = planSeleccionado;

            if (!planSeleccionado)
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
                MessageBox.Show(
                    "Debe ingresar el nombre completo del cliente.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtNombre.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show(
                    "Debe ingresar el teléfono del cliente.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtTelefono.Focus();
                return;
            }

            decimal montoPlan = 0m;
            bool tienePlan = false;

            if (rbBasico.Checked)
            {
                montoPlan = 1200m;
                tienePlan = true;
            }
            else if (rbEstandar.Checked)
            {
                montoPlan = 1800m;
                tienePlan = true;
            }
            else if (rbPremium.Checked)
            {
                montoPlan = 2500m;
                tienePlan = true;
            }

            if (!tienePlan)
            {
                MessageBox.Show(
                    "Debe seleccionar un plan.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            bool tienePago = rbEfectivo.Checked || rbTarjeta.Checked || rbTransferencia.Checked;
            if (!tienePago)
            {
                MessageBox.Show(
                    "Debe seleccionar una forma de pago.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            decimal montoServicios = 0m;
            if (grpServicios.Enabled)
            {
                if (chkEntrenador.Checked) montoServicios += 1000m;
                if (chkCasillero.Checked) montoServicios += 300m;
                if (chkSpinning.Checked) montoServicios += 500m;
            }

            decimal subtotal = montoPlan + montoServicios;
            decimal descuento = 0m;
            decimal recargo = 0m;

            if (rbEfectivo.Checked)
            {
                descuento = subtotal * 0.05m;
            }
            else if (rbTarjeta.Checked)
            {
                recargo = subtotal * 0.03m;
            }

            decimal total = subtotal - descuento + recargo;

            lblSubtotal.Text = FormatearMoneda(subtotal);
            lblDescuento.Text = FormatearMoneda(descuento);
            lblRecargo.Text = FormatearMoneda(recargo);
            lblTotal.Text = FormatearMoneda(total);
            pnlResumen.Visible = true;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            EstablecerEstadoInicial();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
                "¿Está seguro de que desea salir de la aplicación?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resultado == DialogResult.Yes)
            {
                Close();
            }
        }

        private string FormatearMoneda(decimal monto)
        {
            return "RD$ " + monto.ToString("#,##0.00", _culturaRd);
        }
    }
}
