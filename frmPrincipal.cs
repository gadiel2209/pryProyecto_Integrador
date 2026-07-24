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
    public partial class frmPrincipal : Form
    {
        clsPrincipal principal;
        public frmPrincipal()
        {
            InitializeComponent();
            principal = new clsPrincipal();
            principal.Controlderoles(this);
            lblRol.Text="Tipo de usuario: "+ clsLogin.rol;
        }

        private void pcbInventario_Click(object sender, EventArgs e)
        {
            principal = new clsPrincipal();
            principal.agregaralcontenedor(new frmInventario(), pnlContenedor);
        }



        private void pcbAgregarusuario_Click(object sender, EventArgs e)
        {
            principal = new clsPrincipal();
            principal.agregaralcontenedor(new frmAgregarEncargado(), pnlContenedor);
        }

        private void pcbCategoria_Click(object sender, EventArgs e)
        {
            principal = new clsPrincipal();
            principal.agregaralcontenedor(new frmCategoria(), pnlContenedor);
        }

        private void marcaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            principal = new clsPrincipal();
            principal.agregaralcontenedor(new frmMarca(), pnlContenedor);
        }



        private void pcbPrestamo_Click(object sender, EventArgs e)
        {
            principal = new clsPrincipal();
            principal.agregaralcontenedor(new frmMovimientos(), pnlContenedor);
        }

        private void pcbMarca_Click(object sender, EventArgs e)
        {
            principal = new clsPrincipal();
            principal.agregaralcontenedor(new frmMarca(), pnlContenedor);
        }

        private void pcbAlumno_Click(object sender, EventArgs e)
        {
            principal = new clsPrincipal();
            principal.agregaralcontenedor(new frmAlumnos(), pnlContenedor);
        }

        private void pcbCerrarsesion_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void pcbCarrera_Click(object sender, EventArgs e)
        {
            principal = new clsPrincipal();
            principal.agregaralcontenedor(new frmCarrera(), pnlContenedor);
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void lblRol_Click(object sender, EventArgs e)
        {

        }
    }
}
