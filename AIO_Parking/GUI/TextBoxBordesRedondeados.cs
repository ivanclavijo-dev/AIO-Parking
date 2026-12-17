using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AIO_Parking.GUI.controles
{

    [DefaultEvent("_TextChanged")]
    public partial class TextBoxBordesRedondeados : UserControl
    {

        //Campos
        private Color colorBorde = Color.MediumSlateBlue;
        private int tamañoBorde = 2;
        private bool estiloLinea = false;
        private Color bordeFocusColor = Color.HotPink;
        private bool isFocused = false;
        private int radioBorde = 0;
        private Color marcadorPosicionColor = Color.DarkGray;
        private string marcadorPosicionTexto = "";
        private bool isMarcadorPosicion = false;
        private bool isPasswordChar = false;


        public TextBoxBordesRedondeados()
        {
            InitializeComponent();
        }

        //Eventos
        public event EventHandler _TextChanged;


        //Propiedades personalizadas para modificar nuestro control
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
                if (value >= 0)
                {
                    radioBorde = value;
                    this.Invalidate();
                }

            }
        }

        [Category("Propiedades Personalizadas")]
        public bool EstiloLinea
        {
            get
            {
                return estiloLinea;
            }

            set
            {
                estiloLinea = value;
                this.Invalidate();
            }
        }

        [Category("Propiedades Personalizadas")]
        //Propiedad para la contraseña
        public bool PasswordChar
        {
            get
            {
                return textBox1.UseSystemPasswordChar;
            }

            set
            {
                textBox1.UseSystemPasswordChar = value;
            }
        }
        //-----------------------------------

        [Category("Propiedades Personalizadas")]
        public bool Multilinea
        {
            get
            {
                return textBox1.Multiline;
            }

            set
            {
                textBox1.Multiline = value;
            }
        }


        [Category("Propiedades Personalizadas")]
        public override Color BackColor
        {
            get
            {
                return base.BackColor;
            }

            set
            {
                base.BackColor = value;
                textBox1.BackColor = value;
            }
        }


        [Category("Propiedades Personalizadas")]
        public override Color ForeColor
        {
            get
            {
                return base.ForeColor;
            }

            set
            {
                base.ForeColor = value;
                textBox1.ForeColor = value;
            }
        }

        [Category("Propiedades Personalizadas")]
        public override Font Font
        {
            get
            {
                return base.Font;
            }

            set
            {
                base.Font = value;
                textBox1.Font = value;
                //Llamamos al método para el control de la altura, así este se adapta
                if (this.DesignMode)
                    ActualizarAlturaControl();
            }
        }

        [Category("Propiedades Personalizadas")]
        public string Textos //Creamos una propiedad similar a la de Text ya que sino genera
                             //inconvenientes
        {
            get
            {
                return textBox1.Text;
            }

            set
            {
                textBox1.Text = value;
            }
        }

        [Category("Propiedades Personalizadas")]
        public Color BordeFocusColor
        {
            get
            {
                return bordeFocusColor;
            }

            set
            {
                bordeFocusColor = value;
            }
        }


        [Category("Propiedades Personalizadas")]
        public Color MarcadorPosicionColor
        {
            get { return marcadorPosicionColor; }
            set
            {
                marcadorPosicionColor = value;
                if (isMarcadorPosicion)
                    textBox1.ForeColor = value;
            }
        }


        [Category("Propiedades Personalizadas")]
        public string MarcadorPosicionTexto
        {
            get { return marcadorPosicionTexto; }
            set
            {
                marcadorPosicionTexto = value;
                textBox1.Text = "";
                EstablecerMarcadorPosicion();
            }
        }

        //-------- FIN DE LAS PROPIEDADES ---------


        //Método para establecer el marcador de posición.
        private void EstablecerMarcadorPosicion()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) && marcadorPosicionTexto != "")
            {
                isMarcadorPosicion = true;
                textBox1.Text = marcadorPosicionTexto;
                textBox1.ForeColor = marcadorPosicionColor;
                if (isPasswordChar)
                    textBox1.UseSystemPasswordChar = false;
            }
        }

        //Método para remover el marcador de posición.
        private void RemoverMarcadorPosicion()
        {
            if (isMarcadorPosicion && marcadorPosicionTexto != "")
            {
                isMarcadorPosicion = false;
                textBox1.Text = "";
                textBox1.ForeColor = this.ForeColor;
                if (isPasswordChar)
                    textBox1.UseSystemPasswordChar = true;
            }
        }

        //Métodos para sobreescribir
        protected override void OnPaint(PaintEventArgs e)
        {

            base.OnPaint(e);
            Graphics graphic = e.Graphics;

            if (radioBorde > 1) //Textbox redondeados
            {

                //Campos
                var rectBordeSuavizado = this.ClientRectangle;
                var rectBorde = Rectangle.Inflate(rectBordeSuavizado, -tamañoBorde, -tamañoBorde);
                int tamañoSuavizado = tamañoBorde > 0 ? tamañoBorde : 1;

                using (GraphicsPath rutaBordeSuavizado = GetFigurePath(rectBordeSuavizado, radioBorde))
                using (GraphicsPath rutaBorde = GetFigurePath(rectBorde, radioBorde - tamañoBorde))
                using (Pen penBordeSuavizado = new Pen(this.Parent.BackColor, tamañoSuavizado))
                using (Pen penBorde = new Pen(colorBorde, tamañoBorde))
                {
                    //Dibujo de la región
                    this.Region = new Region(rutaBordeSuavizado); //Establecemos la región redondeada para el control de usuario
                    if (radioBorde > 15) EstablecerTextBoxRegionRedondeada(); //Establecer la región redondeada del componente TextBox
                    graphic.SmoothingMode = SmoothingMode.AntiAlias;
                    penBorde.Alignment = System.Drawing.Drawing2D.PenAlignment.Center;
                    if (isFocused) penBorde.Color = bordeFocusColor;

                    if (estiloLinea) // Estilo línea subrayado
                    {
                        //Dibujo del borde suavizado
                        graphic.DrawPath(penBordeSuavizado, rutaBordeSuavizado);

                        //Dibujar borde
                        graphic.SmoothingMode = SmoothingMode.None;

                        graphic.DrawLine(penBorde, 0, this.Height - 1, this.Width, this.Height - 1);
                    }
                    else //estilo línea normal o rectangular
                    {
                        //Dibujo del borde suavizado
                        graphic.DrawPath(penBordeSuavizado, rutaBordeSuavizado);

                        //Dibujar borde
                        graphic.DrawPath(penBorde, rutaBorde);
                    }
                }
            }
            else
            {
                //dibujamos los bordes
                using (Pen penBorde = new Pen(ColorBorde, tamañoBorde))
                {
                    //Dibujo de la región
                    this.Region = new Region(this.ClientRectangle);
                    penBorde.Alignment = System.Drawing.Drawing2D.PenAlignment.Inset;
                    if (isFocused) penBorde.Color = bordeFocusColor;

                    if (estiloLinea) // Estilo línea subrayado

                        graphic.DrawLine(penBorde, 0, this.Height - 1, this.Width, this.Height - 1);

                    else //estilo línea normal o rectangular

                        graphic.DrawRectangle(penBorde, 0, 0, this.Width - 0.5F, this.Height - 0.5F);

                }

            }
        }


        //----- MÉTODOS -------
        //Método privado para obtener la ruta de gráfico para el diseño del botón con radio de borde personalizable
        //Ruta para crear borde redondeados
        private GraphicsPath GetFigurePath(Rectangle rect, int radio)
        {
            //Creamos un objeto ruta de Gráfico
            GraphicsPath ruta = new GraphicsPath();
            float curvaTamaño = radio * 2F;

            //Iniciamos la figura de la ruta
            ruta.StartFigure();

            //Agregamos un arco en el eje inicial del rectángulo del tamaño igual al radio, comenzando en un ángulo de 180 grados, con un rango de recorrida de 90 grados. 
            ruta.AddArc(rect.X, rect.Y, curvaTamaño, curvaTamaño, 180, 90);

            //Agregamos otro arco en la esquina superior derecha
            ruta.AddArc(rect.Right - curvaTamaño, rect.Y, curvaTamaño, curvaTamaño, 270, 90);

            //Agregamos otro arco en la esquina inferior derecha 
            ruta.AddArc(rect.Right - curvaTamaño, rect.Bottom - curvaTamaño, curvaTamaño, curvaTamaño, 0, 90);

            //Finalmente, para cerrar el botón dibujamos el útlimo arco en la esquina inferior izquierda
            ruta.AddArc(rect.X, rect.Bottom - curvaTamaño, curvaTamaño, curvaTamaño, 90, 90);

            //Cerramos la ruta de la figura
            ruta.CloseFigure();

            //Retornamos la ruta de gráficos
            return ruta;
        }


        //Método para anular el resize del textBox y el control de usuario. Acá nos permite actualizarlo
        //y redimensionarlo adecuadamente
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (this.DesignMode) //reduce el costo del tiempo de ejecución 
                ActualizarAlturaControl();
        }

        //Método que se encarga de establecer la altura adecuada para el control de usuario, en este caso 
        //el textBoxRedondeado y cuadro de texto (textBox1). Aemás restringe el cambio de altura
        //cuando el cuadro de texto no es multilínea (textBox1.Multiline=false).
        private void ActualizarAlturaControl()
        {
            if (textBox1.Multiline == false)
            {
                int txtHeight = TextRenderer.MeasureText("Texto", this.Font).Height + 1;
                textBox1.Multiline = true;
                textBox1.MinimumSize = new Size(0, txtHeight);
                textBox1.Multiline = false;
                this.Height = textBox1.Height + this.Padding.Top + this.Padding.Bottom;
            }
        }


        //Establece el dato adecuado en tiempo de ejecución dando el toque final
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ActualizarAlturaControl();
        }

        //-----------------------------------------

        //Método para establecer la región redondeada del TextBox interno.
        private void EstablecerTextBoxRegionRedondeada()
        {
            GraphicsPath rutaTexto;

            if (Multilinea)
            {
                rutaTexto = GetFigurePath(textBox1.ClientRectangle, radioBorde - tamañoBorde);
                textBox1.Region = new Region(rutaTexto);
            }
            else
            {
                rutaTexto = GetFigurePath(textBox1.ClientRectangle, radioBorde * 2);
                textBox1.Region = new Region(rutaTexto);
            }
            rutaTexto.Dispose();
        }



        //Creamos los Eventos
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (_TextChanged != null)
                _TextChanged.Invoke(sender, e);
        }

        private void textBox1_Click(object sender, EventArgs e)
        {
            this.OnClick(e);
        }

        private void textBox1_MouseEnter(object sender, EventArgs e)
        {
            this.OnMouseEnter(e);
        }

        private void textBox1_MouseLeave(object sender, EventArgs e)
        {
            this.OnMouseLeave(e);
        }

        private void textBox1_MouseClick(object sender, MouseEventArgs e)
        {
            this.OnMouseClick(e);
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            this.OnEnter(e);
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            this.OnLeave(e);
        }

        private void textBox1_Validated(object sender, EventArgs e)
        {
            this.OnValidated(e);
        }

        private void textBox1_Validating(object sender, CancelEventArgs e)
        {
            this.OnValidating(e);
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.OnKeyPress(e);
        }

        private void textBox1_KeyUp(object sender, KeyEventArgs e)
        {
            this.OnKeyUp(e);
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            this.OnKeyDown(e);
        }

    }
}


