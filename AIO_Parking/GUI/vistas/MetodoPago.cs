using System.Windows.Forms;

namespace AIO_Parking.GUI.vistas
{
    public partial class MetodoPago : Form
    {
        public MetodoPago()
        {
            InitializeComponent();

        }

        // Propiedad para obtener el valor seleccionado en el ComboBox
        public string MetodoSeleccionado
        {
            get { return comboBoxMetodo.SelectedItem?.ToString() ?? "Otro"; }
        }



        private void botonRedondeadosSalida_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {

                this.DialogResult = DialogResult.Cancel;
            }

        }

        private void botonRedondeadosIngreso_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                // Establece el resultado del diálogo en OK y cierra el formulario
                this.DialogResult = DialogResult.OK;
                this.Close();
            }

        }
    }
}
