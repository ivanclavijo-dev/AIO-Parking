using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AIO_Parking.GUI
{
    class PictureBoxCircular : PictureBox
    {
        //Campos para la apariencia
        private int tamañoBorde = 2;
        private Color colorBorde = Color.RoyalBlue;
        private Color colorBorde2 = Color.HotPink;
        private DashStyle estiloLineaBorde = DashStyle.Solid;
        private DashCap estiloCapBorde = DashCap.Flat;
        private float anguloGradiente = 50F;

        //Constructores
        public PictureBoxCircular()
        {
            this.Size = new Size(100, 100);
            this.SizeMode = PictureBoxSizeMode.CenterImage;

        }

        //Propiedades modificables

        [Category("Propiedades Personalizadas")]
        public int TamañoBorde
        {
            get
            {
                return tamañoBorde;
            }

            set
            {
                tamañoBorde = value;
                //Usamos el método invalidate para repintar el control y actualizar la apariencia
                this.Invalidate();
            }
        }

        [Category("Propiedades Personalizadas")]
        public Color ColorBorde
        {
            get
            {
                return colorBorde;
            }

            set
            {
                colorBorde = value;
                this.Invalidate();
            }
        }

        [Category("Propiedades Personalizadas")]
        public Color ColorBorde2
        {
            get
            {
                return colorBorde2;
            }

            set
            {
                colorBorde2 = value;
                this.Invalidate();
            }
        }

        [Category("Propiedades Personalizadas")]
        public DashStyle EstiloLineaBorde
        {
            get
            {
                return estiloLineaBorde;
            }

            set
            {
                estiloLineaBorde = value;
                this.Invalidate();
            }
        }

        [Category("Propiedades Personalizadas")]
        public DashCap EstiloCapBorde
        {
            get
            {
                return estiloCapBorde;
            }

            set
            {
                estiloCapBorde = value;
                this.Invalidate();
            }
        }

        [Category("Propiedades Personalizadas")]
        public float AnguloGradiente
        {
            get
            {
                return anguloGradiente;
            }

            set
            {
                anguloGradiente = value;
                this.Invalidate();
            }
        }


        //Anularemos el métodos para que el cuadro de imagen tenga el mismo ancho y largo
        //y forme el círculo perfecto
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            //Cada vez que el control cambie de tamaño, establecemos
            //establecemos un nuevo tamaño con el mismo ancho y alto
            this.Size = new Size(this.Width, this.Width);
        }



        //Anulamos el evento OnPaint para crear nuestra propia apariencia personalizada
        protected override void OnPaint(PaintEventArgs pe)
        {
            base.OnPaint(pe);
            //Campos necesarios para realizar los dibujos
            //definimos un campo para el objeto de gráfico
            //que lo obtenemos de la propiedad gráfico de la pintura
            var graph = pe.Graphics;

            //luego generamos un rectangulo suavizado del contorno del control
            //eliminando el borde en tiempo de diseño
            var suavizadoContornoRectangulo = Rectangle.Inflate(this.ClientRectangle, -1, -1);


            //acá definimos otro rectángulo para las dimensiones del borde
            var bordeRectangulo = Rectangle.Inflate(suavizadoContornoRectangulo, -tamañoBorde, -tamañoBorde);


            //definimos el tamaño del suavizado del borde
            var tamañoSuavizado = tamañoBorde > 0 ? tamañoBorde * 3 : 1;

            //creamos un objeto para el degradado del borde
            using (var colorBordeGradiente = new LinearGradientBrush(bordeRectangulo, colorBorde, colorBorde2, AnguloGradiente))

            //Creamos un objeto de ruta de control para los gráficos
            using (var rutaRegion = new GraphicsPath())
            using (var penSuavizado = new Pen(BackColor, tamañoSuavizado))
            using (var penBorde = new Pen(colorBordeGradiente, tamañoBorde))
            {
                //Asignamos el estilo de línea
                penBorde.DashStyle = EstiloLineaBorde;
                penBorde.DashCap = EstiloCapBorde;
                rutaRegion.AddEllipse(suavizadoContornoRectangulo);
                this.Region = new Region(rutaRegion);
                graph.SmoothingMode = SmoothingMode.AntiAlias;



                //Dibujo del pictureBox
                graph.DrawEllipse(penSuavizado, suavizadoContornoRectangulo);
                if (tamañoBorde > 0)
                    graph.DrawEllipse(penBorde, bordeRectangulo);

            }


        }
    }
}
