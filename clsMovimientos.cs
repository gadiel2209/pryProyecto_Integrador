using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pryProyecto_Integrador
{
    internal class clsMovimientos
    {
        private string matricula;
        private string nombre;
        private string apaterno;
        private string amaterno;
        private string tipo_equipo;
        private string num_inventario;
        private string num_serie;

        private MySqlDataAdapter consulta;
        private MySqlCommand insertar;
        private MySqlCommand actualizar;
        private MySqlCommand eliminar;
        private MySqlCommand alumno;
        private DataTable tabla;

        public string Tipo_equipo { get => Tipo_equipo; set => Tipo_equipo = value; }
        public string Num_serie { get => num_serie; set => num_serie = value; }
        public string Matricula { get => matricula; set => matricula = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Apaterno { get => apaterno; set => apaterno = value; }
        public string Amaterno { get => amaterno; set => amaterno = value; }
        public string Num_inventario { get => num_inventario; set => num_inventario = value; }

        public bool obtenerAlumno()
        {

            try
            {
                clsConexion conexioBD = new clsConexion();
                using (var conexion = conexioBD.Abrirconexion())
                {
                    string sql = "SELECT nombre, apaterno, amaterno FROM tblalumno WHERE matricula = @Matricula;";
                    alumno= new MySqlCommand(sql, conexion);
                    alumno.Parameters.AddWithValue("@Matricula", Matricula);

                    using (MySqlDataReader reader = alumno.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Nombre = reader.GetString("nombre");
                            Apaterno = reader.GetString("apaterno");
                            Amaterno = reader.GetString("amaterno");
                            return true;
                        }
                        else
                        {
                            return false; 
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener alumno: " + ex.Message);
            }

        }
        public bool obtenerEquipo()
        {
            try
            {
                clsConexion conexioBD = new clsConexion();
                using (var conexion = conexioBD.Abrirconexion())
                {
                    string sql = "select tblcategoria.categoria, tblequipo.num_serie from tblequipo join tblcategoria on tblequipo.idcategoria=tblcategoria.idcategoria where tblequipo.num_inventario=@NumInventario;";
                    MySqlCommand cmd = new MySqlCommand(sql, conexion);
                    cmd.Parameters.AddWithValue("@NumInventario", Num_inventario);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Tipo_equipo = reader.GetString("categoria");
                            Num_serie = reader.GetString("num_serie");
                            return true;
                        }
                        else
                        {
                            return false; // No se encontró el inventario
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener equipo: " + ex.Message);
            }
        }

        public void obtenerEquipo1()
        {
            clsConexion conexioBD = new clsConexion();
            using (var conexion = conexioBD.Abrirconexion())
            {

                string sql = "SELECT tblequipo.num_serie=@num_serie, tblcategoria.categoria= @Categoria FROM tblequipo, tblcategoria WHERE tblequipo.idcategoria = tblcategoria.idcategoria AND tblequipo.num_serie LIKE @num_serie;";
                insertar = new MySqlCommand(sql, conexion);
                insertar.Parameters.AddWithValue("%@num_inventario%",Num_inventario );
                insertar.Parameters.AddWithValue("@num_serie", num_serie);
                insertar.Parameters.AddWithValue("@Categoria", Tipo_equipo);
                int agregartxt = insertar.ExecuteNonQuery();
            }

        }

    }
}
