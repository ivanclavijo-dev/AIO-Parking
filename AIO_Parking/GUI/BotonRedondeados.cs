using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AIO_Parking.GUI
{
    public class BotonRedondeados : Button
    {
        //Campos
        private int tamañoBorde = 0;
        private int radioBorde = 40;
        private Color colorBorde = Color.PaleVioletRed;
        private Image icono = null;
        // private ContentAlignment iconoAlineacion = ContentAlignment.MiddleLeft;

        //Propiedades personalizadas para mi control de Botón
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
                this.Invalidate();

            }
        }

        [Category("Propiedades Personalizadas")]
        public int RadioBorde
        {
            get
            {
                return radioBorde;

            }

            set
            {
                radioBorde = value;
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
        public Color BackgroundColor
        {
            get
            {
                return this.BackColor;
            }

            set
            {
                this.BackColor = value;
            }
        }

        [Category("Propiedades Personalizadas")]
        public Color TextColor
        {
            get
            {
                return this.ForeColor;
            }

            set
            {
                this.ForeColor = value;
            }
        }
        [Category("Propiedades Personalizadas")]
        public Image Icono
        {
            get { return icono; }
            set
            {
                icono = value;
                this.Invalidate();
            }
        }






        //Constructor con propiedades predeterminadas
        public BotonRedondeados()
        {
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.Size = new Size(150, 40);
            this.BackColor = Color.MediumAquamarine;
            this.ForeColor = Color.White;
            this.Resize += new EventHandler(Button_Resize);

        }

        //Restricción que evita que se deforme el botón
        private void Button_Resize(object sender, EventArgs e)
        {
            if (radioBorde > this.Height)
                radioBorde = this.Height;
        }

        //Método privado para obtener la ruta de gráfico para el diseño del botón con radio de borde personalizable
        private GraphicsPath GetFigurePath(RectangleF rect, float radio)
        {
            //Creamos un objeto ruta de Gráfico
            GraphicsPath path = new GraphicsPath();

            //Iniciamos la figura de la ruta
            path.StartFigure();

            //Agregamos un arco en el eje inicial del rectángulo del tamaño igual al radio, comenzando en un ángulo de 180 grados, con un rango de recorrida de 90 grados. 
            path.AddArc(rect.X, rect.Y, radio, radio, 180, 90);

            //Agregamos otro arco en la esquina superior derecha
            path.AddArc(rect.Width - radio, rect.Y, radio, radio, 270, 90);

            //Agregamos otro arco en la esquina inferior derecha 
            path.AddArc(rect.Width - radio, rect.Height - radio, radio, radio, 0, 90);

            //Finalmente, para cerrar el botón dibujamos el útlimo arco en la esquina inferior izquierda
            path.AddArc(rect.X, rect.Height - radio, radio, radio, 90, 90);

            //Cerramos la ruta de la figura
            path.CloseFigure();

            //Retornamos la ruta de gráficos
            return path;
        }

        //Anularemos el evento pintura de botón para ampliar la funcionalidad

        protected override void OnPaint(PaintEventArgs pevent)
        {
            base.OnPaint(pevent);
            pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias; //suavizamos el color del botón

            //Creamos un objeto de valor flotante para la superficie exterior del botón
            RectangleF rectSuperficie = new RectangleF(0, 0, this.Width, this.Height);

            //Creamos un segundo rectángulo para el borde del botón, de menor dimensión
            RectangleF rectBorde = new RectangleF(1, 1, this.Width - 0.8F, this.Height);


            //Si el radio del borde del botón es > 2, será un botón redondeado sino será un cuadrado normal.
            if (radioBorde > 2) //Botón redondeado
            {
                //usamos la declaración 'using' para crear el objeto rutaSuperficie para la superficie del botón mediante el método obtener ruta de figura
                //Este método requiere dos paramentros, un rectángulo y un valor para el radio.
                //Tomamos el rectángulo creado anteriormente y el campo radio del borde.
                using (GraphicsPath rutaSuperficie = GetFigurePath(rectSuperficie, radioBorde))

                //Hacemos lo mismo para la ruta del borde en el que enviamos como parámetros el rectángulo borde rectBorde y el campo radio del borde restando 1  
                using (GraphicsPath rutaBorde = GetFigurePath(rectBorde, radioBorde - 1f))

                //Creamos un objeto boligrafo para la superficio del botón del mismo color de fondo que su contenedor con un grosor de 2.
                using (Pen penSuperficie = new Pen(this.Parent.BackColor, 2))

                //Creamos el objeto boligrafo borde para el borde del botón con el color del borde y tamaño de borde definido.
                using (Pen penBorde = new Pen(colorBorde, tamañoBorde))
                //Usamos using para que se deshaga de los objetos correctamente
                {
                    //Establecemos la alineación del bolígrafo borde en inset
                    penBorde.Alignment = PenAlignment.Inset;

                    //Establecemos una nueva región para el botón definidio en el objeto ruta gráfico superficie
                    //Esto es para la superficie del botón
                    this.Region = new Region(rutaSuperficie);

                    //Dibujamos la superficie del borde para un resultado HD
                    pevent.Graphics.DrawPath(penSuperficie, rutaSuperficie);

                    //Borde del botón                   
                    if (tamañoBorde >= 1)

                        //Dibujamos el control del borde
                        pevent.Graphics.DrawPath(penBorde, rutaBorde);

                }
            }
            else //Botón normal rectángulo
            {
                //Ahora vamos a darle la forma rectangular al botón, la superficie del botón.
                //Establecemos la región del botón con las dimensiones predeterminada, usando los valores establecidos en el objeto rectángulo de la superficie
                this.Region = new Region(rectSuperficie);

                //Dibujamos el borde del botón
                if (tamañoBorde >= 1)
                {
                    //Creamos un objeto bolígrafo y dibujamos un rectángulo
                    using (Pen penBorde = new Pen(colorBorde, tamañoBorde))
                    {
                        penBorde.Alignment = PenAlignment.Inset;
                        pevent.Graphics.DrawRectangle(penBorde, 0, 0, this.Width - 1, this.Height - 1);
                    }
                }
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {

            base.OnHandleCreated(e);
            this.Parent.BackColorChanged += new EventHandler(Container_BackColorChanged);
        }

        //Con este método volvemos a dibujar el botón para que actualice la apariencia por si llega a cambiar el color del formulario.
        private void Container_BackColorChanged(object sender, EventArgs e)
        {
            if (this.DesignMode)
                this.Invalidate();
        }
    }

}