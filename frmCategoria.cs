using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryProyecto_Integrador
{
    public partial class frmCategoria : Form
    {
        clsCategoria tipoequipo;
        int idtipoequipo;
        public frmCategoria()
        {
            InitializeComponent();
            tipoequipo = new clsCategoria();
            dgvTipoEquipo.DataSource = null;
            dgvTipoEquipo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTipoEquipo.DataSource = tipoequipo.cargardatagread();

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            tipoequipo = new clsCategoria();
            try
            {
                tipoequipo.TipoEquipo = txtTipoEquipo.Text;

                
                MessageBox.Show(tipoequipo.Guardar());

                dgvTipoEquipo.DataSource = null;
                dgvTipoEquipo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvTipoEquipo.DataSource = tipoequipo.cargardatagread();

                tipoequipo.LimpiarCajas(this);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            tipoequipo = new clsCategoria();
            try
            {
                tipoequipo.Idtipoequipo = idtipoequipo;
                tipoequipo.TipoEquipo = txtTipoEquipo.Text;

                string salida = tipoequipo.Actualizardatos();
                MessageBox.Show(salida);

                dgvTipoEquipo.DataSource = null;
                dgvTipoEquipo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvTipoEquipo.DataSource = tipoequipo.cargardatagread();

                tipoequipo.LimpiarCajas(this);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            tipoequipo = new clsCategoria();
            try
            {
                tipoequipo.Idtipoequipo = idtipoequipo;
                tipoequipo.TipoEquipo = txtTipoEquipo.Text;

                 var resp = MessageBox.Show("estas seguro de elimiar la informacion", "Alerta !!!!!!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (resp == DialogResult.Yes)
                {
                    string Salida = tipoequipo.eliminarDatos();
                    MessageBox.Show(Salida);
                }

                dgvTipoEquipo.DataSource = null;
                dgvTipoEquipo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvTipoEquipo.DataSource = tipoequipo.cargardatagread();

                tipoequipo.LimpiarCajas(this);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        private void txtBusqueda_TextChanged(object sender, EventArgs e)
        {
            tipoequipo.TipoEquipo = txtBusqueda.Text;
            dgvTipoEquipo.DataSource = null;
            dgvTipoEquipo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTipoEquipo.DataSource = tipoequipo.CONSUTARDATOS();
        }

        private void dgvTipoEquipo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var fila = dgvTipoEquipo.CurrentRow;
            idtipoequipo = int.Parse(fila.Cells[0].Value.ToString());
            txtTipoEquipo.Text = fila.Cells[1].Value.ToString();
            btnGuardar.Enabled = false;
            btnActualizar.Enabled = true;
            btnEliminar.Enabled = true;
        }

        private void frmCategoria_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.N)
            {
                tipoequipo.LimpiarCajas(this);
                btnGuardar.Enabled = true;
                btnActualizar.Enabled = false;
                btnEliminar.Enabled = false;
            }
        }
    }
}
