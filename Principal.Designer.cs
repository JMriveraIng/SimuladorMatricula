namespace SimuladorMatricula
{
    partial class Principal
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
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.Nombres = new System.Windows.Forms.TextBox();
            this.ID = new System.Windows.Forms.TextBox();
            this.HOMBRE = new System.Windows.Forms.RadioButton();
            this.MUJER = new System.Windows.Forms.RadioButton();
            this.Estratos = new System.Windows.Forms.ComboBox();
            this.CREDITOS = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.Electorales = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(12, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 28);
            this.label1.TabIndex = 0;
            this.label1.Text = "NOMBRES";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label2.Location = new System.Drawing.Point(12, 122);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(146, 28);
            this.label2.TabIndex = 1;
            this.label2.Text = "# Identificacion";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label3.Location = new System.Drawing.Point(12, 170);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 28);
            this.label3.TabIndex = 2;
            this.label3.Text = "Genero";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label4.Location = new System.Drawing.Point(12, 221);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(73, 28);
            this.label4.TabIndex = 3;
            this.label4.Text = "Estrato";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label5.Location = new System.Drawing.Point(12, 277);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(193, 28);
            this.label5.TabIndex = 4;
            this.label5.Text = "Creditos a matricular";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label6.Location = new System.Drawing.Point(12, 334);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(187, 28);
            this.label6.TabIndex = 5;
            this.label6.Text = "Certificado Electoral";
            // 
            // Nombres
            // 
            this.Nombres.Location = new System.Drawing.Point(206, 47);
            this.Nombres.Name = "Nombres";
            this.Nombres.Size = new System.Drawing.Size(288, 23);
            this.Nombres.TabIndex = 6;
            // 
            // ID
            // 
            this.ID.Location = new System.Drawing.Point(206, 122);
            this.ID.Name = "ID";
            this.ID.Size = new System.Drawing.Size(288, 23);
            this.ID.TabIndex = 7;
            // 
            // HOMBRE
            // 
            this.HOMBRE.AutoSize = true;
            this.HOMBRE.Location = new System.Drawing.Point(223, 177);
            this.HOMBRE.Name = "HOMBRE";
            this.HOMBRE.Size = new System.Drawing.Size(74, 19);
            this.HOMBRE.TabIndex = 8;
            this.HOMBRE.TabStop = true;
            this.HOMBRE.Text = "HOMBRE";
            this.HOMBRE.UseVisualStyleBackColor = true;
            // 
            // MUJER
            // 
            this.MUJER.AutoSize = true;
            this.MUJER.Location = new System.Drawing.Point(350, 179);
            this.MUJER.Name = "MUJER";
            this.MUJER.Size = new System.Drawing.Size(61, 19);
            this.MUJER.TabIndex = 9;
            this.MUJER.TabStop = true;
            this.MUJER.Text = "MUJER";
            this.MUJER.UseVisualStyleBackColor = true;
            // 
            // Estratos
            // 
            this.Estratos.FormattingEnabled = true;
            this.Estratos.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6"});
            this.Estratos.Location = new System.Drawing.Point(206, 226);
            this.Estratos.Name = "Estratos";
            this.Estratos.Size = new System.Drawing.Size(121, 23);
            this.Estratos.TabIndex = 10;
            // 
            // CREDITOS
            // 
            this.CREDITOS.FormattingEnabled = true;
            this.CREDITOS.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20",
            "21"});
            this.CREDITOS.Location = new System.Drawing.Point(211, 282);
            this.CREDITOS.Name = "CREDITOS";
            this.CREDITOS.Size = new System.Drawing.Size(116, 23);
            this.CREDITOS.TabIndex = 11;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(469, 259);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(117, 46);
            this.button1.TabIndex = 14;
            this.button1.Text = "CALUCLAR";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Electorales
            // 
            this.Electorales.FormattingEnabled = true;
            this.Electorales.Items.AddRange(new object[] {
            "SI ",
            "NO"});
            this.Electorales.Location = new System.Drawing.Point(211, 339);
            this.Electorales.Name = "Electorales";
            this.Electorales.Size = new System.Drawing.Size(116, 23);
            this.Electorales.TabIndex = 15;
            // 
            // Principal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Electorales);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.CREDITOS);
            this.Controls.Add(this.Estratos);
            this.Controls.Add(this.MUJER);
            this.Controls.Add(this.HOMBRE);
            this.Controls.Add(this.ID);
            this.Controls.Add(this.Nombres);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Principal";
            this.Text = "Principal";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button button1;
        public TextBox Nombres;
        public TextBox ID;
        public RadioButton HOMBRE;
        public RadioButton MUJER;
        public ComboBox Estratos;
        public ComboBox CREDITOS;
        public ComboBox Electorales;
    }
}