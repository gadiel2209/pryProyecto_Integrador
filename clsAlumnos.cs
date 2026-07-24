using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace pryProyecto_Integrador
{
    internal class clsAlumnos
    {
        private string matricula;
        private string nombre;
        private string aPaterno;
        private string aMaterno;
        private string correo;
        private string telefono;
        private string colonia;
        private string calle;
        private string num_casa;
        private string idAlumno;


        private MySqlDataAdapter consulta;
        private MySqlCommand insertar;
        private MySqlCommand actualizar;
        private MySqlCommand eliminar;
        private DataTable tabla;

        private int idcarrera;


        public string Nombre { get => nombre; set => nombre = value; }
        public string APaterno { get => aPaterno; set => aPaterno = value; }
        public string AMaterno { get => aMaterno; set => aMaterno = value; }
        public string Correo { get => correo; set => correo = value; }
        public string Telefono { get => telefono; set => telefono = value; }
        public string Colonia { get => colonia; set => colonia = value; }
        public string Calle { get => calle; set => calle = value; }
        public string Num_casa { get => num_casa; set => num_casa = value; }
        public string IdAlumno { get => idAlumno; set => idAlumno = value; }
        public int Idcarrera { get => idcarrera; set => idcarrera = value; }
        public string Matricula { get => matricula; set => matricula = value; }

        public DataTable cargargrid()
        {
            try
            {
            clsConexion conexionBD = new clsConexion();
                tabla = new DataTable();
                using (var conexion = conexionBD.Abrirconexion())
                {
                    string sql = "select idalumno as Clave, matricula as Matricula,nombre as Nombre, apaterno as 'Apellido paterno',amaterno as 'Apellido materno', correo as Correo, telefono as Telefono,colonia as Colonia,calle as Calle,num_casa as 'Numero de casa', idcarrera as 'Clave de carrera' from tblalumno;";
                    consulta = new MySqlDataAdapter(sql, conexion);
                    consulta.Fill(tabla);
                    return tabla;
                }
            }catch(Exception ex)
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
        public void LimpiarComboBox(ComboBox combo)
        {
            if (combo.Items.Count > 0)
            {
                combo.SelectedIndex = 0;
            }
        }
        public void ValidarCamposVacios()
        {
            if (string.IsNullOrWhiteSpace(matricula))
            {
                throw new Exception("El campo matricula no puede quedar vacío");
            }
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new Exception("EL campo Nombre no puede quedar vacia");
            }
            if (string.IsNullOrWhiteSpace(aPaterno))
            {
                throw new Exception("EL campo Apellido Materno no puede quedar vacia");
            }
            if (string.IsNullOrWhiteSpace(aMaterno))
            {
                throw new Exception("EL campo Apellido Materno no puede quedar vacia");
            }
            if (string.IsNullOrWhiteSpace(correo))
            {
                throw new Exception("EL campo Correo no puede quedar vacia");
            }
            if (string.IsNullOrWhiteSpace(telefono))
            {
                throw new Exception("EL campo Telefono no puede quedar vacia");
            }
            if (string.IsNullOrWhiteSpace(colonia))
            {
                throw new Exception("EL campo Colonia no puede quedar vacia");
            }
            if (string.IsNullOrWhiteSpace(calle))
            {
                throw new Exception("EL campo Calle  no puede quedar vacia");
            }
            if (string.IsNullOrWhiteSpace(num_casa))
            {
                throw new Exception("EL campo Numero de casa  no puede quedar vacia");
            }

        }
        public void ValidarCombo(ComboBox combo, string nombreCampo)
        {
            if ( combo.SelectedIndex == 0)
            {
                throw new Exception("El combo carrera no puede quedar vacío");
            }
        }

        public string Guardar()
        {
            try
            {
                ValidarCamposVacios();
                string salida = "";
                clsConexion conexionBD =new clsConexion();
                using (var conexion = conexionBD.Abrirconexion())
                {
                    string sql = "INSERT INTO tblalumno (matricula,nombre,apaterno,amaterno,correo,telefono,colonia,calle,num_casa,idcarrera)VALUES(@matricula,@nombre,@apaterno,@amaterno,@correo,@telefono,@colonia,@calle,@numcasa,@idcarrera);";
                    insertar = new MySqlCommand(sql, conexion);
                    insertar.Parameters.AddWithValue("@matricula", matricula);
                    insertar.Parameters.AddWithValue("@nombre", nombre);
                    insertar.Parameters.AddWithValue("@apaterno", aPaterno);
                    insertar.Parameters.AddWithValue("@amaterno", aMaterno);
                    insertar.Parameters.AddWithValue("@correo", correo);
                    insertar.Parameters.AddWithValue("@telefono", telefono);
                    insertar.Parameters.AddWithValue("@colonia", colonia);
                    insertar.Parameters.AddWithValue("@calle", calle);
                    insertar.Parameters.AddWithValue("@numcasa", num_casa);
                    insertar.Parameters.AddWithValue("@idcarrera", idcarrera);
                    int filasagregadas = insertar.ExecuteNonQuery();

                    if (filasagregadas > 0)
                        salida = "Los datos se agregaron Correctamante";
                    else
                        salida = "Error no se guardaron los datos";
                    return salida;
                }

            }catch (Exception ex)
            {
                throw new Exception(ex.Message,ex);
            }
        }
        public DataTable cargarcombocarrera()
        {
            try
            {
                clsConexion conexioBD = new clsConexion();
                tabla = new DataTable();
                using (var conexion = conexioBD.Abrirconexion())
                {
                    string sql = "SELECT idcarrera,carrera FROM tblcarrera;";
                    using (var consultar = new MySqlDataAdapter(sql, conexion))
                    {
                        consultar.Fill(tabla);

                    }

                    DataRow fila = tabla.NewRow();
                    fila["idcarrera"] = 0;
                    fila["carrera"] = " Seleccione una carrera ";
                    tabla.Rows.InsertAt(fila, 0);

                    return tabla;
                }
            }catch(Exception ex)
            {
                throw new Exception(ex.Message, ex);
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
                    string sql = "UPDATE tblalumno SET matricula=@matricula,nombre=@nombre,apaterno=@apaterno,amaterno=@amaterno,correo=@correo,telefono=@telefono,colonia=@colonia,calle=@calle,num_casa=@num_casa,idcarrera=@idcarrera WHERE idalumno=@idalumno;";
                    using (actualizar = new MySqlCommand(sql, conexion))
                    {
                        actualizar.Parameters.AddWithValue("@idalumno", idAlumno);
                        actualizar.Parameters.AddWithValue("@matricula", matricula);
                        actualizar.Parameters.AddWithValue("@nombre", nombre);
                        actualizar.Parameters.AddWithValue("@apaterno", aPaterno);
                        actualizar.Parameters.AddWithValue("@amaterno", aMaterno);
                        actualizar.Parameters.AddWithValue("@correo", correo);
                        actualizar.Parameters.AddWithValue("@telefono", telefono);
                        actualizar.Parameters.AddWithValue("@colonia", colonia);
                        actualizar.Parameters.AddWithValue("@calle", calle);
                        actualizar.Parameters.AddWithValue("@num_casa", num_casa);
                        actualizar.Parameters.AddWithValue("@idcarrera", idcarrera);
                        int filasafectadas = actualizar.ExecuteNonQuery();
                        if (filasafectadas > 0)
                            salida = "Los datos se actualizaron correctamente";
                        else
                            salida = "Los datos no se actualizaron revisa!!!!!!";
                        return salida;
                    }
                }
            }
            catch (Exception ex)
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
                string sql = "delete from tblalumno where idalumno=@idalumno;";
                using (eliminar = new MySqlCommand(sql, conexion))
                {
                    eliminar.Parameters.AddWithValue("@idalumno",idAlumno);
                    int filaseliminadas = eliminar.ExecuteNonQuery();
                    if (filaseliminadas > 0)
                        salida = "Los datos se eliminaron correctamente";
                    else
                        salida = "los datos no se eliminaron hay dependencia";
                    return salida;
                }
            }
        }
        public DataTable Consultaralumno()
        {
            clsConexion conexionBD = new clsConexion(); tabla = new DataTable();
            using (var conexion = conexionBD.Abrirconexion())
            {
                string sql = "select idalumno as Clave, matricula as Matricula,nombre as Nombre, apaterno as 'Apellido paterno',amaterno as 'Apellido materno', correo as Correo, telefono as Telefono,colonia as Colonia,calle as Calle,num_casa as 'Numero de casa', idcarrera as 'Clave de carrera' from tblalumno WHERE matricula  LIKE @matricula";
                using (var consultar = new MySqlCommand(sql, conexion))
                {
                    consultar.Parameters.AddWithValue("@matricula", "%" + matricula + "%");
                    var adaptador = new MySqlDataAdapter(consultar);
                    
                    adaptador.Fill(tabla);
                }
            }
            return tabla;
        }

    }
}
