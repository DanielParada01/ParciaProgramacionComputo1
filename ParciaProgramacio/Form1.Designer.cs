namespace ParciaProgramacio
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.txbMonto = new System.Windows.Forms.TextBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.lblRespuestaa = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblRespuestaArea = new System.Windows.Forms.Label();
            this.btnCalcularArea = new System.Windows.Forms.Button();
            this.cmbDe = new System.Windows.Forms.ComboBox();
            this.cmbA = new System.Windows.Forms.ComboBox();
            this.txbIngreseLaCantidad = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(48, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ingrese el monto";
            // 
            // txbMonto
            // 
            this.txbMonto.Location = new System.Drawing.Point(160, 31);
            this.txbMonto.Name = "txbMonto";
            this.txbMonto.Size = new System.Drawing.Size(100, 22);
            this.txbMonto.TabIndex = 1;
            // 
            // btnCalcular
            // 
            this.btnCalcular.Location = new System.Drawing.Point(277, 31);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(75, 23);
            this.btnCalcular.TabIndex = 2;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // lblRespuestaa
            // 
            this.lblRespuestaa.AutoSize = true;
            this.lblRespuestaa.Location = new System.Drawing.Point(48, 102);
            this.lblRespuestaa.Name = "lblRespuestaa";
            this.lblRespuestaa.Size = new System.Drawing.Size(112, 16);
            this.lblRespuestaa.TabIndex = 3;
            this.lblRespuestaa.Text = "La Respuesta es:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(469, 217);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "Convertir";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(484, 422);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(18, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "a:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(484, 339);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(26, 16);
            this.label4.TabIndex = 6;
            this.label4.Text = "de:";
            // 
            // lblRespuestaArea
            // 
            this.lblRespuestaArea.AutoSize = true;
            this.lblRespuestaArea.Location = new System.Drawing.Point(596, 467);
            this.lblRespuestaArea.Name = "lblRespuestaArea";
            this.lblRespuestaArea.Size = new System.Drawing.Size(115, 16);
            this.lblRespuestaArea.TabIndex = 7;
            this.lblRespuestaArea.Text = "La Respuesta es: ";
            // 
            // btnCalcularArea
            // 
            this.btnCalcularArea.Location = new System.Drawing.Point(582, 371);
            this.btnCalcularArea.Name = "btnCalcularArea";
            this.btnCalcularArea.Size = new System.Drawing.Size(105, 45);
            this.btnCalcularArea.TabIndex = 8;
            this.btnCalcularArea.Text = "Calcular Area";
            this.btnCalcularArea.UseVisualStyleBackColor = true;
            this.btnCalcularArea.Click += new System.EventHandler(this.btnCalcularArea_Click);
            // 
            // cmbDe
            // 
            this.cmbDe.FormattingEnabled = true;
            this.cmbDe.Items.AddRange(new object[] {
            "Pie Cuadrado",
            "Vara Cuadrada",
            "Yarda Cuadrada",
            "Metro Cuadrado",
            "Tareas",
            "Manzanas",
            "Hectareas"});
            this.cmbDe.Location = new System.Drawing.Point(445, 371);
            this.cmbDe.Name = "cmbDe";
            this.cmbDe.Size = new System.Drawing.Size(121, 24);
            this.cmbDe.TabIndex = 9;
            // 
            // cmbA
            // 
            this.cmbA.FormattingEnabled = true;
            this.cmbA.Items.AddRange(new object[] {
            "Pie Cuadrado",
            "Vara Cuadrada",
            "Yarda Cuadrada",
            "Metro Cuadrado",
            "Tareas",
            "Manzanas",
            "Hectareas"});
            this.cmbA.Location = new System.Drawing.Point(445, 464);
            this.cmbA.Name = "cmbA";
            this.cmbA.Size = new System.Drawing.Size(121, 24);
            this.cmbA.TabIndex = 10;
            // 
            // txbIngreseLaCantidad
            // 
            this.txbIngreseLaCantidad.Location = new System.Drawing.Point(445, 297);
            this.txbIngreseLaCantidad.Name = "txbIngreseLaCantidad";
            this.txbIngreseLaCantidad.Size = new System.Drawing.Size(100, 22);
            this.txbIngreseLaCantidad.TabIndex = 11;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(301, 297);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(121, 16);
            this.label6.TabIndex = 12;
            this.label6.Text = "Ingrese la cantidad";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(828, 560);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txbIngreseLaCantidad);
            this.Controls.Add(this.cmbA);
            this.Controls.Add(this.cmbDe);
            this.Controls.Add(this.btnCalcularArea);
            this.Controls.Add(this.lblRespuestaArea);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblRespuestaa);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.txbMonto);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txbMonto;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Label lblRespuestaa;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblRespuestaArea;
        private System.Windows.Forms.Button btnCalcularArea;
        private System.Windows.Forms.ComboBox cmbDe;
        private System.Windows.Forms.ComboBox cmbA;
        private System.Windows.Forms.TextBox txbIngreseLaCantidad;
        private System.Windows.Forms.Label label6;
    }
}

