using System;
using System.Windows.Forms;

namespace AIO_Parking.GUI.vistas
{
    public partial class AltaServicios : Form
    {
        private AIO_Parking_Principal principal;
        public AltaServicios(AIO_Parking_Principal principal)
        {
            InitializeComponent();
            this.principal = principal;



        }

        private void comboBoxDisponibilidad_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void botonRedondeadosAtrás_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Servicios servicio = new Servicios(this.principal);
                principal.abrirForm(servicio);
            }
        }

        private void textBoxBordesRedondeadosServicio__TextChanged(object sender, EventArgs e)
        {

        }

        private void botonRedondeadosGuardar_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                bool todoBien = true;
                Logica.Validacion.ValidacionesGenerales validacion = new Logica.Validacion.ValidacionesGenerales();
                if (!validacion.validarNumeros(textBoxBordesRedondeadosPrecio.Textos))
                {
                    todoBien = false;
                    MessageBox.Show("Precio mal");
                }

                if (!validacion.validarNumeros(textBoxBordesRedondeados1.Textos))
                {
                    todoBien = false;
                    MessageBox.Show("Tiempo mal");
                }

                int disponibilidad = -1;
                if (comboBoxDisponibilidad.SelectedItem == null)
                {
                    todoBien = false;
                    MessageBox.Show("Disponibilidad no seleccionado");
                }
                else
                {
                    string itemServicio = comboBoxDisponibilidad.SelectedItem.ToString();
                    disponibilidad = validacion.valorComboDisponibilidad(itemServicio);
                    if (disponibilidad == -1)
                    {
                        todoBien = false;
                        MessageBox.Show("Disponibilidad mal");
                    }
                }

                TimeSpan tiempoEstimado = TimeSpan.FromMinutes(int.Parse(textBoxBordesRedondeados1.Textos)); // Si es tiempo en minutos


                if (todoBien)
                {
                    /*   Logica.Altas.LogicaServiciosGenerales logicaAlta = new Logica.Altas.LogicaServiciosGenerales();
                       bool resultado = logicaAlta.validacionDatosServicio(0, textBoxBordesRedondeadosServicio.Textos, 1,
                           0, Convert.ToInt32(textBoxBordesRedondeadosPrecio.Textos), disponibilidad, tiempoEstimado);

                       if (resultado)
                       {
                           MessageBox.Show("Todo salio bien");
                       }
                       else
                       {
                           MessageBox.Show("Algo salio mal o el cliente ya existia");
                       }*/
                }
            }

        }

        private void AltaServicios_Load(object sender, EventArgs e)
        {

        }
    }
}
