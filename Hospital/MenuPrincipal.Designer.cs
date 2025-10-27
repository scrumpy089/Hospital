namespace Hospital
{
    partial class MenuPrincipal
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnClickThis = new System.Windows.Forms.Button();
            this.backToHome = new System.Windows.Forms.PictureBox();
            this.Logo = new System.Windows.Forms.PictureBox();
            this.personalMedico = new System.Windows.Forms.Button();
            this.asistente = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.backToHome)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Logo)).BeginInit();
            this.SuspendLayout();
            // 
            // btnClickThis
            // 
            this.btnClickThis.Location = new System.Drawing.Point(153, 125);
            this.btnClickThis.Name = "btnClickThis";
            this.btnClickThis.Size = new System.Drawing.Size(116, 258);
            this.btnClickThis.TabIndex = 0;
            this.btnClickThis.Text = "GERENTE";
            this.btnClickThis.UseVisualStyleBackColor = true;
            this.btnClickThis.Click += new System.EventHandler(this.btnClickThis_Click);
            // 
            // backToHome
            // 
            this.backToHome.Image = global::Hospital.Properties.Resources.Polygon_1;
            this.backToHome.Location = new System.Drawing.Point(25, 404);
            this.backToHome.Name = "backToHome";
            this.backToHome.Size = new System.Drawing.Size(49, 34);
            this.backToHome.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.backToHome.TabIndex = 4;
            this.backToHome.TabStop = false;
            this.backToHome.Click += new System.EventHandler(this.backToHome_Click);
            // 
            // Logo
            // 
            this.Logo.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.Logo.BackColor = System.Drawing.SystemColors.Control;
            this.Logo.Image = global::Hospital.Properties.Resources.Cuidar__1c;
            this.Logo.Location = new System.Drawing.Point(25, 27);
            this.Logo.Name = "Logo";
            this.Logo.Size = new System.Drawing.Size(131, 61);
            this.Logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Logo.TabIndex = 1;
            this.Logo.TabStop = false;
            // 
            // personalMedico
            // 
            this.personalMedico.Location = new System.Drawing.Point(345, 125);
            this.personalMedico.Name = "personalMedico";
            this.personalMedico.Size = new System.Drawing.Size(116, 258);
            this.personalMedico.TabIndex = 5;
            this.personalMedico.Text = "PERSONAL MEDICO";
            this.personalMedico.UseVisualStyleBackColor = true;
            this.personalMedico.Click += new System.EventHandler(this.personalMedico_Click);
            // 
            // asistente
            // 
            this.asistente.Location = new System.Drawing.Point(539, 125);
            this.asistente.Name = "asistente";
            this.asistente.Size = new System.Drawing.Size(116, 258);
            this.asistente.TabIndex = 6;
            this.asistente.Text = "ASISTENTE";
            this.asistente.UseVisualStyleBackColor = true;
            // 
            // MenuPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.asistente);
            this.Controls.Add(this.personalMedico);
            this.Controls.Add(this.backToHome);
            this.Controls.Add(this.Logo);
            this.Controls.Add(this.btnClickThis);
            this.Name = "MenuPrincipal";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.backToHome)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Logo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnClickThis;
        private System.Windows.Forms.PictureBox Logo;
        private System.Windows.Forms.PictureBox backToHome;
        private System.Windows.Forms.Button personalMedico;
        private System.Windows.Forms.Button asistente;
    }
}

