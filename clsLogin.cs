using MySqlConnector;
using System;
using BCrypt.Net; // Necesitarías instalar este paquete NuGet

namespace pryProyecto_Integrador
{
    internal class clsLogin
    {
        private string usuario; // Corregido el typo "usurio"
        private string password;
        private static string usuarioactual;

        public string Usuario { get => usuario; set => usuario = value; } // Corregido el typo "Usurio"
        public string Password { get => password; set => password = value; }
        public static string Usuarioactual { get => usuarioactual; set => usuarioactual = value; }
        public static string rol;

        public bool Validaracceso()
        {
            try
            {
                clsConexion conexionDB = new clsConexion();
                using (var conexion = conexionDB.Abrirconexion()) // Usa 'using' para asegurar el cierre de la conexión
                {
                    if (conexion != null)
                    {
                        string storedHash = null;
                        string storedRol = null;
                        string storedNombre = null;

                        // PASO 1: Obtener el hash almacenado, el rol y el nombre del usuario basado SOLO en el correo
                        string sqlSelect = "SELECT usuarios.password, roles.nombre as rol, usuarios.nombre " +
                                           "FROM usuarios " +
                                           "INNER JOIN roles ON usuarios.id_rol = roles.id_rol " +
                                           "WHERE usuarios.correo = @correo;";

                        using (var consulta = new MySqlCommand(sqlSelect, conexion))
                        {
                            consulta.Parameters.AddWithValue("@correo", usuario); // Usar 'usuario' corregido
                            using (var resultado = consulta.ExecuteReader())
                            {
                                if (resultado.Read())
                                {
                                    storedHash = resultado.GetString("password");
                                    storedRol = resultado.GetString("rol");
                                    storedNombre = resultado.GetString("nombre");
                                }
                            } // 'resultado' se cierra aquí
                        } // 'consulta' se cierra aquí

                        // PASO 2: Verificar la contraseña introducida con el hash almacenado
                        if (storedHash != null && BCrypt.Net.BCrypt.Verify(password, storedHash)) // 'password' es la contraseña plana que el usuario introdujo
                        {
                            rol = storedRol;
                            Usuarioactual = storedNombre;
                            return true;
                        }
                        else
                        {
                            throw new Exception("Error en credenciales: Usuario o contraseña incorrectos.");
                        }
                    }
                    else
                    {
                        throw new Exception("No se pudo establecer conexión con la base de datos.");
                    }
                } // 'conexion' se cierra aquí
            }
            catch (Exception ex)
            {
                // Es buena práctica loggear el error completo (ex.ToString()) para depuración
                // pero mostrar un mensaje genérico al usuario final por seguridad.
                throw new Exception("Error al intentar validar el acceso: " + ex.Message, ex);
            }
        }
    }
}