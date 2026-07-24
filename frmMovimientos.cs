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
    public partial class frmMovimientos : Form
    {
        private bool fechasellecionada = false;
        clsMovimientos prestamo;
        public frmMovimientos()
        {
            InitializeComponent();
            txtTrabajador.Text = clsLogin.Usuarioactual;
        }

        private void frmPrestamo_Load(object sender, EventArgs e)
        {
            dtpPrestamo.Format = DateTimePickerFormat.Custom;
            dtpPrestamo.CustomFormat = "dd/MM/yyyy";
            dtpDevolucion.Format = DateTimePickerFormat.Custom;
            dtpDevolucion.CustomFormat = "dd/MM/yyyy";
            txtNombre.Enabled = false;
            txtApaterno.Enabled = false;
            txtAmaterno.Enabled = false;
            txtTipo_equipo.Enabled = false;
            txtNum_serie.Enabled = false;
            txtTrabajador.Enabled = false;
        }

        private void dtpProgramado_ValueChanged(object sender, EventArgs e)
        {
            dtpProgramado.CustomFormat = "dd/MM/yyyy";
            fechasellecionada = true;

        }

        private void dtpDevolucion_ValueChanged(object sender, EventArgs e)
        {
            dtpDevolucion.CustomFormat = "dd/MM/yyyy";
            fechasellecionada = true;
        }

       
    }
}
