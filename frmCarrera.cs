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
    public partial class frmCarrera : Form
    {
        clsCarrera carrera;
        int idCarrera;
        public frmCarrera()
        {
            InitializeComponent();
            carrera = new clsCarrera();
            dgvCarrera.DataSource = null;
            dgvCarrera.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCarrera.DataSource = carrera.CargarDataGrid();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            carrera = new clsCarrera();
            try
            {
                carrera.Carrera = txtCarrera.Text;

                string salida = carrera.Guardar();
                MessageBox.Show(salida);

                dgvCarrera.DataSource = null;
                dgvCarrera.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvCarrera.DataSource = carrera.CargarDataGrid();

                carrera.LimpiarCajas(this);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            carrera = new clsCarrera();
            try
            {
                carrera.IdCarrera = idCarrera;
                carrera.Carrera = txtCarrera.Text;

                string salida = carrera.Actualizar();
                MessageBox.Show(salida);

                dgvCarrera.DataSource = null;
                dgvCarrera.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvCarrera.DataSource = carrera.CargarDataGrid();

                carrera.LimpiarCajas(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            carrera = new clsCarrera();
            try
            {
                carrera.IdCarrera = idCarrera;
                carrera.Carrera = txtCarrera.Text;

                var resp = MessageBox.Show("estas seguro de elimiar la informacion", "Alerta !!!!!!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (resp == DialogResult.Yes)
                {
                    string Salida = carrera.Eliminar();
                    MessageBox.Show(Salida);
                }

                dgvCarrera.DataSource = null;
                dgvCarrera.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvCarrera.DataSource = carrera.CargarDataGrid();

                carrera.LimpiarCajas(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtBusqueda_TextChanged(object sender, EventArgs e)
        {
            carrera.Carrera = txtBusqueda.Text;
            dgvCarrera.DataSource = null;
            dgvCarrera.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCarrera.DataSource = carrera.ConsultarCarrera();

        }

        private void dgvCarrera_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var fila = dgvCarrera.CurrentRow;
            idCarrera = int.Parse(fila.Cells[0].Value.ToString());
            txtCarrera.Text = fila.Cells[1].Value.ToString();
            btnGuardar.Enabled = false;
            btnActualizar.Enabled = true;
            btnEliminar.Enabled = true;
        }

        private void frmCarrera_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.N)
            {
                carrera.LimpiarCajas(this);
                btnGuardar.Enabled = true;
                btnActualizar.Enabled = false;
                btnEliminar.Enabled = false;
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
