using System;
using System.Globalization;
using System.Windows.Forms;

namespace _3MLITDS_AlejandroAlvarez_03cs
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Permite calcular con la tecla Enter
            this.AcceptButton = btnCalcular;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCelsius.Clear();
            txtFarenheit.Clear();
            txtKelvin.Clear();
            txtCelsius.Focus(); // vuelve al primer campo
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // Aseguramos que solo un campo tenga valor
            int camposLlenos = 0;
            if (!string.IsNullOrWhiteSpace(txtCelsius.Text)) camposLlenos++;
            if (!string.IsNullOrWhiteSpace(txtFarenheit.Text)) camposLlenos++;
            if (!string.IsNullOrWhiteSpace(txtKelvin.Text)) camposLlenos++;

            if (camposLlenos == 0)
            {
                MessageBox.Show("Ingrese un valor en un campo.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (camposLlenos > 1)
            {
                MessageBox.Show("Ingrese solo un valor en un campo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (!string.IsNullOrWhiteSpace(txtCelsius.Text))
                {
                    float ce = float.Parse(txtCelsius.Text, CultureInfo.InvariantCulture);
                    float fa = (ce * 9f / 5f) + 32f;
                    float ke = ce + 273.15f;
                    txtFarenheit.Text = fa.ToString("F2"); // 2 decimales
                    txtKelvin.Text = ke.ToString("F2");
                }
                else if (!string.IsNullOrWhiteSpace(txtFarenheit.Text))
                {
                    float fa = float.Parse(txtFarenheit.Text, CultureInfo.InvariantCulture);
                    float ce = (fa - 32f) * 5f / 9f;
                    float ke = ce + 273.15f;
                    txtCelsius.Text = ce.ToString("F2");
                    txtKelvin.Text = ke.ToString("F2");
                }
                else if (!string.IsNullOrWhiteSpace(txtKelvin.Text))
                {
                    float ke = float.Parse(txtKelvin.Text, CultureInfo.InvariantCulture);
                    float ce = ke - 273.15f;
                    float fa = (ce * 9f / 5f) + 32f;
                    txtCelsius.Text = ce.ToString("F2");
                    txtFarenheit.Text = fa.ToString("F2");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Ingrese solo números válidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
