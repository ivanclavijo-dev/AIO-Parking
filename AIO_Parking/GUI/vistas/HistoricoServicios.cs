using System;
using System.Drawing;
using System.Windows.Forms;

namespace AIO_Parking.GUI.vistas
{
    public partial class HistoricoServicios : Form
    {
        private AIO_Parking_Principal AIOPrincipal;
        public HistoricoServicios(AIO_Parking_Principal AIOPrincipal)
        {
            InitializeComponent();
            this.AIOPrincipal = AIOPrincipal;
            ppFiltroHistoricos.Visible = false;
            this.Load += new EventHandler(HistoricoServicios_Load);
        }

        #region Historicos Load
        private void HistoricoServicios_Load(object sender, EventArgs e)
        {
            ppFiltroHistoricos.botonRedondeadosAplicarFiltro.MouseClick += BotonRedondeadosAplicarFiltro_MouseClick;
            ppFiltroHistoricos.botonRedondeadosCancelarFiltro.MouseClick += BotonRedondeadosCancelarFiltro_MouseClick;

        }
        #endregion

        #region MouseClick
        private void BotonRedondeadosCancelarFiltro_MouseClick(object sender, MouseEventArgs e)
        {
            
        }

        private void BotonRedondeadosAplicarFiltro_MouseClick(object sender, MouseEventArgs e)
        {
            
        }


        private void botonRedondeadosAtrás_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Historicos historico = new Historicos(this.AIOPrincipal);
                AIOPrincipal.abrirForm(historico);
            }
        }

        private void botonRedondeadosFiltro_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                // Alternar la visibilidad usando directamente la propiedad Visible
                if (ppFiltroHistoricos.Visible)
                {
                    ppFiltroHistoricos.Visible = false;
                }
                else
                {
                    ppFiltroHistoricos.Visible = true;

                    // Configura la posición del panel justo debajo del botón
                    Point posicionBoton = botonRedondeadosFiltro.PointToScreen(Point.Empty);
                    Point posicionForm = this.PointToClient(posicionBoton);
                    ppFiltroHistoricos.Location = new Point(posicionForm.X - 110, posicionForm.Y + botonRedondeadosFiltro.Height + 5);
                }

            }
        }
        #endregion

        #region Timer Fecha y Hora
        private void timerFechaActual_Tick(object sender, EventArgs e)
        {
            lblFechaActual.Text = DateTime.Now.ToString("dddd, d 'de' MMMM 'de' yyyy");
        }
        #endregion
    }
}
