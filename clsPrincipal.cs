using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace pryProyecto_Integrador
{
    internal class clsPrincipal
    {
        private static Form misformsabiertos;
        public void agregaralcontenedor(Form formulario, Panel panel)
        {
            if (misformsabiertos != null)
            {
                misformsabiertos.Close();
                misformsabiertos.Dispose();
            }
            misformsabiertos = formulario;
            panel.Controls.Clear();

            //Configurar el formulario hijo
            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;
            panel.Controls.Add(formulario);

            panel.Tag = formulario;
            formulario.Show();
        }
        public void Controlderoles(Form formulario)
        {
            switch (clsLogin.rol)
            {
                case "Administrador":
                    Control pcbInventario = formulario.Controls.Find("pcbInventario", true).FirstOrDefault();
                    pcbInventario.Enabled = true;
                    Control pcbPrestamo = formulario.Controls.Find("pcbPrestamo", true).FirstOrDefault();
                    pcbInventario.Enabled = true;
                    Control pcbAgregarusuario = formulario.Controls.Find("pcbAgregarusuario", true).FirstOrDefault();
                    pcbAgregarusuario.Enabled = true;
                    Control pcbCerrarsesion = formulario.Controls.Find("pcbCerrarsesion", true).FirstOrDefault();
                    pcbCerrarsesion.Enabled = true;
                    break;
                case "Usuario":
                    pcbInventario = formulario.Controls.Find("pcbInventario", true).FirstOrDefault();
                    pcbInventario.Enabled = false;
                    pcbPrestamo = formulario.Controls.Find("pcbPrestamo", true).FirstOrDefault();
                    pcbPrestamo.Enabled = true;
                    pcbAgregarusuario = formulario.Controls.Find("pcbAgregarusuario", true).FirstOrDefault();
                    pcbAgregarusuario.Enabled = false;
                    pcbCerrarsesion = formulario.Controls.Find("pcbCerrarsesion", true).FirstOrDefault();
                    pcbCerrarsesion.Enabled = true;
                    break;
            }
        }
    }
}
