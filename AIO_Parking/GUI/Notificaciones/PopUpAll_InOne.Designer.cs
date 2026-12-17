namespace AIO_Parking.GUI.Notificaciones
{
    partial class PopUpAll_InOne
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.timerEfectoAnimadopanelProgressBarPersonalizado = new System.Windows.Forms.Timer(this.components);
            this.timerEfectoDesplazamientoHaciaArriba = new System.Windows.Forms.Timer(this.components);
            this.panelNotificacion = new System.Windows.Forms.Panel();
            this.panelcontenedorProgressBar = new System.Windows.Forms.Panel();
            this.panelProgressBarPersonalizado = new System.Windows.Forms.Panel();
            this.lblMensajeAlerta = new System.Windows.Forms.Label();
            this.lblTipoAlerta = new System.Windows.Forms.Label();
            this.pictureBoxIconoAlerta = new System.Windows.Forms.PictureBox();
            this.panelBorde = new System.Windows.Forms.Panel();
            this.panelNotificacion.SuspendLayout();
            this.panelcontenedorProgressBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxIconoAlerta)).BeginInit();
            this.panelBorde.SuspendLayout();
            this.SuspendLayout();
            // 
            // timerEfectoAnimadopanelProgressBarPersonalizado
            // 
            this.timerEfectoAnimadopanelProgressBarPersonalizado.Interval = 12;
            this.timerEfectoAnimadopanelProgressBarPersonalizado.Tick += new System.EventHandler(this.timerEfectoAnimadopanelProgressBarPersonalizado_Tick);
            // 
            // timerEfectoDesplazamientoHaciaArriba
            // 
            this.timerEfectoDesplazamientoHaciaArriba.Interval = 25;
            this.timerEfectoDesplazamientoHaciaArriba.Tick += new System.EventHandler(this.timerEfectoDesplazamientoHaciaArriba_Tick);
            // 
            // panelNotificacion
            // 
            this.panelNotificacion.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelNotificacion.Controls.Add(this.panelcontenedorProgressBar);
            this.panelNotificacion.Controls.Add(this.lblMensajeAlerta);
            this.panelNotificacion.Controls.Add(this.lblTipoAlerta);
            this.panelNotificacion.Controls.Add(this.pictureBoxIconoAlerta);
            this.panelNotificacion.Location = new System.Drawing.Point(1, 1);
            this.panelNotificacion.Name = "panelNotificacion";
            this.panelNotificacion.Size = new System.Drawing.Size(330, 60);
            this.panelNotificacion.TabIndex = 2;
            // 
            // panelcontenedorProgressBar
            // 
            this.panelcontenedorProgressBar.BackColor = System.Drawing.Color.Transparent;
            this.panelcontenedorProgressBar.Controls.Add(this.panelProgressBarPersonalizado);
            this.panelcontenedorProgressBar.Location = new System.Drawing.Point(0, 53);
            this.panelcontenedorProgressBar.Name = "panelcontenedorProgressBar";
            this.panelcontenedorProgressBar.Size = new System.Drawing.Size(330, 6);
            this.panelcontenedorProgressBar.TabIndex = 5;
            // 
            // panelProgressBarPersonalizado
            // 
            this.panelProgressBarPersonalizado.AutoSize = true;
            this.panelProgressBarPersonalizado.BackColor = System.Drawing.Color.Transparent;
            this.panelProgressBarPersonalizado.Location = new System.Drawing.Point(0, 0);
            this.panelProgressBarPersonalizado.Name = "panelProgressBarPersonalizado";
            this.panelProgressBarPersonalizado.Size = new System.Drawing.Size(5, 6);
            this.panelProgressBarPersonalizado.TabIndex = 3;
            // 
            // lblMensajeAlerta
            // 
            this.lblMensajeAlerta.AutoSize = true;
            this.lblMensajeAlerta.BackColor = System.Drawing.Color.Transparent;
            this.lblMensajeAlerta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblMensajeAlerta.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMensajeAlerta.Location = new System.Drawing.Point(70, 30);
            this.lblMensajeAlerta.Name = "lblMensajeAlerta";
            this.lblMensajeAlerta.Size = new System.Drawing.Size(51, 15);
            this.lblMensajeAlerta.TabIndex = 4;
            this.lblMensajeAlerta.Text = "Mensaje";
            // 
            // lblTipoAlerta
            // 
            this.lblTipoAlerta.AutoSize = true;
            this.lblTipoAlerta.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoAlerta.Location = new System.Drawing.Point(70, 10);
            this.lblTipoAlerta.Name = "lblTipoAlerta";
            this.lblTipoAlerta.Size = new System.Drawing.Size(39, 20);
            this.lblTipoAlerta.TabIndex = 1;
            this.lblTipoAlerta.Text = "Tipo";
            // 
            // pictureBoxIconoAlerta
            // 
            this.pictureBoxIconoAlerta.Location = new System.Drawing.Point(30, 14);
            this.pictureBoxIconoAlerta.Name = "pictureBoxIconoAlerta";
            this.pictureBoxIconoAlerta.Size = new System.Drawing.Size(28, 28);
            this.pictureBoxIconoAlerta.TabIndex = 0;
            this.pictureBoxIconoAlerta.TabStop = false;
            // 
            // panelBorde
            // 
            this.panelBorde.BackColor = System.Drawing.Color.DimGray;
            this.panelBorde.Controls.Add(this.panelNotificacion);
            this.panelBorde.Location = new System.Drawing.Point(0, 0);
            this.panelBorde.Name = "panelBorde";
            this.panelBorde.Size = new System.Drawing.Size(332, 62);
            this.panelBorde.TabIndex = 6;
            // 
            // PopUpAll_InOne
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(332, 62);
            this.ControlBox = false;
            this.Controls.Add(this.panelBorde);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Movable = false;
            this.Name = "PopUpAll_InOne";
            this.Resizable = false;
            this.ShadowType = MetroFramework.Forms.MetroForm.MetroFormShadowType.None;
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Style = MetroFramework.MetroColorStyle.White;
            this.TransparencyKey = System.Drawing.Color.Transparent;
            this.panelNotificacion.ResumeLayout(false);
            this.panelNotificacion.PerformLayout();
            this.panelcontenedorProgressBar.ResumeLayout(false);
            this.panelcontenedorProgressBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxIconoAlerta)).EndInit();
            this.panelBorde.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Timer timerEfectoAnimadopanelProgressBarPersonalizado;
        private System.Windows.Forms.Timer timerEfectoDesplazamientoHaciaArriba;
        private System.Windows.Forms.Panel panelNotificacion;
        private System.Windows.Forms.PictureBox pictureBoxIconoAlerta;
        private System.Windows.Forms.Label lblTipoAlerta;
        private System.Windows.Forms.Label lblMensajeAlerta;
        private System.Windows.Forms.Panel panelProgressBarPersonalizado;
        private System.Windows.Forms.Panel panelcontenedorProgressBar;
        private System.Windows.Forms.Panel panelBorde;
    }
}