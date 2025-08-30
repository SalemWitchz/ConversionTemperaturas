namespace ConversionTemperaturas
{
    partial class Form1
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
            this.lbTemp = new System.Windows.Forms.Label();
            this.lbKel = new System.Windows.Forms.Label();
            this.lbCel = new System.Windows.Forms.Label();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.tbKelvin = new System.Windows.Forms.TextBox();
            this.tbFahrenheit = new System.Windows.Forms.TextBox();
            this.lbFah = new System.Windows.Forms.Label();
            this.tbCelsius = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lbTemp
            // 
            this.lbTemp.AutoSize = true;
            this.lbTemp.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTemp.Location = new System.Drawing.Point(265, 22);
            this.lbTemp.Name = "lbTemp";
            this.lbTemp.Size = new System.Drawing.Size(229, 37);
            this.lbTemp.TabIndex = 0;
            this.lbTemp.Text = "Temperaturas";
            this.lbTemp.Click += new System.EventHandler(this.label1_Click);
            // 
            // lbKel
            // 
            this.lbKel.AutoSize = true;
            this.lbKel.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbKel.Location = new System.Drawing.Point(167, 164);
            this.lbKel.Name = "lbKel";
            this.lbKel.Size = new System.Drawing.Size(85, 31);
            this.lbKel.TabIndex = 1;
            this.lbKel.Text = "Kelvin";
            // 
            // lbCel
            // 
            this.lbCel.AutoSize = true;
            this.lbCel.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCel.Location = new System.Drawing.Point(168, 215);
            this.lbCel.Name = "lbCel";
            this.lbCel.Size = new System.Drawing.Size(94, 31);
            this.lbCel.TabIndex = 2;
            this.lbCel.Text = "Celcius";
            this.lbCel.Click += new System.EventHandler(this.label3_Click);
            // 
            // btnCalcular
            // 
            this.btnCalcular.Font = new System.Drawing.Font("Microsoft JhengHei UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalcular.Location = new System.Drawing.Point(177, 333);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(113, 41);
            this.btnCalcular.TabIndex = 3;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Microsoft YaHei UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(332, 333);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(109, 41);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "Limpiar";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // tbKelvin
            // 
            this.tbKelvin.Location = new System.Drawing.Point(307, 169);
            this.tbKelvin.Name = "tbKelvin";
            this.tbKelvin.Size = new System.Drawing.Size(100, 26);
            this.tbKelvin.TabIndex = 5;
            this.tbKelvin.TextChanged += new System.EventHandler(this.tbKelvin_TextChanged);
            // 
            // tbFahrenheit
            // 
            this.tbFahrenheit.Location = new System.Drawing.Point(307, 118);
            this.tbFahrenheit.Name = "tbFahrenheit";
            this.tbFahrenheit.Size = new System.Drawing.Size(100, 26);
            this.tbFahrenheit.TabIndex = 6;
            this.tbFahrenheit.TextChanged += new System.EventHandler(this.tbFahrenheit_TextChanged);
            // 
            // lbFah
            // 
            this.lbFah.AutoSize = true;
            this.lbFah.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFah.Location = new System.Drawing.Point(167, 118);
            this.lbFah.Name = "lbFah";
            this.lbFah.Size = new System.Drawing.Size(134, 31);
            this.lbFah.TabIndex = 7;
            this.lbFah.Text = "Fahrenheit";
            this.lbFah.Click += new System.EventHandler(this.lbFah_Click);
            // 
            // tbCelsius
            // 
            this.tbCelsius.Location = new System.Drawing.Point(307, 220);
            this.tbCelsius.Name = "tbCelsius";
            this.tbCelsius.Size = new System.Drawing.Size(100, 26);
            this.tbCelsius.TabIndex = 8;
            this.tbCelsius.TextChanged += new System.EventHandler(this.tbCelsius_TextChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.BackgroundImage = global::ConversionTemperaturas.Properties.Resources.Captura_de_pantalla_2025_08_21_113714;
            this.ClientSize = new System.Drawing.Size(1029, 663);
            this.Controls.Add(this.tbCelsius);
            this.Controls.Add(this.lbFah);
            this.Controls.Add(this.tbFahrenheit);
            this.Controls.Add(this.tbKelvin);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.lbCel);
            this.Controls.Add(this.lbKel);
            this.Controls.Add(this.lbTemp);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbTemp;
        private System.Windows.Forms.Label lbKel;
        private System.Windows.Forms.Label lbCel;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.TextBox tbKelvin;
        private System.Windows.Forms.TextBox tbFahrenheit;
        private System.Windows.Forms.Label lbFah;
        private System.Windows.Forms.TextBox tbCelsius;
    }
}

