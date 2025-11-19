using Sensores.Core.Servicios;

namespace SensoresApp
{
    public partial class Form1 : Form
    {
        private readonly ProcesadorSensores _procesadorSensores;

        public Form1(ProcesadorSensores procesador)
        {
            InitializeComponent();

            _procesadorSensores = procesador;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            txtCsv.Enabled = chkCsv.Checked;
            btnCsv.Enabled = chkCsv.Checked;

            txtXml.Enabled = chkXml.Checked;
            btnXml.Enabled = chkXml.Checked;
        }

        private void btnBuscarJson_Click(object sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog();

            dlg.Filter = "JSON (*.json)|*.json";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                txtJson.Text = dlg.FileName;
            }
        }

        private void btnCsv_Click(object sender, EventArgs e)
        {
            using var dlg = new SaveFileDialog();

            dlg.Filter = "CSV (*.csv)|*.csv";

            dlg.DefaultExt = "csv";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                txtCsv.Text = dlg.FileName;
            }
        }

        private void btnXml_Click(object sender, EventArgs e)
        {
            using var dlg = new SaveFileDialog();

            dlg.Filter = "XML (*.xml)|*.xml";

            dlg.DefaultExt = "xml";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                txtXml.Text = dlg.FileName;
            }
        }

        private void btnResumen_Click(object sender, EventArgs e)
        {
            using var dlg = new SaveFileDialog();

            dlg.Filter = "JSON (*.json)|*.json";

            dlg.DefaultExt = "json";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                txtResumen.Text = dlg.FileName;
            }
        }

        private void chkXml_CheckedChanged(object sender, EventArgs e)
        {
            bool habilitado = chkXml.Checked;

            txtXml.Enabled = habilitado;

            btnXml.Enabled = habilitado;

            if (!habilitado)
            {
                txtXml.Text = string.Empty;
            }
        }

        private void chkCsv_CheckedChanged(object sender, EventArgs e)
        {
            bool habilitado = chkCsv.Checked;

            txtCsv.Enabled = habilitado;

            btnCsv.Enabled = habilitado;

            if (!habilitado)
            {
                txtCsv.Text = string.Empty;
            }
        }


        private async void btnProcesar_Click(object sender, EventArgs e)
        {
            try
            {
                btnProcesar.Enabled = false;

                txtResultado.Text = "Procesando...\r\n";

                var formatosSeleccionados = new List<string>();

                var destinoArchivos = new Dictionary<string, string>();

                if (chkCsv.Checked)
                {
                    formatosSeleccionados.Add("csv");

                    destinoArchivos["csv"] = txtCsv.Text;
                }

                if (chkXml.Checked)
                {
                    formatosSeleccionados.Add("xml");

                    destinoArchivos["xml"] = txtXml.Text;
                }

                var resultado = await _procesadorSensores.ProcesarAsync(txtJson.Text, formatosSeleccionados, destinoArchivos, txtResumen.Text, CancellationToken.None);

                txtResultado.Text = "";

                txtResultado.AppendText("\nArchivos generados:\r\n");

                foreach (var destinoArchivo in destinoArchivos)
                {

                    txtResultado.AppendText($" - {destinoArchivo.Key.ToUpper()}: {destinoArchivo.Value}\r\n");

                }

                txtResultado.AppendText($" - Resumen JSON: {txtResumen.Text}\r\n");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
            finally
            {
                btnProcesar.Enabled = true;
            }
        }

    }
}
