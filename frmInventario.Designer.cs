namespace pryProyecto_Integrador
{
    partial class frmInventario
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
            cmbcategoria = new ComboBox();
            txtnum_serie = new TextBox();
            cmbMarca = new ComboBox();
            cmbColor = new ComboBox();
            label1 = new Label();
            dgvInventario = new DataGridView();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnGuardar = new Button();
            txtBusqueda = new TextBox();
            txtNum_inventario = new TextBox();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvInventario).BeginInit();
            SuspendLayout();
            // 
            // cmbcategoria
            // 
            cmbcategoria.Cursor = Cursors.Hand;
            cmbcategoria.Font = new Font("Century Gothic", 15.5F);
            cmbcategoria.FormattingEnabled = true;
            cmbcategoria.ImeMode = ImeMode.Off;
            cmbcategoria.Location = new Point(188, 200);
            cmbcategoria.Name = "cmbcategoria";
            cmbcategoria.Size = new Size(370, 32);
            cmbcategoria.TabIndex = 7;
            cmbcategoria.Text = "Selecione el tipo de equipo";
            // 
            // txtnum_serie
            // 
            txtnum_serie.BackColor = Color.FromArgb(217, 217, 217);
            txtnum_serie.BorderStyle = BorderStyle.FixedSingle;
            txtnum_serie.Cursor = Cursors.IBeam;
            txtnum_serie.Font = new Font("Century Gothic", 20.25F);
            txtnum_serie.Location = new Point(605, 120);
            txtnum_serie.Name = "txtnum_serie";
            txtnum_serie.PlaceholderText = "Num. de serie del equipo";
            txtnum_serie.Size = new Size(370, 41);
            txtnum_serie.TabIndex = 6;
            // 
            // cmbMarca
            // 
            cmbMarca.Cursor = Cursors.Hand;
            cmbMarca.Font = new Font("Century Gothic", 15.5F);
            cmbMarca.FormattingEnabled = true;
            cmbMarca.Location = new Point(605, 200);
            cmbMarca.Name = "cmbMarca";
            cmbMarca.Size = new Size(370, 32);
            cmbMarca.TabIndex = 7;
            cmbMarca.Text = "Selecione la marca";
            // 
            // cmbColor
            // 
            cmbColor.Cursor = Cursors.Hand;
            cmbColor.Font = new Font("Century Gothic", 15.5F);
            cmbColor.FormattingEnabled = true;
            cmbColor.Location = new Point(188, 270);
            cmbColor.Name = "cmbColor";
            cmbColor.Size = new Size(370, 32);
            cmbColor.TabIndex = 7;
            cmbColor.Text = "Selecione el color";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(478, 59);
            label1.Name = "label1";
            label1.Size = new Size(144, 32);
            label1.TabIndex = 17;
            label1.Text = "Inventario";
            // 
            // dgvInventario
            // 
            dgvInventario.AllowUserToAddRows = false;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Century Gothic", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvInventario.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvInventario.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInventario.Cursor = Cursors.Hand;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Century Gothic", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvInventario.DefaultCellStyle = dataGridViewCellStyle2;
            dgvInventario.Location = new Point(188, 496);
            dgvInventario.Name = "dgvInventario";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Century Gothic", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvInventario.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvInventario.Size = new Size(787, 242);
            dgvInventario.TabIndex = 18;
            dgvInventario.CellClick += dgvInventario_CellClick;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(23, 162, 84);
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.Enabled = false;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("Century Gothic", 16F);
            btnActualizar.Location = new Point(527, 360);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(150, 40);
            btnActualizar.TabIndex = 21;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(23, 162, 84);
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Century Gothic", 16F);
            btnEliminar.Location = new Point(702, 360);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(150, 40);
            btnEliminar.TabIndex = 20;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(23, 162, 84);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Century Gothic", 16F);
            btnGuardar.Location = new Point(351, 360);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(150, 40);
            btnGuardar.TabIndex = 19;
            btnGuardar.Text = "Agregar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtBusqueda
            // 
            txtBusqueda.BackColor = Color.FromArgb(217, 217, 217);
            txtBusqueda.BorderStyle = BorderStyle.FixedSingle;
            txtBusqueda.Cursor = Cursors.IBeam;
            txtBusqueda.Font = new Font("Century Gothic", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBusqueda.Location = new Point(605, 449);
            txtBusqueda.Name = "txtBusqueda";
            txtBusqueda.PlaceholderText = "Ingrese el num. Inventario";
            txtBusqueda.Size = new Size(370, 41);
            txtBusqueda.TabIndex = 22;
            txtBusqueda.TextChanged += txtBusqueda_TextChanged;
            // 
            // txtNum_inventario
            // 
            txtNum_inventario.BackColor = Color.FromArgb(217, 217, 217);
            txtNum_inventario.BorderStyle = BorderStyle.FixedSingle;
            txtNum_inventario.Cursor = Cursors.IBeam;
            txtNum_inventario.Font = new Font("Century Gothic", 20.25F);
            txtNum_inventario.Location = new Point(188, 120);
            txtNum_inventario.Name = "txtNum_inventario";
            txtNum_inventario.PlaceholderText = "Num. inventario del equipo";
            txtNum_inventario.Size = new Size(370, 41);
            txtNum_inventario.TabIndex = 23;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 14.25F);
            label2.Location = new Point(628, 67);
            label2.Name = "label2";
            label2.Size = new Size(396, 22);
            label2.TabIndex = 24;
            label2.Text = "Ctrl + N Para Guardar Una Nueva Carrera";
            // 
            // frmInventario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(211, 227, 205);
            ClientSize = new Size(1196, 815);
            Controls.Add(label2);
            Controls.Add(txtNum_inventario);
            Controls.Add(txtBusqueda);
            Controls.Add(btnActualizar);
            Controls.Add(btnEliminar);
            Controls.Add(btnGuardar);
            Controls.Add(dgvInventario);
            Controls.Add(label1);
            Controls.Add(cmbColor);
            Controls.Add(cmbMarca);
            Controls.Add(cmbcategoria);
            Controls.Add(txtnum_serie);
            KeyPreview = true;
            Name = "frmInventario";
            Text = "-";
            Load += frmInventario_Load;
            KeyDown += frmInventario_KeyDown;
            ((System.ComponentModel.ISupportInitialize)dgvInventario).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbcategoria;
        private TextBox txtnum_serie;
        private ComboBox cmbMarca;
        private ComboBox cmbColor;
        private Label label1;
        private DataGridView dgvInventario;
        private Button btnActualizar;
        private Button btnEliminar;
        private Button btnGuardar;
        private TextBox txtBusqueda;
        private TextBox txtNum_inventario;
        private Label label2;
        private ComboBox cmbEsatado;
    }
}