namespace pryProyecto_Integrador
{
    partial class frmPrincipal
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
            panel1 = new Panel();
            label5 = new Label();
            pcbCerrarsesion = new PictureBox();
            pcbAgregarusuario = new PictureBox();
            pcbPrestamo = new PictureBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            pcbInventario = new PictureBox();
            pictureBox6 = new PictureBox();
            pnlContenedor = new Panel();
            lblRol = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcbCerrarsesion).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbAgregarusuario).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbPrestamo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbInventario).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 122, 61);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(pcbCerrarsesion);
            panel1.Controls.Add(pcbAgregarusuario);
            panel1.Controls.Add(pcbPrestamo);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pcbInventario);
            panel1.Location = new Point(-2, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1906, 58);
            panel1.TabIndex = 0;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(1720, 21);
            label5.Name = "label5";
            label5.Size = new Size(185, 33);
            label5.TabIndex = 2;
            label5.Text = "Cerrar Sesión";
            // 
            // pcbCerrarsesion
            // 
            pcbCerrarsesion.Image = Properties.Resources.user;
            pcbCerrarsesion.Location = new Point(1649, 3);
            pcbCerrarsesion.Name = "pcbCerrarsesion";
            pcbCerrarsesion.Size = new Size(65, 53);
            pcbCerrarsesion.SizeMode = PictureBoxSizeMode.Zoom;
            pcbCerrarsesion.TabIndex = 2;
            pcbCerrarsesion.TabStop = false;
            pcbCerrarsesion.Click += pcbCerrarsesion_Click;
            // 
            // pcbAgregarusuario
            // 
            pcbAgregarusuario.Cursor = Cursors.Hand;
            pcbAgregarusuario.Image = Properties.Resources.add_user;
            pcbAgregarusuario.Location = new Point(484, 0);
            pcbAgregarusuario.Name = "pcbAgregarusuario";
            pcbAgregarusuario.Size = new Size(70, 58);
            pcbAgregarusuario.SizeMode = PictureBoxSizeMode.Zoom;
            pcbAgregarusuario.TabIndex = 2;
            pcbAgregarusuario.TabStop = false;
            pcbAgregarusuario.Click += pcbAgregarusuario_Click;
            // 
            // pcbPrestamo
            // 
            pcbPrestamo.Cursor = Cursors.Hand;
            pcbPrestamo.Image = Properties.Resources.sensible;
            pcbPrestamo.Location = new Point(233, 3);
            pcbPrestamo.Name = "pcbPrestamo";
            pcbPrestamo.Size = new Size(70, 58);
            pcbPrestamo.SizeMode = PictureBoxSizeMode.Zoom;
            pcbPrestamo.TabIndex = 2;
            pcbPrestamo.TabStop = false;
            pcbPrestamo.Click += pcbPrestamo_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(560, 21);
            label3.Name = "label3";
            label3.Size = new Size(222, 33);
            label3.TabIndex = 1;
            label3.Text = "Agregar Usuario";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(309, 23);
            label2.Name = "label2";
            label2.Size = new Size(185, 33);
            label2.TabIndex = 1;
            label2.Text = "Movimientos";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(79, 21);
            label1.Name = "label1";
            label1.Size = new Size(148, 33);
            label1.TabIndex = 1;
            label1.Text = "Inventario";
            // 
            // pcbInventario
            // 
            pcbInventario.Cursor = Cursors.Hand;
            pcbInventario.Image = Properties.Resources.inventory;
            pcbInventario.Location = new Point(3, 0);
            pcbInventario.Name = "pcbInventario";
            pcbInventario.Size = new Size(70, 58);
            pcbInventario.SizeMode = PictureBoxSizeMode.Zoom;
            pcbInventario.TabIndex = 0;
            pcbInventario.TabStop = false;
            pcbInventario.Click += pcbInventario_Click;
            // 
            // pictureBox6
            // 
            pictureBox6.Image = Properties.Resources.Loan__1_;
            pictureBox6.Location = new Point(34, 223);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(540, 543);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 1;
            pictureBox6.TabStop = false;
            // 
            // pnlContenedor
            // 
            pnlContenedor.BackColor = Color.FromArgb(211, 227, 205);
            pnlContenedor.Location = new Point(680, 111);
            pnlContenedor.Name = "pnlContenedor";
            pnlContenedor.Size = new Size(1212, 854);
            pnlContenedor.TabIndex = 2;
            // 
            // lblRol
            // 
            lblRol.AutoSize = true;
            lblRol.BackColor = Color.FromArgb(211, 227, 205);
            lblRol.Font = new Font("Century Gothic", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRol.Location = new Point(77, 838);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(35, 24);
            lblRol.TabIndex = 3;
            lblRol.Text = "rol";
            lblRol.Click += lblRol_Click;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.White;
            ClientSize = new Size(1904, 1041);
            Controls.Add(lblRol);
            Controls.Add(pnlContenedor);
            Controls.Add(pictureBox6);
            Controls.Add(panel1);
            Name = "frmPrincipal";
            Text = "Sistema de Préstamo";
            Load += frmPrincipal_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pcbCerrarsesion).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbAgregarusuario).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbPrestamo).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbInventario).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private PictureBox pcbInventario;
        private PictureBox pcbCerrarsesion;
        private PictureBox pcbPrestamo;
        private Label label2;
        private Label label5;
        private PictureBox pcbAgregarusuario;
        private Label label3;
        private PictureBox pictureBox6;
        private Panel pnlContenedor;
        private ToolStripMenuItem menuToolStripMenuItem;
        private ToolStripMenuItem marcaToolStripMenuItem;
        private Label lblRol;
    }
}