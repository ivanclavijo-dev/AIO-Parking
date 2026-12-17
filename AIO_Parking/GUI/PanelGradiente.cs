using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AIO_Parking.GUI
{
    internal class PanelGradiente : Panel
    {
        private FlowLayoutPanel flowLayoutPanel1;

        //Propiedades
        public Color ColorArriba { get; set; }
        public Color ColorAbajo { get; set; }
        public float Angulo { get; set; }
        public PanelGradiente()
        {
            // Habilitar doble búfer para reducir el parpadeo
            this.DoubleBuffered = true; //El doble búfer hace que el contenido se dibuje en un búfer fuera de
                                        //la pantalla antes de mostrarse en el control, lo que suaviza la transición visual.

            this.ResizeRedraw = true; //Permite que el panel se redibuje automáticamente cada vez que cambia su tamaño. Esto
                                      //asegura que el gradiente o cualquier otro contenido del panel se actualice
                                      //correctamente cuando se redimensiona.

            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true); //Este ajuste optimiza el uso del doble búfer, combinando
                                                                      //la eliminación del parpadeo con un rendimiento mejorado
                                                                      //al reducir la cantidad de repintado innecesario.

            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true); //Desactiva el repintado predeterminado del fondo que ocurre
                                                                     //antes de que se dibuje el contenido.Esto evita un paso
                                                                     //innecesario y reduce el parpadeo.

            this.SetStyle(ControlStyles.UserPaint, true); //Permite que el control se encargue completamente de su propio proceso
                                                          //de dibujo, ignorando el código de dibujo predeterminado del sistema.
                                                          //Esto es necesario para personalizar completamente cómo se pinta el control,
                                                          //como en el caso del gradiente.


            InitializeComponent();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            // Verifica si el ancho o el alto del rectángulo es mayor a 0
            if (this.ClientRectangle.Width > 0 && this.ClientRectangle.Height > 0)
            {
                using (LinearGradientBrush lgb = new LinearGradientBrush(this.ClientRectangle, this.ColorArriba, this.ColorAbajo, this.Angulo))
                {
                    Graphics g = e.Graphics;
                    g.FillRectangle(lgb, this.ClientRectangle);
                }
            }
            // Llama a la implementación base de OnPaint después del dibujo
            base.OnPaint(e);
        }

        private void InitializeComponent()
        {
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(200, 100);
            this.flowLayoutPanel1.TabIndex = 0;
            this.flowLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.flowLayoutPanel1_Paint);
            this.ResumeLayout(false);

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
