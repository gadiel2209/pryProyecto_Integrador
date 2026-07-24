namespace pryProyecto_Integrador
{
    partial class frmAgregarEncargado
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
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            txtNombre = new TextBox();
            txtApaterno = new TextBox();
            txtCorreo = new TextBox();
            txtUsuario = new TextBox();
            txtPassword = new TextBox();
            txtAmaterno = new TextBox();
            btnGuardar = new Button();
            btnEliminar = new Button();
            dgvAgregar_usuario = new DataGridView();
            txtBusqueda = new TextBox();
            cmbrol = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            btnActualizar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAgregar_usuario).BeginInit();
            SuspendLayout();
            // 
            // txtNombre
            // 
            txtNombre.BackColor = Color.FromArgb(217, 217, 217);
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.Font = new Font("Century Gothic", 20.25F);
            txtNombre.Location = new Point(175, 110);
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "Nombre";
            txtNombre.Size = new Size(370, 41);
            txtNombre.TabIndex = 0;
            // 
            // txtApaterno
            // 
            txtApaterno.BackColor = Color.FromArgb(217, 217, 217);
            txtApaterno.BorderStyle = BorderStyle.FixedSingle;
            txtApaterno.Font = new Font("Century Gothic", 20.25F);
            txtApaterno.Location = new Point(551, 110);
            txtApaterno.Name = "txtApaterno";
            txtApaterno.PlaceholderText = "Apellido paterno ";
            txtApaterno.Size = new Size(370, 41);
            txtApaterno.TabIndex = 0;
            // 
            // txtCorreo
            // 
            txtCorreo.BackColor = Color.FromArgb(217, 217, 217);
            txtCorreo.BorderStyle = BorderStyle.FixedSingle;
            txtCorreo.Font = new Font("Century Gothic", 20.25F);
            txtCorreo.Location = new Point(175, 204);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.PlaceholderText = "Correo";
            txtCorreo.Size = new Size(370, 41);
            txtCorreo.TabIndex = 0;
            // 
            // txtUsuario
            // 
            txtUsuario.BackColor = Color.FromArgb(217, 217, 217);
            txtUsuario.BorderStyle = BorderStyle.FixedSingle;
            txtUsuario.Font = new Font("Century Gothic", 20.25F);
            txtUsuario.Location = new Point(551, 204);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.PlaceholderText = "Usuario";
            txtUsuario.Size = new Size(370, 41);
            txtUsuario.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(217, 217, 217);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Century Gothic", 20.25F);
            txtPassword.Location = new Point(175, 251);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Contraseña";
            txtPassword.Size = new Size(370, 41);
            txtPassword.TabIndex = 0;
            // 
            // txtAmaterno
            // 
            txtAmaterno.BackColor = Color.FromArgb(217, 217, 217);
            txtAmaterno.BorderStyle = BorderStyle.FixedSingle;
            txtAmaterno.Font = new Font("Century Gothic", 20.25F);
            txtAmaterno.Location = new Point(175, 157);
            txtAmaterno.Name = "txtAmaterno";
            txtAmaterno.PlaceholderText = "Apellido materno";
            txtAmaterno.Size = new Size(370, 41);
            txtAmaterno.TabIndex = 0;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(23, 162, 84);
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Century Gothic", 16F);
            btnGuardar.Location = new Point(330, 377);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(150, 40);
            btnGuardar.TabIndex = 1;
            btnGuardar.Text = "Registrar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(23, 162, 84);
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Century Gothic", 16F);
            btnEliminar.Location = new Point(670, 377);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(150, 40);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // dgvAgregar_usuario
            // 
            dgvAgregar_usuario.AllowUserToAddRows = false;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = SystemColors.Control;
            dataGridViewCellStyle7.Font = new Font("Century Gothic", 20.25F);
            dataGridViewCellStyle7.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            dgvAgregar_usuario.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            dgvAgregar_usuario.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = SystemColors.Window;
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle8.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            dgvAgregar_usuario.DefaultCellStyle = dataGridViewCellStyle8;
            dgvAgregar_usuario.EnableHeadersVisualStyles = false;
            dgvAgregar_usuario.Location = new Point(12, 512);
            dgvAgregar_usuario.Name = "dgvAgregar_usuario";
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = SystemColors.Control;
            dataGridViewCellStyle9.Font = new Font("Century Gothic", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle9.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.True;
            dgvAgregar_usuario.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            dgvAgregar_usuario.Size = new Size(1172, 220);
            dgvAgregar_usuario.TabIndex = 4;
            dgvAgregar_usuario.CellClick += dgvAgregar_usuario_CellClick;
            // 
            // txtBusqueda
            // 
            txtBusqueda.BackColor = Color.FromArgb(217, 217, 217);
            txtBusqueda.BorderStyle = BorderStyle.FixedSingle;
            txtBusqueda.Font = new Font("Century Gothic", 20.25F);
            txtBusqueda.Location = new Point(551, 456);
            txtBusqueda.Name = "txtBusqueda";
            txtBusqueda.PlaceholderText = "Ingrese el nombre";
            txtBusqueda.Size = new Size(370, 41);
            txtBusqueda.TabIndex = 0;
            txtBusqueda.TextChanged += txtBusqueda_TextChanged;
            // 
            // cmbrol
            // 
            cmbrol.Font = new Font("Century Gothic", 15.5F);
            cmbrol.FormattingEnabled = true;
            cmbrol.Location = new Point(551, 260);
            cmbrol.Name = "cmbrol";
            cmbrol.Size = new Size(370, 32);
            cmbrol.TabIndex = 5;
            cmbrol.Text = "Selecione el Rol";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(428, 24);
            label1.Name = "label1";
            label1.Size = new Size(239, 32);
            label1.TabIndex = 17;
            label1.Text = "Agregar Usuarios";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 14.25F);
            label2.Location = new Point(699, 72);
            label2.Name = "label2";
            label2.Size = new Size(396, 22);
            label2.TabIndex = 18;
            label2.Text = "Ctrl + N Para Guardar Una Nueva Carrera";
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(23, 162, 84);
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("Century Gothic", 16F);
            btnActualizar.Location = new Point(501, 377);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(150, 40);
            btnActualizar.TabIndex = 2;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // frmAgregarEncargado
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(211, 227, 205);
            ClientSize = new Size(1196, 815);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbrol);
            Controls.Add(dgvAgregar_usuario);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnGuardar);
            Controls.Add(txtAmaterno);
            Controls.Add(txtPassword);
            Controls.Add(txtBusqueda);
            Controls.Add(txtUsuario);
            Controls.Add(txtCorreo);
            Controls.Add(txtApaterno);
            Controls.Add(txtNombre);
            KeyPreview = true;
            Name = "frmAgregarEncargado";
            Text = "Agregar Usuario";
            Load += frmAgregarEncargado_Load;
            KeyDown += frmAgregarEncargado_KeyDown;
            ((System.ComponentModel.ISupportInitialize)dgvAgregar_usuario).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNombre;
        private TextBox txtApaterno;
        private TextBox txtCorreo;
        private TextBox txtUsuario;
        private TextBox txtPassword;
        private TextBox txtAmaterno;
        private Button btnGuardar;
        private Button btnEliminar;
        private DataGridView dgvAgregar_usuario;
        private TextBox txtBusqueda;
        private ComboBox cmbrol;
        private Label label1;
        private Label label2;
        private Button btnActualizar;
    }
}