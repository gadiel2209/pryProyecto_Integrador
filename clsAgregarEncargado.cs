using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
// Asegúrate de tener instalado el paquete NuGet: BCrypt.Net-Next
using BCrypt.Net;

namespace pryProyecto_Integrador
{
    internal class clsAgregarEncargado
    {
        private int id_usuario;
        private string nombre;
        private string ap_paterno;
        private string ap_materno;
        private string correo;
        private string usuario;
        private string password;
        private int id_rol;

        private MySqlDataAdapter consulta;
        private MySqlCommand insertar;
        private MySqlCommand actualizar;
        private MySqlCommand eliminar;
        private DataTable tabla;

        public int Id_usuario { get => id_usuario; set => id_usuario = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Ap_paterno { get => ap_paterno; set => ap_paterno = value; }
        public string Ap_materno { get => ap_materno; set => ap_materno = value; }
        public string Correo { get => correo; set => correo = value; }
        public string Usuario { get => usuario; set => usuario = value; }
        public string Password { get => password; set => password = value; }
        public int Id_rol { get => id_rol; set => id_rol = value; }

        public DataTable CargarGrid()
        {
            try
            {
                clsConexion conexioBD = new clsConexion();
                tabla = new DataTable();
                using (var conexion = conexioBD.Abrirconexion())
                {
                    string sql = @"SELECT 
                                    id_usuario AS Clave,
                                    nombre AS Nombre, 
                                    ap_paterno AS 'Apellido Paterno', 
                                    ap_materno AS 'Apellido Materno',
                                    correo AS Correo,
                                    usuario AS Usuario,
                                    id_rol AS 'Clave Rol',
                                    fecha_registro AS 'Fecha Registro'
                                   FROM usuarios;";

                    consulta = new MySqlDataAdapter(sql, conexion);
                    consulta.Fill(tabla);
                    return tabla;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al cargar grid: " + ex.Message, ex);
            }
        }

        public string Guardar()
        {
            try
            {
                ValidarCamposVacios();
                string salida = "";
                clsConexion conexionDB = new clsConexion();
                using (var Conexion = conexionDB.Abrirconexion())
                {
                    // 1. ENCRIPTAR LA CONTRASEÑA EN C# USANDO BCRYPT
                    string passwordHashed = BCrypt.Net.BCrypt.HashPassword(password);

                    // 2. EN EL SQL YA NO USAMOS MD5(), PASAMOS EL PARÁMETRO DIRECTO
                    string sql = @"INSERT INTO usuarios 
                                  (nombre, ap_paterno, ap_materno, correo, usuario, password, id_rol) 
                                  VALUES 
                                  (@nombre, @ap_paterno, @ap_materno, @correo, @usuario, @password, @id_rol);";

                    insertar = new MySqlCommand(sql, Conexion);
                    insertar.Parameters.AddWithValue("@nombre", nombre);
                    insertar.Parameters.AddWithValue("@ap_paterno", ap_paterno);
                    insertar.Parameters.AddWithValue("@ap_materno", ap_materno);
                    insertar.Parameters.AddWithValue("@correo", correo);
                    insertar.Parameters.AddWithValue("@usuario", usuario);

                    // Pasamos la contraseña ya encriptada
                    insertar.Parameters.AddWithValue("@password", passwordHashed);

                    insertar.Parameters.AddWithValue("@id_rol", id_rol);

                    int filasagregadas = insertar.ExecuteNonQuery();

                    if (filasagregadas > 0)
                        salida = "Los datos se agregaron correctamente";
                    else
                        salida = "Error: no se guardaron los datos";

                    return salida;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public string Actualizar()
        {
            try
            {
                // Nota: Aquí asumimos que siempre se quiere actualizar la contraseña.
                // Si el campo de contraseña está vacío, deberías validarlo antes en el Formulario 
                // para no sobreescribir la contraseña vieja con una cadena vacía o hasheada vacía.

                ValidarCamposVacios();

                string salida = "";
                clsConexion conexionDB = new clsConexion();
                using (var Conexion = conexionDB.Abrirconexion())
                {
                    // 1. ENCRIPTAR LA CONTRASEÑA NUEVA
                    string passwordHashed = BCrypt.Net.BCrypt.HashPassword(password);

                    // 2. SQL SIN MD5
                    string sql = @"UPDATE usuarios SET 
                                    nombre=@nombre, 
                                    ap_paterno=@ap_paterno, 
                                    ap_materno=@ap_materno, 
                                    correo=@correo, 
                                    usuario=@usuario, 
                                    password=@password, 
                                    id_rol=@id_rol 
                                   WHERE id_usuario=@id_usuario;";

                    actualizar = new MySqlCommand(sql, Conexion);
                    actualizar.Parameters.AddWithValue("@id_usuario", id_usuario);
                    actualizar.Parameters.AddWithValue("@nombre", nombre);
                    actualizar.Parameters.AddWithValue("@ap_paterno", ap_paterno);
                    actualizar.Parameters.AddWithValue("@ap_materno", ap_materno);
                    actualizar.Parameters.AddWithValue("@correo", correo);
                    actualizar.Parameters.AddWithValue("@usuario", usuario);

                    // Pasamos la contraseña nueva ya encriptada
                    actualizar.Parameters.AddWithValue("@password", passwordHashed);

                    actualizar.Parameters.AddWithValue("@id_rol", id_rol);

                    int filasafectadas = actualizar.ExecuteNonQuery();

                    if (filasafectadas > 0)
                        salida = "Los datos se actualizaron correctamente";
                    else
                        salida = "Error: no se actualizaron los datos";

                    return salida;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public DataTable cargarcomborol()
        {
            try
            {
                clsConexion conexioBD = new clsConexion();
                tabla = new DataTable();
                using (var conexion = conexioBD.Abrirconexion())
                {
                    string sql = "SELECT id_rol, nombre FROM roles;";
                    using (var consultar = new MySqlDataAdapter(sql, conexion))
                    {
                        consultar.Fill(tabla);
                    }

                    DataRow fila = tabla.NewRow();
                    fila["id_rol"] = 0;
                    fila["nombre"] = " Seleccione un rol ";
                    tabla.Rows.InsertAt(fila, 0);
                    return tabla;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public string Eliminar()
        {
            string salida = "";
            clsConexion conexionBD = new clsConexion();
            using (var conexion = conexionBD.Abrirconexion())
            {
                string sql = "DELETE FROM usuarios WHERE id_usuario=@id_usuario;";
                using (eliminar = new MySqlCommand(sql, conexion))
                {
                    eliminar.Parameters.AddWithValue("@id_usuario", id_usuario);
                    try
                    {
                        int filaseliminadas = eliminar.ExecuteNonQuery();
                        if (filaseliminadas > 0)
                            salida = "Los datos se eliminaron correctamente";
                        else
                            salida = "Error: no se encontró el registro";
                    }
                    catch (MySqlException)
                    {
                        salida = "No se puede eliminar: el usuario tiene registros relacionados.";
                    }
                    return salida;
                }
            }
        }

        public DataTable ConsultarUsuario()
        {
            clsConexion conexionBD = new clsConexion();
            tabla = new DataTable();
            using (var conexion = conexionBD.Abrirconexion())
            {
                string sql = "SELECT * FROM usuarios WHERE nombre LIKE @nombre OR usuario LIKE @nombre";
                using (var consultar = new MySqlCommand(sql, conexion))
                {
                    consultar.Parameters.AddWithValue("@nombre", "%" + nombre + "%");
                    var adaptador = new MySqlDataAdapter(consultar);
                    adaptador.Fill(tabla);
                }
            }
            return tabla;
        }

        public void ValidarCamposVacios()
        {
            if (string.IsNullOrWhiteSpace(nombre)) throw new Exception("El campo Nombre no puede quedar vacío");
            if (string.IsNullOrWhiteSpace(ap_paterno)) throw new Exception("El campo Apellido Paterno no puede quedar vacío");
            if (string.IsNullOrWhiteSpace(ap_materno)) throw new Exception("El campo Apellido Materno no puede quedar vacío");
            if (string.IsNullOrWhiteSpace(correo)) throw new Exception("El campo Correo no puede quedar vacío");
            if (string.IsNullOrWhiteSpace(usuario)) throw new Exception("El campo Usuario no puede quedar vacío");

            // Importante: Validamos password porque BCrypt no debe recibir strings vacíos o nulos
            if (string.IsNullOrWhiteSpace(password)) throw new Exception("El campo Contraseña no puede quedar vacío");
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
    }
}