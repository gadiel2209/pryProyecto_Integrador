namespace pryProyecto_Integrador
{
    partial class frmCarrera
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
            label2 = new Label();
            label1 = new Label();
            btnActualizar = new Button();
            txtBusqueda = new TextBox();
            btnEliminar = new Button();
            btnGuardar = new Button();
            txtCarrera = new TextBox();
            dgvCarrera = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCarrera).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(589, 140);
            label2.Name = "label2";
            label2.Size = new Size(396, 22);
            label2.TabIndex = 17;
            label2.Text = "Ctrl + N Para Guardar Una Nueva Carrera";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(489, 86);
            label1.Name = "label1";
            label1.Size = new Size(228, 32);
            label1.TabIndex = 16;
            label1.Text = "Agregar carrera";
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(23, 162, 84);
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.Enabled = false;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("Century Gothic", 16F);
            btnActualizar.Location = new Point(515, 263);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(150, 40);
            btnActualizar.TabIndex = 15;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // txtBusqueda
            // 
            txtBusqueda.BackColor = Color.FromArgb(217, 217, 217);
            txtBusqueda.BorderStyle = BorderStyle.FixedSingle;
            txtBusqueda.Cursor = Cursors.IBeam;
            txtBusqueda.Font = new Font("Century Gothic", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBusqueda.Location = new Point(605, 321);
            txtBusqueda.Name = "txtBusqueda";
            txtBusqueda.PlaceholderText = "Ingrese la carrera...";
            txtBusqueda.Size = new Size(370, 41);
            txtBusqueda.TabIndex = 14;
            txtBusqueda.TextChanged += txtBusqueda_TextChanged;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(23, 162, 84);
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Century Gothic", 16F);
            btnEliminar.Location = new Point(685, 263);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(150, 40);
            btnEliminar.TabIndex = 13;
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
            btnGuardar.Location = new Point(342, 263);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(150, 40);
            btnGuardar.TabIndex = 12;
            btnGuardar.Text = "Agregar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtCarrera
            // 
            txtCarrera.BackColor = Color.FromArgb(217, 217, 217);
            txtCarrera.BorderStyle = BorderStyle.FixedSingle;
            txtCarrera.Cursor = Cursors.IBeam;
            txtCarrera.Font = new Font("Century Gothic", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCarrera.Location = new Point(381, 185);
            txtCarrera.Name = "txtCarrera";
            txtCarrera.PlaceholderText = "Ingrese la carrera";
            txtCarrera.RightToLeft = RightToLeft.No;
            txtCarrera.Size = new Size(370, 41);
            txtCarrera.TabIndex = 11;
            // 
            // dgvCarrera
            // 
            dgvCarrera.AllowUserToAddRows = false;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Century Gothic", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvCarrera.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvCarrera.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCarrera.Cursor = Cursors.Hand;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Century Gothic", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvCarrera.DefaultCellStyle = dataGridViewCellStyle2;
            dgvCarrera.Location = new Point(188, 368);
            dgvCarrera.Name = "dgvCarrera";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Century Gothic", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvCarrera.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvCarrera.Size = new Size(787, 242);
            dgvCarrera.TabIndex = 10;
            dgvCarrera.CellClick += dgvCarrera_CellClick;
            // 
            // frmCarrera
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(211, 227, 205);
            ClientSize = new Size(1196, 815);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnActualizar);
            Controls.Add(txtBusqueda);
            Controls.Add(btnEliminar);
            Controls.Add(btnGuardar);
            Controls.Add(txtCarrera);
            Controls.Add(dgvCarrera);
            KeyPreview = true;
            Name = "frmCarrera";
            Text = " ";
            KeyDown += frmCarrera_KeyDown;
            ((System.ComponentModel.ISupportInitialize)dgvCarrera).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Label label1;
        private Button btnActualizar;
        private TextBox txtBusqueda;
        private Button btnEliminar;
        private Button btnGuardar;
        private TextBox txtCarrera;
        private DataGridView dgvCarrera;
    }
}