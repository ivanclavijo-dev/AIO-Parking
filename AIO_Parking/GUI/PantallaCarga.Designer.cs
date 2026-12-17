namespace AIO_Parking.GUI
{
    partial class PantallaCarga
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PantallaCarga));
            this.timerProgressBar = new System.Windows.Forms.Timer(this.components);
            this.labelCopyright = new System.Windows.Forms.Label();
            this.lblMje = new System.Windows.Forms.Label();
            this.pictureBoxImagen = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelContenedorProgressBar = new System.Windows.Forms.Panel();
            this.panelProgressBar = new AIO_Parking.GUI.PanelGradiente();
            this.timerFadein = new System.Windows.Forms.Timer(this.components);
            this.timerFadeOut = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxImagen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelContenedorProgressBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // timerProgressBar
            // 
            this.timerProgressBar.Interval = 30;
            this.timerProgressBar.Tick += new System.EventHandler(this.timerProgressBar_Tick);
            // 
            // labelCopyright
            // 
            this.labelCopyright.AutoSize = true;
            this.labelCopyright.BackColor = System.Drawing.Color.Transparent;
            this.labelCopyright.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.labelCopyright.ForeColor = System.Drawing.Color.DimGray;
            this.labelCopyright.Location = new System.Drawing.Point(196, 354);
            this.labelCopyright.Name = "labelCopyright";
            this.labelCopyright.Size = new System.Drawing.Size(212, 13);
            this.labelCopyright.TabIndex = 2;
            this.labelCopyright.Text = "COPYRIGHT © DESIGN BY TECHDEV 2024";
            // 
            // lblMje
            // 
            this.lblMje.AutoSize = true;
            this.lblMje.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMje.ForeColor = System.Drawing.Color.DimGray;
            this.lblMje.Location = new System.Drawing.Point(45, 210);
            this.lblMje.Name = "lblMje";
            this.lblMje.Size = new System.Drawing.Size(198, 21);
            this.lblMje.TabIndex = 5;
            this.lblMje.Text = "Estamos preparando todo...";
            // 
            // pictureBoxImagen
            // 
            this.pictureBoxImagen.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pictureBoxImagen.Image = global::AIO_Parking.Properties.Resources.ProgressBar200;
            this.pictureBoxImagen.Location = new System.Drawing.Point(387, 85);
            this.pictureBoxImagen.Name = "pictureBoxImagen";
            this.pictureBoxImagen.Size = new System.Drawing.Size(193, 209);
            this.pictureBoxImagen.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBoxImagen.TabIndex = 6;
            this.pictureBoxImagen.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(49, 108);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(250, 56);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // panelContenedorProgressBar
            // 
            this.panelContenedorProgressBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(236)))), ((int)(((byte)(242)))));
            this.panelContenedorProgressBar.Controls.Add(this.panelProgressBar);
            this.panelContenedorProgressBar.Location = new System.Drawing.Point(49, 243);
            this.panelContenedorProgressBar.Name = "panelContenedorProgressBar";
            this.panelContenedorProgressBar.Size = new System.Drawing.Size(290, 7);
            this.panelContenedorProgressBar.TabIndex = 7;
            // 
            // panelProgressBar
            // 
            this.panelProgressBar.Angulo = 80F;
            this.panelProgressBar.ColorAbajo = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.panelProgressBar.ColorArriba = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(163)))), ((int)(((byte)(217)))));
            this.panelProgressBar.Location = new System.Drawing.Point(0, 0);
            this.panelProgressBar.Name = "panelProgressBar";
            this.panelProgressBar.Size = new System.Drawing.Size(75, 7);
            this.panelProgressBar.TabIndex = 0;
            // 
            // timerFadein
            // 
            this.timerFadein.Interval = 1;
            this.timerFadein.Tick += new System.EventHandler(this.timerFadein_Tick);
            // 
            // timerFadeOut
            // 
            this.timerFadeOut.Interval = 300;
            this.timerFadeOut.Tick += new System.EventHandler(this.timerFadeOut_Tick);
            // 
            // PantallaCarga
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(629, 380);
            this.Controls.Add(this.panelContenedorProgressBar);
            this.Controls.Add(this.pictureBoxImagen);
            this.Controls.Add(this.lblMje);
            this.Controls.Add(this.labelCopyright);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PantallaCarga";
            this.Opacity = 0D;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AIO Parking";
            this.Load += new System.EventHandler(this.PantallaCarga_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxImagen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelContenedorProgressBar.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Timer timerProgressBar;
        private System.Windows.Forms.Label labelCopyright;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblMje;
        private System.Windows.Forms.PictureBox pictureBoxImagen;
        private System.Windows.Forms.Panel panelContenedorProgressBar;
        private PanelGradiente panelProgressBar;
        private System.Windows.Forms.Timer timerFadein;
        private System.Windows.Forms.Timer timerFadeOut;
    }
}