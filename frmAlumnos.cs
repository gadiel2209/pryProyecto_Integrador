 using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryProyecto_Integrador
{
    public partial class frmAlumnos : Form
    {
        clsAlumnos alumnos;
        int idAlumno;
        public frmAlumnos()
        {

            InitializeComponent();
            alumnos = new clsAlumnos();

            cmbCarrera.DataSource = null;
            cmbCarrera.DataSource = alumnos.cargarcombocarrera();
            cmbCarrera.DisplayMember = "carrera";
            cmbCarrera.ValueMember = "idcarrera";
            cmbCarrera.SelectedIndex = 0;

            dgvAlumno.DataSource = null;
            dgvAlumno.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvAlumno.DataSource = alumnos.cargargrid();
        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                alumnos = new clsAlumnos();
                alumnos.Matricula = txtMatricula.Text;
                alumnos.Nombre = txtNombre.Text;
                alumnos.APaterno = txtApaterno.Text;
                alumnos.AMaterno = txtAmaterno.Text;
                alumnos.Correo = txtCorreo.Text;
                alumnos.Telefono = txtTelefono.Text;
                alumnos.Colonia = txtColonia.Text;
                alumnos.Calle = txtCalle.Text;
                alumnos.Num_casa = txtNum_casa.Text;
               
                alumnos.Idcarrera = int.Parse(cmbCarrera.SelectedValue.ToString());
                

                string salida = alumnos.Guardar();
                MessageBox.Show(salida);

                dgvAlumno.DataSource = null;
                dgvAlumno.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvAlumno.DataSource = alumnos.cargargrid();

                alumnos.ValidarCombo(cmbCarrera, "");
                alumnos.LimpiarComboBox(cmbCarrera);
                alumnos.LimpiarCajas(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            alumnos = new clsAlumnos();
            alumnos.IdAlumno = idAlumno.ToString();
            alumnos.Matricula = txtMatricula.Text;
            alumnos.Nombre = txtNombre.Text;
            alumnos.APaterno = txtApaterno.Text;
            alumnos.AMaterno = txtAmaterno.Text;
            alumnos.Correo = txtCorreo.Text;
            alumnos.Telefono = txtTelefono.Text;
            alumnos.Colonia = txtColonia.Text;
            alumnos.Calle = txtCalle.Text;
            alumnos.Num_casa = txtNum_casa.Text;
            alumnos.Idcarrera = int.Parse(cmbCarrera.SelectedValue.ToString());
            alumnos.LimpiarComboBox(cmbCarrera);

            string salida = alumnos.Actualizar();
            MessageBox.Show(salida);

            dgvAlumno.DataSource = null;
            dgvAlumno.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvAlumno.DataSource = alumnos.cargargrid();

            alumnos.LimpiarCajas(this);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            alumnos = new clsAlumnos();
            alumnos.IdAlumno = idAlumno.ToString();

            var resp = MessageBox.Show("estas seguro de elimiar la informacion", "Alerta !!!!!!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (resp == DialogResult.Yes)
            {
                string Salida = alumnos.Eliminar();
                MessageBox.Show(Salida);
            }

            dgvAlumno.DataSource = null;
            dgvAlumno.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvAlumno.DataSource = alumnos.cargargrid();

            alumnos.LimpiarCajas(this);
        }

        private void dgvAlumno_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var fila = dgvAlumno.CurrentRow;
            idAlumno = int.Parse(fila.Cells[0].Value.ToString());
            txtMatricula.Text = fila.Cells[1].Value.ToString();
            txtNombre.Text = fila.Cells[2].Value.ToString();
            txtApaterno.Text = fila.Cells[3].Value.ToString();
            txtAmaterno.Text = fila.Cells[4].Value.ToString();
            txtCorreo.Text = fila.Cells[5].Value.ToString();
            txtTelefono.Text = fila.Cells[6].Value.ToString();
            txtColonia.Text = fila.Cells[7].Value.ToString();
            txtCalle.Text = fila.Cells[8].Value.ToString();
            txtNum_casa.Text = fila.Cells[9].Value.ToString();
            alumnos.LimpiarComboBox(cmbCarrera);
            cmbCarrera.SelectedValue = fila.Cells[10].Value;

            btnGuardar.Enabled = false;
            btnActualizar.Enabled = true;
            btnEliminar.Enabled = true;
        }

        private void frmAlumnos_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.N)
            {
                alumnos.LimpiarComboBox(cmbCarrera);
                alumnos.LimpiarCajas(this);
                btnGuardar.Enabled = true;
                btnActualizar.Enabled = false;
                btnEliminar.Enabled = false;
            }
        }

        private void frmAlumnos_Load_1(object sender, EventArgs e)
        {
            btnActualizar.Visible = true;
            btnEliminar.Visible = true;
        }

        private void txtBusqueda_TextChanged(object sender, EventArgs e)
        {
            alumnos.Matricula=txtBusqueda.Text;
            dgvAlumno.DataSource = null;
            dgvAlumno.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvAlumno.DataSource = alumnos.Consultaralumno();
        }
    }
}
