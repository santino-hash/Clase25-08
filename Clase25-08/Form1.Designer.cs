namespace Clase25_08
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Lblnombre = new Label();
            lblfecha = new Label();
            lblcantidad = new Label();
            txtnombree = new TextBox();
            btnRegistrar = new Button();
            dateTimePicker1 = new DateTimePicker();
            numericUpDown1 = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // Lblnombre
            // 
            Lblnombre.AutoSize = true;
            Lblnombre.BackColor = Color.Yellow;
            Lblnombre.ForeColor = SystemColors.ActiveCaptionText;
            Lblnombre.Location = new Point(21, 9);
            Lblnombre.Name = "Lblnombre";
            Lblnombre.Size = new Size(106, 15);
            Lblnombre.TabIndex = 0;
            Lblnombre.Text = "Nombre del sorteo";
            Lblnombre.Click += label1_Click;
            // 
            // lblfecha
            // 
            lblfecha.AutoSize = true;
            lblfecha.BackColor = Color.Yellow;
            lblfecha.Location = new Point(21, 81);
            lblfecha.Name = "lblfecha";
            lblfecha.Size = new Size(93, 15);
            lblfecha.TabIndex = 1;
            lblfecha.Text = "Fecha del sorteo";
            // 
            // lblcantidad
            // 
            lblcantidad.AutoSize = true;
            lblcantidad.BackColor = Color.Yellow;
            lblcantidad.Location = new Point(21, 182);
            lblcantidad.Name = "lblcantidad";
            lblcantidad.Size = new Size(142, 15);
            lblcantidad.TabIndex = 2;
            lblcantidad.Text = "Cantidad de participantes";
            // 
            // txtnombree
            // 
            txtnombree.ForeColor = SystemColors.GrayText;
            txtnombree.Location = new Point(21, 40);
            txtnombree.Name = "txtnombree";
            txtnombree.Size = new Size(127, 23);
            txtnombree.TabIndex = 3;
            txtnombree.Text = "Nombre del sorteo";
            txtnombree.TextChanged += textBox1_TextChanged;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(295, 286);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(75, 23);
            btnRegistrar.TabIndex = 6;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += button1_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(21, 116);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(161, 23);
            dateTimePicker1.TabIndex = 7;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(21, 213);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(53, 23);
            numericUpDown1.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(numericUpDown1);
            Controls.Add(dateTimePicker1);
            Controls.Add(btnRegistrar);
            Controls.Add(txtnombree);
            Controls.Add(lblcantidad);
            Controls.Add(lblfecha);
            Controls.Add(Lblnombre);
            Name = "Form1";
            Text = "Sorteo";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Lblnombre;
        private Label lblfecha;
        private Label lblcantidad;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private Button btnRegistrar;
        private TextBox txtnombree;
        private DateTimePicker dateTimePicker1;
        private NumericUpDown numericUpDown1;
    }
}
