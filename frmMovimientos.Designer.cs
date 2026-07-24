namespace pryProyecto_Integrador
{
    partial class frmMovimientos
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            dgvPrestamo = new DataGridView();
            btnRealizar = new Button();
            btnAgregar = new Button();
            label5 = new Label();
            label7 = new Label();
            dtpPrestamo = new DateTimePicker();
            dtpDevolucion = new DateTimePicker();
            txtMatricula = new TextBox();
            txtAmaterno = new TextBox();
            txtTrabajador = new TextBox();
            txtNum_serie = new TextBox();
            txtTipo_equipo = new TextBox();
            txtNum_inventario = new TextBox();
            txtApaterno = new TextBox();
            txtNombre = new TextBox();
            label8 = new Label();
            tabPage2 = new TabPage();
            btnEliminar = new Button();
            txtBusquedaDevolucion = new TextBox();
            dgvDevolucion = new DataGridView();
            label10 = new Label();
            label1 = new Label();
            comboBox1 = new ComboBox();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPrestamo).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDevolucion).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Font = new Font("Century Gothic", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tabControl1.Location = new Point(-3, 3);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1207, 841);
            tabControl1.TabIndex = 40;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.FromArgb(211, 227, 205);
            tabPage1.Controls.Add(dgvPrestamo);
            tabPage1.Controls.Add(btnRealizar);
            tabPage1.Controls.Add(btnAgregar);
            tabPage1.Controls.Add(label5);
            tabPage1.Controls.Add(label7);
            tabPage1.Controls.Add(dtpPrestamo);
            tabPage1.Controls.Add(dtpDevolucion);
            tabPage1.Controls.Add(txtMatricula);
            tabPage1.Controls.Add(txtAmaterno);
            tabPage1.Controls.Add(txtTrabajador);
            tabPage1.Controls.Add(txtNum_serie);
            tabPage1.Controls.Add(txtTipo_equipo);
            tabPage1.Controls.Add(txtNum_inventario);
            tabPage1.Controls.Add(txtApaterno);
            tabPage1.Controls.Add(txtNombre);
            tabPage1.Controls.Add(label8);
            tabPage1.Location = new Point(4, 33);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1199, 804);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Prestamo";
            // 
            // dgvPrestamo
            // 
            dgvPrestamo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPrestamo.Location = new Point(5, 414);
            dgvPrestamo.Name = "dgvPrestamo";
            dgvPrestamo.Size = new Size(1179, 288);
            dgvPrestamo.TabIndex = 58;
            // 
            // btnRealizar
            // 
            btnRealizar.BackColor = Color.FromArgb(23, 162, 84);
            btnRealizar.FlatStyle = FlatStyle.Flat;
            btnRealizar.Font = new Font("Century Gothic", 16F);
            btnRealizar.Location = new Point(794, 725);
            btnRealizar.Name = "btnRealizar";
            btnRealizar.Size = new Size(150, 40);
            btnRealizar.TabIndex = 57;
            btnRealizar.Text = "Realizar";
            btnRealizar.UseVisualStyleBackColor = false;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.FromArgb(23, 162, 84);
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.Font = new Font("Century Gothic", 16F);
            btnAgregar.Location = new Point(29, 313);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(150, 40);
            btnAgregar.TabIndex = 55;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 15.75F);
            label5.Location = new Point(363, 741);
            label5.Name = "label5";
            label5.Size = new Size(150, 24);
            label5.TabIndex = 54;
            label5.Text = "F. Devolución";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Century Gothic", 15.75F);
            label7.Location = new Point(31, 741);
            label7.Name = "label7";
            label7.Size = new Size(127, 24);
            label7.TabIndex = 52;
            label7.Text = "F. Prestamo";
            // 
            // dtpPrestamo
            // 
            dtpPrestamo.Font = new Font("Century Gothic", 15.75F);
            dtpPrestamo.Location = new Point(164, 735);
            dtpPrestamo.Name = "dtpPrestamo";
            dtpPrestamo.Size = new Size(190, 33);
            dtpPrestamo.TabIndex = 51;
            // 
            // dtpDevolucion
            // 
            dtpDevolucion.Font = new Font("Century Gothic", 15.75F);
            dtpDevolucion.Location = new Point(519, 735);
            dtpDevolucion.Name = "dtpDevolucion";
            dtpDevolucion.Size = new Size(190, 33);
            dtpDevolucion.TabIndex = 50;
            // 
            // txtMatricula
            // 
            txtMatricula.BackColor = Color.FromArgb(217, 217, 217);
            txtMatricula.BorderStyle = BorderStyle.FixedSingle;
            txtMatricula.Font = new Font("Century Gothic", 20.25F);
            txtMatricula.Location = new Point(29, 153);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.PlaceholderText = "Matricula";
            txtMatricula.Size = new Size(370, 41);
            txtMatricula.TabIndex = 48;
            // 
            // txtAmaterno
            // 
            txtAmaterno.BackColor = Color.FromArgb(217, 217, 217);
            txtAmaterno.BorderStyle = BorderStyle.FixedSingle;
            txtAmaterno.Font = new Font("Century Gothic", 20.25F);
            txtAmaterno.Location = new Point(29, 214);
            txtAmaterno.Name = "txtAmaterno";
            txtAmaterno.PlaceholderText = "Apellido materno";
            txtAmaterno.Size = new Size(370, 41);
            txtAmaterno.TabIndex = 41;
            // 
            // txtTrabajador
            // 
            txtTrabajador.BackColor = Color.FromArgb(217, 217, 217);
            txtTrabajador.BorderStyle = BorderStyle.FixedSingle;
            txtTrabajador.Font = new Font("Century Gothic", 20.25F);
            txtTrabajador.ForeColor = Color.Black;
            txtTrabajador.Location = new Point(405, 214);
            txtTrabajador.Name = "txtTrabajador";
            txtTrabajador.Size = new Size(370, 41);
            txtTrabajador.TabIndex = 42;
            // 
            // txtNum_serie
            // 
            txtNum_serie.BackColor = Color.FromArgb(217, 217, 217);
            txtNum_serie.BorderStyle = BorderStyle.FixedSingle;
            txtNum_serie.Font = new Font("Century Gothic", 20.25F);
            txtNum_serie.Location = new Point(781, 89);
            txtNum_serie.Name = "txtNum_serie";
            txtNum_serie.PlaceholderText = "Num. Serie";
            txtNum_serie.Size = new Size(370, 41);
            txtNum_serie.TabIndex = 43;
            // 
            // txtTipo_equipo
            // 
            txtTipo_equipo.BackColor = Color.FromArgb(217, 217, 217);
            txtTipo_equipo.BorderStyle = BorderStyle.FixedSingle;
            txtTipo_equipo.Font = new Font("Century Gothic", 20.25F);
            txtTipo_equipo.Location = new Point(405, 89);
            txtTipo_equipo.Name = "txtTipo_equipo";
            txtTipo_equipo.PlaceholderText = "Tipo Equipo";
            txtTipo_equipo.Size = new Size(370, 41);
            txtTipo_equipo.TabIndex = 44;
            // 
            // txtNum_inventario
            // 
            txtNum_inventario.BackColor = Color.FromArgb(217, 217, 217);
            txtNum_inventario.BorderStyle = BorderStyle.FixedSingle;
            txtNum_inventario.Font = new Font("Century Gothic", 20.25F);
            txtNum_inventario.Location = new Point(29, 89);
            txtNum_inventario.Name = "txtNum_inventario";
            txtNum_inventario.PlaceholderText = "Num. Inventario";
            txtNum_inventario.Size = new Size(370, 41);
            txtNum_inventario.TabIndex = 45;
            // 
            // txtApaterno
            // 
            txtApaterno.BackColor = Color.FromArgb(217, 217, 217);
            txtApaterno.BorderStyle = BorderStyle.FixedSingle;
            txtApaterno.Font = new Font("Century Gothic", 20.25F);
            txtApaterno.Location = new Point(781, 153);
            txtApaterno.Name = "txtApaterno";
            txtApaterno.PlaceholderText = "Apellido paterno ";
            txtApaterno.Size = new Size(370, 41);
            txtApaterno.TabIndex = 46;
            // 
            // txtNombre
            // 
            txtNombre.BackColor = Color.FromArgb(217, 217, 217);
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.Font = new Font("Century Gothic", 20.25F);
            txtNombre.Location = new Point(405, 153);
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "Nombre";
            txtNombre.Size = new Size(370, 41);
            txtNombre.TabIndex = 47;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Century Gothic", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(506, 20);
            label8.Name = "label8";
            label8.Size = new Size(135, 32);
            label8.TabIndex = 40;
            label8.Text = "Prestamo";
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.FromArgb(211, 227, 205);
            tabPage2.Controls.Add(comboBox1);
            tabPage2.Controls.Add(label1);
            tabPage2.Controls.Add(btnEliminar);
            tabPage2.Controls.Add(txtBusquedaDevolucion);
            tabPage2.Controls.Add(dgvDevolucion);
            tabPage2.Controls.Add(label10);
            tabPage2.Location = new Point(4, 33);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1199, 804);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Devolución";
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(23, 162, 84);
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Century Gothic", 16F);
            btnEliminar.Location = new Point(908, 580);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(150, 40);
            btnEliminar.TabIndex = 76;
            btnEliminar.Text = "Devolución ";
            btnEliminar.UseVisualStyleBackColor = false;
            // 
            // txtBusquedaDevolucion
            // 
            txtBusquedaDevolucion.BackColor = Color.FromArgb(217, 217, 217);
            txtBusquedaDevolucion.BorderStyle = BorderStyle.FixedSingle;
            txtBusquedaDevolucion.Font = new Font("Century Gothic", 20.25F);
            txtBusquedaDevolucion.Location = new Point(764, 134);
            txtBusquedaDevolucion.Name = "txtBusquedaDevolucion";
            txtBusquedaDevolucion.PlaceholderText = "Ingrese la matricula";
            txtBusquedaDevolucion.Size = new Size(370, 41);
            txtBusquedaDevolucion.TabIndex = 75;
            // 
            // dgvDevolucion
            // 
            dgvDevolucion.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDevolucion.Location = new Point(9, 197);
            dgvDevolucion.Name = "dgvDevolucion";
            dgvDevolucion.Size = new Size(1179, 288);
            dgvDevolucion.TabIndex = 74;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Century Gothic", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(487, 36);
            label10.Name = "label10";
            label10.Size = new Size(160, 32);
            label10.TabIndex = 59;
            label10.Text = "Devolución";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(113, 523);
            label1.Name = "label1";
            label1.Size = new Size(195, 24);
            label1.TabIndex = 77;
            label1.Text = "Estado del equipo";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(113, 580);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(241, 32);
            comboBox1.TabIndex = 78;
            comboBox1.Text = "Seleccione el estado";
            // 
            // frmMovimientos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(211, 227, 205);
            ClientSize = new Size(1196, 815);
            Controls.Add(tabControl1);
            Name = "frmMovimientos";
            Text = "Movimientos";
            Load += frmPrestamo_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPrestamo).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDevolucion).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private TextBox txtMatricula;
        private TextBox txtAmaterno;
        private TextBox txtTrabajador;
        private TextBox txtNum_serie;
        private TextBox txtTipo_equipo;
        private TextBox txtNum_inventario;
        private TextBox txtApaterno;
        private TextBox txtNombre;
        private DateTimePicker dtpProgramado;
        private DateTimePicker dtpDevolucion;
        private DateTimePicker dtpPrestamo;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnEliminar;
        private Button btnActualizar;
        private Button btnGuardar;
        private DataGridView dataGridView1;
        private TextBox txtBusqueda;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private DataGridView dgvPrestamo;
        private Label label8;
        private TabPage tabPage2;
        private DataGridView dgvDevolucion;
        private Label label10;
        private Button btnRealizar;
        private Button btnAgregar;
        private Label label5;
        private Label label7;
        private TextBox txtBusquedaDevolucion;
        private ComboBox comboBox1;
    }
}