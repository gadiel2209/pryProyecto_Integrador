using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace pryProyecto_Integrador
{
    internal class clsCarrera
    {
        private string carrera;
        private int idCarrera;
        private DataTable tabla;
        private MySqlCommand insertar;
        private MySqlCommand actualizar;
        private MySqlCommand eliminar;


        public string Carrera { get => carrera; set => carrera = value; }
        public int IdCarrera { get => idCarrera; set => idCarrera = value; }

        public DataTable CargarDataGrid()
        {
            tabla = new DataTable();
            try
            {
                clsConexion conexionBD = new clsConexion(); tabla = new DataTable();
                using (var conexion = conexionBD.Abrirconexion())
                {
                    string sql = "select idcarrera AS Clave, carrera AS Carreras from tblcarrera;";
                    using (var consulta = new MySqlDataAdapter(sql, conexion))
                    {
                        consulta.Fill(tabla);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
            return tabla;
        }
        public void validarcamposvacios()
        {
            if (string.IsNullOrWhiteSpace(carrera))
            {
                throw new Exception("El campo carrera no puede quedar vacío");
            }
        }

        public string Guardar()
        {
            
            try
            {
                string salida = " ";
                validarcamposvacios();
                clsConexion conexionBD = new clsConexion();
                using (var conexion = conexionBD.Abrirconexion())
                {
                    string sql = "insert into tblcarrera(carrera) values(@carrera);";
                    using (insertar = new MySqlCommand(sql, conexion))
                    {
                        insertar.Parameters.AddWithValue("@carrera", carrera);
                        int filasafectadas = insertar.ExecuteNonQuery();
                        if (filasafectadas > 0)
                            salida = "Los datos se agregaron correctamente";
                        else
                            salida = "Error. No se guardaron los datos";
                        return salida;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
            
        }
        public void LimpiarCajas(Control cajasdetexto)
        {
            foreach (Control caja in cajasdetexto.Controls)
            {
                if (caja is TextBox datos)
                {
                    datos.Clear();
                }
            }
        }
        public string Actualizar()
        {
            string salida = " ";
            try
            {
                clsConexion conexionBD = new clsConexion();
                using (var conexion = conexionBD.Abrirconexion())
                {
                    string sql = "UPDATE tblcarrera SET carrera=@carrera WHERE idcarrera=@idcarrera;";
                    using (actualizar = new MySqlCommand(sql, conexion))
                    {
                        actualizar.Parameters.AddWithValue("@idcarrera", idCarrera);
                        actualizar.Parameters.AddWithValue("@carrera", carrera);
                        int filasagregadas = actualizar.ExecuteNonQuery();
                        if (filasagregadas > 0)
                        {
                            salida = "Los datos se actualizaron correctamente";
                        }
                        else
                        {
                            salida = "Error. No se pudo actualizar los datos";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
            return salida;
        }

        public string Eliminar()
        {
            string salida = " ";
            try
            {
                clsConexion conexionBD = new clsConexion();
                using (var conexion = conexionBD.Abrirconexion())
                {
                    string sql = "DELETE FROM tblcarrera WHERE idcarrera=@idcarrera";
                    using (eliminar = new MySqlCommand(sql, conexion))
                    {
                        eliminar.Parameters.AddWithValue("@idcarrera", idCarrera);
                        int filasafectadas = eliminar.ExecuteNonQuery();
                        if (filasafectadas > 0)
                        {
                            salida = "Los datos se eliminaron correctamente";
                        }
                        else
                        {
                            salida = "Error. No se pudo eliminar los datos, no hay dependencia";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
            return salida;
        }
        public DataTable ConsultarCarrera()
        {
            clsConexion conexionBD = new clsConexion(); tabla = new DataTable();
            using (var conexion = conexionBD.Abrirconexion())
            {
                string sql = "select idcarrera AS Clave, carrera AS Carreras from tblcarrera WHERE carrera  LIKE @carrera";
                using (var consultar = new MySqlCommand(sql, conexion))
                {
                    consultar.Parameters.AddWithValue("@carrera", "%" + carrera + "%");
                    var adaptador = new MySqlDataAdapter(consultar);
                    adaptador.Fill(tabla);  
                }
            }
            return tabla;
        }
        public void ValidarCamposVacios()
        {
            if (string.IsNullOrWhiteSpace(carrera))
            {
                throw new Exception("EL campo carrera no puede quedar vacia");
            }

        }
    }
}
