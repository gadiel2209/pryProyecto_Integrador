using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;

namespace pryProyecto_Integrador
{
    internal class clsConexion
    {
        private readonly string cadenaConexion = "server=82.180.172.154;user=u138650717_loan_ware;password=Polloloski123;Database=u138650717_loanware;";

        public MySqlConnection Abrirconexion()
        {

            try
            {
                var conexion = new MySqlConnection(cadenaConexion);

                conexion.Open();
                return conexion;

            }
            catch (Exception ex)
            {
                throw new Exception("Error al conectar la bse de datos" + ex.Message, ex);
            }
        }
    }
}