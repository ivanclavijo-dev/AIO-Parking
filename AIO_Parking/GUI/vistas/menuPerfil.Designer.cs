namespace AIO_Parking.GUI.vistas
{
    partial class MenuPerfil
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
            this.iconBtnCerrarSesion = new FontAwesome.Sharp.IconButton();
            this.panelBordeExterno = new System.Windows.Forms.Panel();
            this.panelBordeInterno = new System.Windows.Forms.Panel();
            this.panelBordeExterno.SuspendLayout();
            this.panelBordeInterno.SuspendLayout();
            this.SuspendLayout();
            // 
            // iconBtnCerrarSesion
            // 
            this.iconBtnCerrarSesion.BackColor = System.Drawing.Color.White;
            this.iconBtnCerrarSesion.FlatAppearance.BorderSize = 0;
            this.iconBtnCerrarSesion.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.iconBtnCerrarSesion.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.Control;
            this.iconBtnCerrarSesion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconBtnCerrarSesion.Font = new System.Drawing.Font("Quicksand SemiBold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconBtnCerrarSesion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(131)))), ((int)(((byte)(132)))), ((int)(((byte)(153)))));
            this.iconBtnCerrarSesion.IconChar = FontAwesome.Sharp.IconChar.SignOut;
            this.iconBtnCerrarSesion.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(131)))), ((int)(((byte)(132)))), ((int)(((byte)(153)))));
            this.iconBtnCerrarSesion.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconBtnCerrarSesion.IconSize = 24;
            this.iconBtnCerrarSesion.Location = new System.Drawing.Point(0, 0);
            this.iconBtnCerrarSesion.Name = "iconBtnCerrarSesion";
            this.iconBtnCerrarSesion.Padding = new System.Windows.Forms.Padding(30, 0, 0, 0);
            this.iconBtnCerrarSesion.Size = new System.Drawing.Size(247, 50);
            this.iconBtnCerrarSesion.TabIndex = 16;
            this.iconBtnCerrarSesion.Text = "Cerrar Sesión";
            this.iconBtnCerrarSesion.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconBtnCerrarSesion.UseVisualStyleBackColor = false;
            this.iconBtnCerrarSesion.MouseClick += new System.Windows.Forms.MouseEventHandler(this.iconBtnCerrarSesion_MouseClick);
            // 
            // panelBordeExterno
            // 
            this.panelBordeExterno.BackColor = System.Drawing.Color.Gainsboro;
            this.panelBordeExterno.Controls.Add(this.panelBordeInterno);
            this.panelBordeExterno.Location = new System.Drawing.Point(0, 0);
            this.panelBordeExterno.Name = "panelBordeExterno";
            this.panelBordeExterno.Size = new System.Drawing.Size(250, 52);
            this.panelBordeExterno.TabIndex = 18;
            // 
            // panelBordeInterno
            // 
            this.panelBordeInterno.BackColor = System.Drawing.Color.White;
            this.panelBordeInterno.Controls.Add(this.iconBtnCerrarSesion);
            this.panelBordeInterno.Location = new System.Drawing.Point(1, 1);
            this.panelBordeInterno.Name = "panelBordeInterno";
            this.panelBordeInterno.Size = new System.Drawing.Size(248, 50);
            this.panelBordeInterno.TabIndex = 18;
            // 
            // MenuPerfil
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(250, 52);
            this.ControlBox = false;
            this.Controls.Add(this.panelBordeExterno);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MenuPerfil";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "menuPerfil";
            this.panelBordeExterno.ResumeLayout(false);
            this.panelBordeInterno.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private FontAwesome.Sharp.IconButton iconBtnCerrarSesion;
        private System.Windows.Forms.Panel panelBordeExterno;
        private System.Windows.Forms.Panel panelBordeInterno;
    }
}