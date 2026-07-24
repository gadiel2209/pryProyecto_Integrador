using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace pryProyecto_Integrador
{
    internal class clsMarca
    {
        private string marca;
        private int idmarca;
        private MySqlDataAdapter consulta;
        private MySqlCommand insertar;
        private MySqlCommand actualizar;
        private MySqlCommand eliminar;
        private DataTable tabla;

        public string Marca { get => marca; set => marca = value; }
        public int Idmarca { get => idmarca; set => idmarca = value; }

        public DataTable Cargargrid()
        {
            try
            {
                clsConexion conexionBD = new clsConexion();
                tabla = new DataTable();
                using (var conexion = conexionBD.Abrirconexion())
                {
                    string sql = "SELECT idmarca AS Clave,marca AS 'Marca del equipo' FROM tblmarca;";
                    consulta = new MySqlDataAdapter(sql, conexion);
                    consulta.Fill(tabla);
                }

                return tabla;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message,ex);
            }
        }
        public void validarcamposvacios()
        {
            if (string.IsNullOrWhiteSpace(marca))
            {
                throw new Exception("El campo marca no puede quedar vacío");
            }
        }
        public void Limpiarcajas(Control cajasdetexto)
        {
            foreach (Control caja in cajasdetexto.Controls)
            {
                if (caja is TextBox datos)
                    datos.Clear();
            }
        }
        public string Guardar()
        {
            try
            {
                validarcamposvacios();
                clsConexion conexionBD = new clsConexion();
                using (var conexion = conexionBD.Abrirconexion())
                {
                    string salida = "";
                    string sql = "INSERT INTO tblmarca (marca) VALUE (@marca);";
                    using (insertar = new MySqlCommand(sql, conexion))
                    {
                        insertar.Parameters.AddWithValue("@marca", marca);
                        int filasafectadas = insertar.ExecuteNonQuery();
                        if (filasafectadas > 0)
                            salida = "los datos se agregaron correctamente";
                        else
                            salida = "Error, no se guardaron los datos";

                        return salida;
                    }
                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message,ex);
            }
        }
        
        public string Actualizar()
        {
            try
            {
                string salida = "";
                clsConexion conexionBD = new clsConexion();
                using (var conexion = conexionBD.Abrirconexion())
                {
                    string sql = "UPDATE tblmarca SET marca=@marca WHERE idmarca=@idmarca";
                    using (actualizar = new MySqlCommand(sql, conexion))
                    {
                        actualizar.Parameters.AddWithValue("@idmarca", idmarca);
                        actualizar.Parameters.AddWithValue("@marca", marca);
                        int filasafectadas = actualizar.ExecuteNonQuery();
                        if (filasafectadas > 0)
                            salida = "Los datos se actualizaron correctamente";
                        else
                            salida = "Los datos no se actualizaron revisa!!!!!!";
                        return salida;
                    }
                }
            }catch (Exception ex)
            {
                throw new Exception();
            }

        }
        public string Eliminar()
        {

                string salida = "";
                clsConexion conexionBD = new clsConexion();
                using (var conexion = conexionBD.Abrirconexion())
                {
                    string sql = "DELETE FROM tblmarca WHERE idmarca=@idmarca";
                    using (eliminar = new MySqlCommand(sql, conexion))
                    {
                        eliminar.Parameters.AddWithValue("@idmarca", idmarca);
                        int filaseliminadas = eliminar.ExecuteNonQuery();
                        if (filaseliminadas > 0)
                            salida = "Los datos se eliminaron correctamente";
                        else
                            salida = "los datos no se eliminaron hay dependencia";
                        return salida;
                    }
                }
           
        }
        public DataTable Consulta()
        {
            clsConexion conexionBD=new clsConexion();
            tabla=new DataTable();
            using(var conexion = conexionBD.Abrirconexion())
            {
                string sql = "select *FROM tblmarca WHERE marca LIKE @marca";
                using(var consultar=new MySqlCommand(sql, conexion))
                {
                    consultar.Parameters.AddWithValue("@marca", "%" + marca + "%");
                    using (var adaptador=new MySqlDataAdapter(consultar))
                    {
                        adaptador.Fill(tabla);

                        return tabla;
                    }
                }
            }
        }
    }
}
