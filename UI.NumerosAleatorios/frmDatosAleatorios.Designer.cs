namespace UI.NumerosAleatorios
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
            btnGenerarDatos = new Button();
            lblNumero = new Label();
            lblNombre = new Label();
            groupBox1 = new GroupBox();
            dtmFechaNacimiento = new DateTimePicker();
            txtSueldo = new TextBox();
            txtGrupo = new TextBox();
            txtNombre = new TextBox();
            txtNumero = new TextBox();
            rbtFemenino = new RadioButton();
            rbtMasculino = new RadioButton();
            chbSeguro = new CheckBox();
            lblSueldo = new Label();
            lblGrupo = new Label();
            lblFecha = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnGenerarDatos
            // 
            btnGenerarDatos.BackColor = SystemColors.ControlDark;
            btnGenerarDatos.Font = new Font("Segoe UI", 25F);
            btnGenerarDatos.Location = new Point(94, 502);
            btnGenerarDatos.Margin = new Padding(3, 2, 3, 2);
            btnGenerarDatos.Name = "btnGenerarDatos";
            btnGenerarDatos.Size = new Size(418, 58);
            btnGenerarDatos.TabIndex = 0;
            btnGenerarDatos.Text = "Generar datos aleatorios";
            btnGenerarDatos.UseVisualStyleBackColor = false;
            btnGenerarDatos.Click += btnmostrarMensaje_Click;
            // 
            // lblNumero
            // 
            lblNumero.AutoSize = true;
            lblNumero.Location = new Point(82, 42);
            lblNumero.Name = "lblNumero";
            lblNumero.Size = new Size(51, 15);
            lblNumero.TabIndex = 1;
            lblNumero.Text = "Número";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(82, 96);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(51, 15);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dtmFechaNacimiento);
            groupBox1.Controls.Add(txtSueldo);
            groupBox1.Controls.Add(txtGrupo);
            groupBox1.Controls.Add(txtNombre);
            groupBox1.Controls.Add(txtNumero);
            groupBox1.Controls.Add(rbtFemenino);
            groupBox1.Controls.Add(rbtMasculino);
            groupBox1.Controls.Add(chbSeguro);
            groupBox1.Controls.Add(lblSueldo);
            groupBox1.Controls.Add(lblGrupo);
            groupBox1.Controls.Add(lblFecha);
            groupBox1.Controls.Add(lblNombre);
            groupBox1.Controls.Add(lblNumero);
            groupBox1.Location = new Point(39, 34);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(522, 439);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos del empleado";
            // 
            // dtmFechaNacimiento
            // 
            dtmFechaNacimiento.Location = new Point(218, 153);
            dtmFechaNacimiento.Name = "dtmFechaNacimiento";
            dtmFechaNacimiento.Size = new Size(228, 23);
            dtmFechaNacimiento.TabIndex = 14;
            dtmFechaNacimiento.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // txtSueldo
            // 
            txtSueldo.Location = new Point(141, 307);
            txtSueldo.Name = "txtSueldo";
            txtSueldo.Size = new Size(100, 23);
            txtSueldo.TabIndex = 13;
            // 
            // txtGrupo
            // 
            txtGrupo.Location = new Point(141, 255);
            txtGrupo.Name = "txtGrupo";
            txtGrupo.Size = new Size(100, 23);
            txtGrupo.TabIndex = 12;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(155, 96);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(137, 23);
            txtNombre.TabIndex = 10;
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(155, 42);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(137, 23);
            txtNumero.TabIndex = 9;
            // 
            // rbtFemenino
            // 
            rbtFemenino.AutoSize = true;
            rbtFemenino.Location = new Point(141, 219);
            rbtFemenino.Name = "rbtFemenino";
            rbtFemenino.Size = new Size(78, 19);
            rbtFemenino.TabIndex = 8;
            rbtFemenino.TabStop = true;
            rbtFemenino.Text = "Femenino";
            rbtFemenino.UseVisualStyleBackColor = true;
            // 
            // rbtMasculino
            // 
            rbtMasculino.AutoSize = true;
            rbtMasculino.Location = new Point(141, 194);
            rbtMasculino.Name = "rbtMasculino";
            rbtMasculino.Size = new Size(80, 19);
            rbtMasculino.TabIndex = 7;
            rbtMasculino.TabStop = true;
            rbtMasculino.Text = "Masculino";
            rbtMasculino.UseVisualStyleBackColor = true;
            // 
            // chbSeguro
            // 
            chbSeguro.AutoSize = true;
            chbSeguro.Location = new Point(82, 354);
            chbSeguro.Name = "chbSeguro";
            chbSeguro.Size = new Size(109, 19);
            chbSeguro.TabIndex = 6;
            chbSeguro.Text = "Seguro médico ";
            chbSeguro.UseVisualStyleBackColor = true;
            // 
            // lblSueldo
            // 
            lblSueldo.AutoSize = true;
            lblSueldo.Location = new Point(82, 307);
            lblSueldo.Name = "lblSueldo";
            lblSueldo.Size = new Size(43, 15);
            lblSueldo.TabIndex = 5;
            lblSueldo.Text = "Sueldo";
            // 
            // lblGrupo
            // 
            lblGrupo.AutoSize = true;
            lblGrupo.Location = new Point(82, 255);
            lblGrupo.Name = "lblGrupo";
            lblGrupo.Size = new Size(40, 15);
            lblGrupo.TabIndex = 4;
            lblGrupo.Text = "Grupo";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(82, 153);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(117, 15);
            lblFecha.TabIndex = 3;
            lblFecha.Text = "Fecha de nacimiento";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(603, 605);
            Controls.Add(groupBox1);
            Controls.Add(btnGenerarDatos);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Empleado con datos aleatorios";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Button btnGenerarDatos;
        private Label lblNumero;
        private Label lblNombre;
        private GroupBox groupBox1;
        private RadioButton rbtFemenino;
        private RadioButton rbtMasculino;
        private CheckBox chbSeguro;
        private Label lblSueldo;
        private Label lblGrupo;
        private Label lblFecha;
        private TextBox txtSueldo;
        private TextBox txtGrupo;
        private TextBox txtNombre;
        private TextBox txtNumero;
        private DateTimePicker dtmFechaNacimiento;
    }
}
