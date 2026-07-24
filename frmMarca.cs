using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;
using System.Windows.Forms;

namespace pryProyecto_Integrador
{
    public partial class frmMarca : Form
    {
        clsMarca marca;
        int idmarca;
        public frmMarca()
        {
            InitializeComponent();
            marca = new clsMarca();
            dgvMarca.DataSource = null;
            dgvMarca.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            try
            {
                dgvMarca.DataSource = marca.Cargargrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                marca = new clsMarca();
                marca.Marca = txtmarca.Text;

                MessageBox.Show(marca.Guardar());

                dgvMarca.DataSource = null;
                dgvMarca.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvMarca.DataSource = marca.Cargargrid();

                marca.Limpiarcajas(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        private void btnEliminar_Click(object sender, EventArgs e)
        {

            marca = new clsMarca();
            marca.Idmarca = idmarca;
            var resp = MessageBox.Show("estas seguro de elimiar la informacion", "Alerta !!!!!!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (resp == DialogResult.Yes)
            {
                string salida = marca.Eliminar();
                MessageBox.Show(salida);
            }
            dgvMarca.DataSource = null;
            dgvMarca.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMarca.DataSource = marca.Cargargrid();

            marca.Limpiarcajas(this);

        }

        private void frmMarca_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.N)
            {
                marca.Limpiarcajas(this);
                btnGuardar.Enabled = true;
                btnEliminar.Enabled = false;
            }
        }

        private void txtBusqueda_TextChanged(object sender, EventArgs e)
        {
            marca.Marca = txtBusqueda.Text;
            dgvMarca.DataSource = null;
            dgvMarca.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMarca.DataSource = marca.Consulta();
        }

        private void dgvMarca_SelectionChanged(object sender, EventArgs e)
        {
           
        }

        private void btnActualizar_Click_1(object sender, EventArgs e)
        {
            try
            {
                marca = new clsMarca();
                marca.Idmarca = idmarca;
                marca.Marca = txtmarca.Text;

                string salida = marca.Actualizar();
                MessageBox.Show(salida);

                dgvMarca.DataSource = null;
                dgvMarca.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvMarca.DataSource = marca.Cargargrid();
                marca.Limpiarcajas(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvMarca_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                var fila = dgvMarca.CurrentRow;
                idmarca = int.Parse(fila.Cells[0].Value.ToString());
                txtmarca.Text = fila.Cells[1].Value.ToString();
                btnGuardar.Enabled = false;
                btnEliminar.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
    }
}
