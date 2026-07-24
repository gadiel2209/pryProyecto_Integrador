using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace pryProyecto_Integrador
{
    internal class clsCategoria
    {
        private string tipoEquipo;
        private int idtipoequipo;

        public string TipoEquipo { get => tipoEquipo; set => tipoEquipo = value; }
        public int Idtipoequipo { get => idtipoequipo; set => idtipoequipo = value; }

        //PERMITE REALIZAR DIVERSAS OPERACIONES EM LA BASE DE DATOS
        MySqlCommand Insertar;
        MySqlCommand Actualizar;
        MySqlCommand Eliminar;
        //REPRESENTACION DE LA BASE DE DATOS
        private DataTable tabla;

        public DataTable cargardatagread()
        {
            try 
            {
                clsConexion conexionbd = new clsConexion(); tabla = new DataTable();
                using (var conexion = conexionbd.Abrirconexion())
                {
                    if (conexion != null)
                    {
                        string sql = "select idcategoria AS Clave,categoria As Categoria from tblcategoria";
                        var consulta = new MySqlDataAdapter(sql, conexion);

                        consulta.Fill(tabla);
                    }

                }
                return tabla;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al cargar los datos: " + ex.Message);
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
        public void validarcamposvacios()
        {
            if (string.IsNullOrWhiteSpace(tipoEquipo))
            {
                throw new Exception("El campo tipo de equipo no puede quedar vacío");
            }
        }
        public string Guardar()
        {
           
            try
            {
                string salida = "";
                validarcamposvacios();
                clsConexion conexionDB = new clsConexion();
                using (var conexion = conexionDB.Abrirconexion())
                {

                    string sql = "insert into tblcategoria(categoria) values(@categoria);";
                    using (Insertar = new MySqlCommand(sql, conexion))
                    {
                        Insertar.Parameters.AddWithValue("@categoria", TipoEquipo);
                        int filasafectadas = Insertar.ExecuteNonQuery();
                        if (filasafectadas > 0)
                            salida = "los datos se agregaron correctamente";
                        else
                            salida = "Error, no se guardaron los datos";
                        return salida;
                    }

                }
            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message,ex);
            }
            
        }
        public string Actualizardatos()
        {
            string salida = "";
            clsConexion conexionDB = new clsConexion();
            using (var conexion = conexionDB.Abrirconexion())
            {

                string sql = "UPDATE tblcategoria SET categoria= @TipoEquipo WHERE idcategoria = @Idtipoequipo; ";
                using (Actualizar = new MySqlCommand(sql, conexion))
                {
                    Actualizar.Parameters.AddWithValue("@Idtipoequipo", Idtipoequipo);
                    Actualizar.Parameters.AddWithValue("@TipoEquipo", TipoEquipo);
                    int filasActualizadas = Actualizar.ExecuteNonQuery();
                    if (filasActualizadas > 0)
                    {
                        salida = "los datos se actualizaron correctamente";
                    }
                    else
                    {
                        salida = "Error, al actualizar los datos";
                    }
                }

            }
            return salida;
        }
        public string eliminarDatos()
        {
            string salida = "";
            clsConexion conexionDB = new clsConexion();
            using (var conexion = conexionDB.Abrirconexion())
            {
                string sql = "DELETE from tblcategoria WHERE idcategoria = @Idtipoequipo";
                using (Eliminar = new MySqlCommand(sql, conexion))
                {
                    Eliminar.Parameters.AddWithValue("@Idtipoequipo", Idtipoequipo);
                    Eliminar.Parameters.AddWithValue("@TipoEquipo", TipoEquipo);
                    int filasafectadas = Eliminar.ExecuteNonQuery();
                    if (filasafectadas > 0)
                    {
                        salida = "los datos se eliminaron coreectamente";
                    }
                    else
                    {
                        salida = "error al intentar eliminar los datos ";

                    }
                }
            }
            return salida;

        }
        public DataTable CONSUTARDATOS()
        {
            clsConexion conexionBD = new clsConexion(); tabla = new DataTable();
            using (var conexion = conexionBD.Abrirconexion())
            {
                string sql = "select idcategoria AS Clave,categoria As Categoria from tblcategoria WHERE categoria  LIKE @TipoEquipo";
                using (var consultar = new MySqlCommand(sql, conexion))
                {
                    consultar.Parameters.AddWithValue("@TipoEquipo", "%" + TipoEquipo + "%");
                    var adaptador = new MySqlDataAdapter(consultar);
                    adaptador.Fill(tabla);
                }
            }
            return tabla;
        }
    }
}
