using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using pryProyecto_Integrador;


namespace pryProyecto_Integrador
{
    public partial class frmInventario : Form
    {
        clsInventario inventario;
        int id_inventario_seleccionado;
        public frmInventario()
        {
            InitializeComponent();

            inventario = new clsInventario();

            // 1. Setup Categories
            cmbcategoria.DataSource = null;
            cmbcategoria.DataSource = inventario.cargarcombocategoria();
            cmbcategoria.DisplayMember = "nombre";      // Changed to 'nombre' based on standard DB practice (or 'categoria' if you kept it)
            cmbcategoria.ValueMember = "id_categoria";  // Updated to match DB column
            cmbcategoria.SelectedIndex = 0;

            // 2. Setup Brands (Marca)
            cmbMarca.DataSource = null;
            cmbMarca.DataSource = inventario.cargarcombomarca();
            cmbMarca.DisplayMember = "nombre";          // Changed to 'nombre' (or 'marca')
            cmbMarca.ValueMember = "id_marca";          // Updated to match DB column
            cmbMarca.SelectedIndex = 0;

            // 3. Setup Colors
            cmbColor.DataSource = null;
            cmbColor.DataSource = inventario.cargarcombocolor();
            cmbColor.DisplayMember = "nombre";          // Changed to 'nombre' (or 'color')
            cmbColor.ValueMember = "id_color";          // Updated to match DB column
            cmbColor.SelectedIndex = 0;


            dgvInventario.DataSource = null;
            dgvInventario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvInventario.DataSource = inventario.cargargrid();
        }


        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                inventario = new clsInventario();
                inventario.Num_inventario = txtNum_inventario.Text;
                inventario.Num_serie = txtnum_serie.Text;

                inventario.Id_categoria = Convert.ToInt32(cmbcategoria.SelectedValue);
                inventario.Id_marca = Convert.ToInt32(cmbMarca.SelectedValue);
                inventario.Id_color = Convert.ToInt32(cmbColor.SelectedValue);


                string salida = inventario.Guardar();
                MessageBox.Show(salida);

                dgvInventario.DataSource = null;
                dgvInventario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvInventario.DataSource = inventario.cargargrid();

                inventario.ValidarCombo(cmbEsatado, "");
                inventario.ValidarCombo(cmbColor, "");
                inventario.ValidarCombo(cmbMarca, "");
                inventario.ValidarCombo(cmbcategoria, "");
                inventario.LimpiarComboBox(this);
                inventario.LimpiarCajas(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                inventario = new clsInventario();
                inventario.Id_inventario = id_inventario_seleccionado; // Using the global ID variable
                inventario.Num_inventario = txtNum_inventario.Text;
                inventario.Num_serie = txtnum_serie.Text;

                inventario.Id_categoria = Convert.ToInt32(cmbcategoria.SelectedValue);
                inventario.Id_marca = Convert.ToInt32(cmbMarca.SelectedValue);
                inventario.Id_color = Convert.ToInt32(cmbColor.SelectedValue);
                // Removed Idestado

                string salida = inventario.Actualizar();
                MessageBox.Show(salida);
                dgvInventario.DataSource = null;
                dgvInventario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvInventario.DataSource = inventario.cargargrid();

                inventario.LimpiarCajas(this);
            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                inventario = new clsInventario();
                inventario.Id_inventario = id_inventario_seleccionado;

                var resp = MessageBox.Show("¿Está seguro de eliminar la información?", "Alerta", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (resp == DialogResult.Yes)
                {
                    string Salida = inventario.Eliminar();
                    MessageBox.Show(Salida);

                    dgvInventario.DataSource = null;
                    dgvInventario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dgvInventario.DataSource = inventario.cargargrid();
                    inventario.LimpiarCajas(this);
                    inventario.LimpiarComboBox(this);

                    btnGuardar.Enabled = true;
                    btnActualizar.Enabled = false;
                    btnEliminar.Enabled = false;
                }

                inventario.LimpiarCajas(this);
            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void txtBusqueda_TextChanged(object sender, EventArgs e)
        {
            inventario.Num_inventario = txtBusqueda.Text;
            dgvInventario.DataSource = null;
            dgvInventario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvInventario.DataSource = inventario.consultarinventario();
        }

        private void dgvInventario_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (dgvInventario.CurrentRow != null) // Pequeña protección por si clicas cabeceras
            {
                var fila = dgvInventario.CurrentRow;

                // 1. Obtener el ID para usarlo luego al actualizar/eliminar
                id_inventario_seleccionado = int.Parse(fila.Cells[0].Value.ToString());

                // 2. Cargar cajas de texto
                txtNum_inventario.Text = fila.Cells[1].Value.ToString();
                txtnum_serie.Text = fila.Cells[2].Value.ToString();

                // 3. Cargar ComboBoxes usando .Text porque la grilla tiene NOMBRES
                cmbcategoria.Text = fila.Cells[3].Value.ToString();
                cmbMarca.Text = fila.Cells[4].Value.ToString();
                cmbColor.Text = fila.Cells[5].Value.ToString();

                // 4. Habilitar botones
                btnGuardar.Enabled = false;
                btnActualizar.Enabled = true;
                btnEliminar.Enabled = true;
            }
        }

        private void frmInventario_Load(object sender, EventArgs e)
        {
            btnActualizar.Visible = true;
            btnEliminar.Visible = true;
        }

        private void frmInventario_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.N)
            {
                inventario.LimpiarComboBox(this);
                inventario.LimpiarCajas(this);

                btnGuardar.Enabled = true;
                btnActualizar.Enabled = false;
                btnEliminar.Enabled = false;
            }
        }

    }
}