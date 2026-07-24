namespace pryProyecto_Integrador
{
    partial class frmAlumnos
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            cmbCarrera = new ComboBox();
            dgvAlumno = new DataGridView();
            btnEliminar = new Button();
            btnActualizar = new Button();
            btnGuardar = new Button();
            txtAmaterno = new TextBox();
            txtBusqueda = new TextBox();
            txtNum_casa = new TextBox();
            txtCalle = new TextBox();
            txtColonia = new TextBox();
            txtTelefono = new TextBox();
            txtCorreo = new TextBox();
            txtApaterno = new TextBox();
            txtNombre = new TextBox();
            label1 = new Label();
            txtMatricula = new TextBox();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvAlumno).BeginInit();
            SuspendLayout();
            // 
            // cmbCarrera
            // 
            cmbCarrera.Font = new Font("Century Gothic", 15.5F);
            cmbCarrera.FormattingEnabled = true;
            cmbCarrera.Location = new Point(551, 269);
            cmbCarrera.Name = "cmbCarrera";
            cmbCarrera.Size = new Size(370, 32);
            cmbCarrera.TabIndex = 20;
            cmbCarrera.Text = "Selecione La carrera";
            // 
            // dgvAlumno
            // 
            dgvAlumno.AllowUserToAddRows = false;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Century Gothic", 20.25F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvAlumno.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvAlumno.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvAlumno.DefaultCellStyle = dataGridViewCellStyle2;
            dgvAlumno.EnableHeadersVisualStyles = false;
            dgvAlumno.Location = new Point(12, 513);
            dgvAlumno.Name = "dgvAlumno";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Century Gothic", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvAlumno.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvAlumno.Size = new Size(1172, 220);
            dgvAlumno.TabIndex = 19;
            dgvAlumno.CellClick += dgvAlumno_CellClick;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(23, 162, 84);
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Century Gothic", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEliminar.Location = new Point(651, 380);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(150, 40);
            btnEliminar.TabIndex = 18;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(23, 162, 84);
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("Century Gothic", 16F);
            btnActualizar.Location = new Point(479, 380);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(150, 40);
            btnActualizar.TabIndex = 17;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(23, 162, 84);
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Century Gothic", 16F);
            btnGuardar.Location = new Point(306, 382);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(150, 40);
            btnGuardar.TabIndex = 16;
            btnGuardar.Text = "Registrar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtAmaterno
            // 
            txtAmaterno.BackColor = Color.FromArgb(217, 217, 217);
            txtAmaterno.BorderStyle = BorderStyle.FixedSingle;
            txtAmaterno.Font = new Font("Century Gothic", 20.25F);
            txtAmaterno.Location = new Point(175, 215);
            txtAmaterno.Name = "txtAmaterno";
            txtAmaterno.PlaceholderText = "Apellido materno";
            txtAmaterno.Size = new Size(370, 41);
            txtAmaterno.TabIndex = 6;
            // 
            // txtBusqueda
            // 
            txtBusqueda.BackColor = Color.FromArgb(217, 217, 217);
            txtBusqueda.BorderStyle = BorderStyle.FixedSingle;
            txtBusqueda.Font = new Font("Century Gothic", 20.25F);
            txtBusqueda.Location = new Point(551, 457);
            txtBusqueda.Name = "txtBusqueda";
            txtBusqueda.PlaceholderText = "Ingrese la matricula";
            txtBusqueda.Size = new Size(370, 41);
            txtBusqueda.TabIndex = 8;
            txtBusqueda.TextChanged += txtBusqueda_TextChanged;
            // 
            // txtNum_casa
            // 
            txtNum_casa.BackColor = Color.FromArgb(217, 217, 217);
            txtNum_casa.BorderStyle = BorderStyle.FixedSingle;
            txtNum_casa.Font = new Font("Century Gothic", 20.25F);
            txtNum_casa.Location = new Point(551, 222);
            txtNum_casa.Name = "txtNum_casa";
            txtNum_casa.PlaceholderText = "Numero de casa ";
            txtNum_casa.Size = new Size(370, 41);
            txtNum_casa.TabIndex = 9;
            // 
            // txtCalle
            // 
            txtCalle.BackColor = Color.FromArgb(217, 217, 217);
            txtCalle.BorderStyle = BorderStyle.FixedSingle;
            txtCalle.Font = new Font("Century Gothic", 20.25F);
            txtCalle.Location = new Point(551, 175);
            txtCalle.Name = "txtCalle";
            txtCalle.PlaceholderText = "Calle";
            txtCalle.Size = new Size(370, 41);
            txtCalle.TabIndex = 10;
            // 
            // txtColonia
            // 
            txtColonia.BackColor = Color.FromArgb(217, 217, 217);
            txtColonia.BorderStyle = BorderStyle.FixedSingle;
            txtColonia.Font = new Font("Century Gothic", 20.25F);
            txtColonia.Location = new Point(551, 128);
            txtColonia.Name = "txtColonia";
            txtColonia.PlaceholderText = "Colonia";
            txtColonia.Size = new Size(370, 41);
            txtColonia.TabIndex = 11;
            // 
            // txtTelefono
            // 
            txtTelefono.BackColor = Color.FromArgb(217, 217, 217);
            txtTelefono.BorderStyle = BorderStyle.FixedSingle;
            txtTelefono.Font = new Font("Century Gothic", 20.25F);
            txtTelefono.Location = new Point(551, 81);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.PlaceholderText = "Telefono";
            txtTelefono.Size = new Size(370, 41);
            txtTelefono.TabIndex = 12;
            // 
            // txtCorreo
            // 
            txtCorreo.BackColor = Color.FromArgb(217, 217, 217);
            txtCorreo.BorderStyle = BorderStyle.FixedSingle;
            txtCorreo.Font = new Font("Century Gothic", 20.25F);
            txtCorreo.Location = new Point(175, 262);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.PlaceholderText = "Correo";
            txtCorreo.Size = new Size(370, 41);
            txtCorreo.TabIndex = 13;
            // 
            // txtApaterno
            // 
            txtApaterno.BackColor = Color.FromArgb(217, 217, 217);
            txtApaterno.BorderStyle = BorderStyle.FixedSingle;
            txtApaterno.Font = new Font("Century Gothic", 20.25F);
            txtApaterno.Location = new Point(175, 168);
            txtApaterno.Name = "txtApaterno";
            txtApaterno.PlaceholderText = "Apellido paterno ";
            txtApaterno.Size = new Size(370, 41);
            txtApaterno.TabIndex = 14;
            // 
            // txtNombre
            // 
            txtNombre.BackColor = Color.FromArgb(217, 217, 217);
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.Font = new Font("Century Gothic", 20.25F);
            txtNombre.Location = new Point(175, 121);
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "Nombre";
            txtNombre.Size = new Size(370, 41);
            txtNombre.TabIndex = 15;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(452, 19);
            label1.Name = "label1";
            label1.Size = new Size(229, 32);
            label1.TabIndex = 21;
            label1.Text = "Agregar alumno";
            // 
            // txtMatricula
            // 
            txtMatricula.BackColor = Color.FromArgb(217, 217, 217);
            txtMatricula.BorderStyle = BorderStyle.FixedSingle;
            txtMatricula.Font = new Font("Century Gothic", 20.25F);
            txtMatricula.Location = new Point(175, 81);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.PlaceholderText = "Matricula";
            txtMatricula.Size = new Size(370, 41);
            txtMatricula.TabIndex = 22;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 14.25F);
            label2.Location = new Point(895, 390);
            label2.Name = "label2";
            label2.Size = new Size(396, 22);
            label2.TabIndex = 23;
            label2.Text = "Ctrl + N Para Guardar Una Nueva Carrera";
            // 
            // frmAlumnos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(211, 227, 205);
            ClientSize = new Size(1196, 815);
            Controls.Add(label2);
            Controls.Add(txtMatricula);
            Controls.Add(label1);
            Controls.Add(cmbCarrera);
            Controls.Add(dgvAlumno);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnGuardar);
            Controls.Add(txtAmaterno);
            Controls.Add(txtBusqueda);
            Controls.Add(txtNum_casa);
            Controls.Add(txtCalle);
            Controls.Add(txtColonia);
            Controls.Add(txtTelefono);
            Controls.Add(txtCorreo);
            Controls.Add(txtApaterno);
            Controls.Add(txtNombre);
            KeyPreview = true;
            Name = "frmAlumnos";
            Text = "frmAlumnos";
            Load += frmAlumnos_Load_1;
            KeyDown += frmAlumnos_KeyDown;
            ((System.ComponentModel.ISupportInitialize)dgvAlumno).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbCarrera;
        private DataGridView dgvAlumno;
        private Button btnEliminar;
        private Button btnActualizar;
        private Button btnGuardar;
        private TextBox txtAmaterno;
        private TextBox txtBusqueda;
        private TextBox txtNum_casa;
        private TextBox txtCalle;
        private TextBox txtColonia;
        private TextBox txtTelefono;
        private TextBox txtCorreo;
        private TextBox txtApaterno;
        private TextBox txtNombre;
        private Label label1;
        private TextBox txtMatricula;
        private Label label2;
    }
}