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
    public partial class frmAgregarEncargado : Form
    {
        clsAgregarEncargado AgregarEncargado;
        int id_usuario_seleccionado;
        public frmAgregarEncargado()
        {
            InitializeComponent();
            AgregarEncargado = new clsAgregarEncargado();

            // 1. Configurar ComboBox Rol
            cmbrol.DataSource = null;
            cmbrol.DataSource = AgregarEncargado.cargarcomborol();
            cmbrol.DisplayMember = "nombre";  // CAMBIO: Ahora buscamos la columna 'nombre'
            cmbrol.ValueMember = "id_rol";    // CAMBIO: Ahora buscamos 'id_rol'

            // Validar si hay datos para evitar errores
            if (cmbrol.Items.Count > 0)
                cmbrol.SelectedIndex = 0;

            dgvAgregar_usuario.DataSource = null;
            dgvAgregar_usuario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            try
            {
                dgvAgregar_usuario.DataSource = AgregarEncargado.CargarGrid();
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
                AgregarEncargado = new clsAgregarEncargado();

                // Asignar valores a las propiedades nuevas
                AgregarEncargado.Nombre = txtNombre.Text;
                AgregarEncargado.Ap_paterno = txtApaterno.Text; // Nombre propiedad corregido
                AgregarEncargado.Ap_materno = txtAmaterno.Text; // Nombre propiedad corregido
                AgregarEncargado.Correo = txtCorreo.Text;
                AgregarEncargado.Password = txtPassword.Text;
                AgregarEncargado.Usuario = txtUsuario.Text;     // 'txtUsuario' ahora es el nombre de usuario

                // NOTA: Colonia, Calle, Num_Casa y Telefono se eliminaron porque no están en tu BD 'usuarios'

                if (cmbrol.SelectedValue != null)
                {
                    AgregarEncargado.Id_rol = int.Parse(cmbrol.SelectedValue.ToString());
                }

                string salida = AgregarEncargado.Guardar();
                MessageBox.Show(salida);

                dgvAgregar_usuario.DataSource = null;
                dgvAgregar_usuario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvAgregar_usuario.DataSource = AgregarEncargado.CargarGrid();

                AgregarEncargado.LimpiarComboBox(cmbrol);
                AgregarEncargado.LimpiarCajas(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvAgregar_usuario_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dgvAgregar_usuario.CurrentRow != null)
                {
                    var fila = dgvAgregar_usuario.CurrentRow;

                    // El orden depende de tu consulta SELECT en clsAgregarEncargado
                    // 0: id_usuario, 1: Nombre, 2: Ap_Paterno, 3: Ap_Materno, 
                    // 4: Correo, 5: Usuario, 6: Clave Rol, 7: Fecha

                    id_usuario_seleccionado = int.Parse(fila.Cells[0].Value.ToString());
                    txtNombre.Text = fila.Cells[1].Value.ToString();
                    txtApaterno.Text = fila.Cells[2].Value.ToString();
                    txtAmaterno.Text = fila.Cells[3].Value.ToString();
                    txtCorreo.Text = fila.Cells[4].Value.ToString();
                    txtUsuario.Text = fila.Cells[5].Value.ToString(); // Usuario

                    // NOTA: La contraseña NO se trae de la BD por seguridad.
                    // El campo txtPassword quedará vacío o puedes poner un placeholder.
                    txtPassword.Clear();

                    // Asignar el Rol en el ComboBox
                    if (fila.Cells[6].Value != null)
                    {
                        cmbrol.SelectedValue = fila.Cells[6].Value;
                    }

                    // Habilitar botones
                    btnGuardar.Enabled = false;
                    btnActualizar.Enabled = true;
                    btnEliminar.Enabled = true;
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            btnGuardar.Enabled = false;
            btnActualizar.Enabled = true;
            btnEliminar.Enabled = true;

        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                AgregarEncargado = new clsAgregarEncargado();

                // Usamos la variable global donde guardamos el ID al hacer click
                AgregarEncargado.Id_usuario = id_usuario_seleccionado;

                AgregarEncargado.Nombre = txtNombre.Text;
                AgregarEncargado.Ap_paterno = txtApaterno.Text;
                AgregarEncargado.Ap_materno = txtAmaterno.Text;
                AgregarEncargado.Correo = txtCorreo.Text;
                AgregarEncargado.Usuario = txtUsuario.Text;
                AgregarEncargado.Password = txtPassword.Text; // Se actualizará la contraseña si escriben una nueva

                if (cmbrol.SelectedValue != null)
                {
                    AgregarEncargado.Id_rol = int.Parse(cmbrol.SelectedValue.ToString());
                }

                AgregarEncargado.LimpiarComboBox(cmbrol);

                string salida = AgregarEncargado.Actualizar();
                MessageBox.Show(salida);

                dgvAgregar_usuario.DataSource = null;
                dgvAgregar_usuario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvAgregar_usuario.DataSource = AgregarEncargado.CargarGrid();

                AgregarEncargado.LimpiarCajas(this);
                // Resetear estado de botones
                btnGuardar.Enabled = true;
                btnActualizar.Enabled = false;
                btnEliminar.Enabled = false;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            AgregarEncargado = new clsAgregarEncargado();
            AgregarEncargado.Id_usuario = id_usuario_seleccionado;

            var resp = MessageBox.Show("¿Estás seguro de eliminar la información?", "Alerta", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (resp == DialogResult.Yes)
            {
                string Salida = AgregarEncargado.Eliminar();
                MessageBox.Show(Salida);

                dgvAgregar_usuario.DataSource = null;
                dgvAgregar_usuario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvAgregar_usuario.DataSource = AgregarEncargado.CargarGrid();

                AgregarEncargado.LimpiarCajas(this);
                btnGuardar.Enabled = true;
                btnActualizar.Enabled = false;
                btnEliminar.Enabled = false;
            }
        }

        private void frmAgregarEncargado_Load(object sender, EventArgs e)
        {
            // Estado inicial de botones
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        private void frmAgregarEncargado_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.N)
            {
                AgregarEncargado.LimpiarComboBox(cmbrol);
                AgregarEncargado.LimpiarCajas(this);
                btnGuardar.Enabled = true;
                btnActualizar.Enabled = false;
                btnEliminar.Enabled = false;
            }
        }

        private void txtBusqueda_TextChanged(object sender, EventArgs e)
        {
            AgregarEncargado.Nombre = txtBusqueda.Text;
            dgvAgregar_usuario.DataSource = null;
            dgvAgregar_usuario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvAgregar_usuario.DataSource = AgregarEncargado.ConsultarUsuario(); // Método actualizado a ConsultarUsuario
        }
    }
}
