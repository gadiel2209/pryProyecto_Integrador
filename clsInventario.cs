using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms; // Simplified using
using ComboBox = System.Windows.Forms.ComboBox;

namespace pryProyecto_Integrador
{
    internal class clsInventario
    {
        // 1. Updated Properties to match new table columns (added underscores)
        private int id_inventario; // Was idequipo
        private string num_inventario;
        private string num_serie;
        private int id_categoria;  // Was idcategoria
        private int id_marca;      // Was idmarca
        private int id_color;      // Was idcolor
        // private int idestado;   // REMOVED: Not in new table definition

        private MySqlDataAdapter consulta;
        private MySqlCommand insertar;
        private MySqlCommand actualizar;
        private MySqlCommand eliminar;
        private DataTable tabla;

        // Public Properties
        public int Id_inventario { get => id_inventario; set => id_inventario = value; }
        public string Num_inventario { get => num_inventario; set => num_inventario = value; }
        public string Num_serie { get => num_serie; set => num_serie = value; }
        public int Id_categoria { get => id_categoria; set => id_categoria = value; }
        public int Id_marca { get => id_marca; set => id_marca = value; }
        public int Id_color { get => id_color; set => id_color = value; }
        // public int Idestado { get => idestado; set => idestado = value; }

        public DataTable cargargrid()
        {
            try
            {
                clsConexion conexionBD = new clsConexion();
                tabla = new DataTable();
                using (var conexion = conexionBD.Abrirconexion())
                {
                    // UPDATED: Using JOINs to show names instead of IDs
                    // UPDATED: Table name is now 'inventario'
                    string sql = @"
                        SELECT 
                            i.id_inventario AS Clave,
                            i.num_inventario AS 'Numero inventario', 
                            i.num_serie AS 'Numero de serie',
                            c.nombre AS Categoria, 
                            m.nombre AS Marca, 
                            col.nombre AS Color
                        FROM inventario i
                        LEFT JOIN categorias c ON i.id_categoria = c.id_categoria
                        LEFT JOIN marca m ON i.id_marca = m.id_marca
                        LEFT JOIN color col ON i.id_color = col.id_color;";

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

        // --- LOADING COMBOBOXES ---
        // Note: Assuming your look-up tables are named 'categorias', 'marca', 'color' 
        // and their primary keys are 'id_categoria', 'id_marca', 'id_color' based on your Foreign Keys.

        public DataTable cargarcombocategoria()
        {
            clsConexion conexioBD = new clsConexion();
            tabla = new DataTable();
            using (var conexion = conexioBD.Abrirconexion())
            {
                // Updated table/column names based on FK constraints
                string sql = "SELECT id_categoria, nombre FROM categorias;"; // Changed 'categoria' to 'nombre' (Standard practice), change back if needed
                using (var consultar = new MySqlDataAdapter(sql, conexion))
                {
                    consultar.Fill(tabla);
                }

                DataRow fila = tabla.NewRow();
                fila["id_categoria"] = 0;
                fila["nombre"] = " Seleccione una categoria ";
                tabla.Rows.InsertAt(fila, 0);

                return tabla;
            }
        }

        public DataTable cargarcombomarca()
        {
            clsConexion conexioBD = new clsConexion();
            tabla = new DataTable();
            using (var conexion = conexioBD.Abrirconexion())
            {
                string sql = "SELECT id_marca, nombre FROM marca;";
                using (var consultar = new MySqlDataAdapter(sql, conexion))
                {
                    consultar.Fill(tabla);
                }

                DataRow fila = tabla.NewRow();
                fila["id_marca"] = 0;
                fila["nombre"] = " Seleccione una marca ";
                tabla.Rows.InsertAt(fila, 0);

                return tabla;
            }
        }

        public DataTable cargarcombocolor()
        {
            clsConexion conexioBD = new clsConexion();
            tabla = new DataTable();
            using (var conexion = conexioBD.Abrirconexion())
            {
                string sql = "SELECT id_color, nombre FROM color;";
                using (var consultar = new MySqlDataAdapter(sql, conexion))
                {
                    consultar.Fill(tabla);
                }

                DataRow fila = tabla.NewRow();
                fila["id_color"] = 0;
                fila["nombre"] = " Seleccione una color ";
                tabla.Rows.InsertAt(fila, 0);

                return tabla;
            }
        }

        /* * REMOVED: Since 'idestado' is not in the new 'inventario' table definition.
        public DataTable cargarcomboestado() { ... }
        */

        // --- VALIDATIONS ---

        public void ValidarCamposVacios()
        {
            if (string.IsNullOrWhiteSpace(num_inventario))
            {
                throw new Exception("El campo numero de inventario no puede quedar vacio");
            }
            if (string.IsNullOrWhiteSpace(num_serie))
            {
                throw new Exception("El campo numero de serie no puede quedar vacio");
            }
        }

        public void ValidarCombo(ComboBox combo, string nombreCampo)
        {
            if (combo.SelectedIndex == 0)
            {
                throw new Exception($"No ha seleccionado: {nombreCampo}");
            }
        }

        // --- CRUD OPERATIONS ---

        public string Guardar()
        {
            try
            {
                ValidarCamposVacios();
                string salida = "";
                clsConexion conexionBD = new clsConexion();
                using (var conexion = conexionBD.Abrirconexion())
                {
                    // Updated Insert Statement
                    string sql = "INSERT INTO inventario (num_inventario, num_serie, id_categoria, id_marca, id_color) VALUES (@num_inventario, @num_serie, @id_categoria, @id_marca, @id_color);";

                    insertar = new MySqlCommand(sql, conexion);
                    insertar.Parameters.AddWithValue("@num_inventario", num_inventario);
                    insertar.Parameters.AddWithValue("@num_serie", num_serie);
                    insertar.Parameters.AddWithValue("@id_categoria", id_categoria);
                    insertar.Parameters.AddWithValue("@id_marca", id_marca);
                    insertar.Parameters.AddWithValue("@id_color", id_color);
                    // Removed @idestado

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
                ValidarCamposVacios();
                string salida = "";
                clsConexion conexioBD = new clsConexion();
                using (var conexion = conexioBD.Abrirconexion())
                {
                    // Updated Update Statement
                    string sql = "UPDATE inventario SET num_inventario=@num_inventario, num_serie=@num_serie, id_categoria=@id_categoria, id_marca=@id_marca, id_color=@id_color WHERE id_inventario=@id_inventario;";

                    actualizar = new MySqlCommand(sql, conexion);
                    actualizar.Parameters.AddWithValue("@id_inventario", id_inventario); // Primary Key
                    actualizar.Parameters.AddWithValue("@num_inventario", num_inventario);
                    actualizar.Parameters.AddWithValue("@num_serie", num_serie);
                    actualizar.Parameters.AddWithValue("@id_categoria", id_categoria);
                    actualizar.Parameters.AddWithValue("@id_marca", id_marca);
                    actualizar.Parameters.AddWithValue("@id_color", id_color);
                    // Removed @idestado

                    int filasafectadas = actualizar.ExecuteNonQuery();
                    if (filasafectadas > 0)
                        salida = "Los datos se actualizaron correctamente";
                    else
                        salida = "Los datos no se actualizaron";
                    return salida;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public string Eliminar()
        {
            try
            {
                string salida = "";
                clsConexion conexionBD = new clsConexion();
                using (var conexion = conexionBD.Abrirconexion())
                {
                    // Updated Delete Statement
                    string sql = "DELETE FROM inventario WHERE id_inventario=@id_inventario;";

                    eliminar = new MySqlCommand(sql, conexion);
                    eliminar.Parameters.AddWithValue("@id_inventario", id_inventario);

                    int filasEliminadas = eliminar.ExecuteNonQuery();
                    if (filasEliminadas > 0)
                        salida = "Los datos se eliminaron correctamente";
                    else
                        salida = "Los datos no se eliminaron (Verifique dependencias)";
                    return salida;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public DataTable consultarinventario()
        {
            clsConexion conexionBD = new clsConexion();
            tabla = new DataTable();
            using (var conexion = conexionBD.Abrirconexion())
            {
                // Updated Search Statement (matches cargargrid logic)
                string sql = @"
                    SELECT 
                        i.id_inventario AS Clave,
                        i.num_inventario AS 'Numero inventario', 
                        i.num_serie AS 'Numero de serie',
                        c.nombre AS Categoria, 
                        m.nombre AS Marca, 
                        col.nombre AS Color
                    FROM inventario i
                    LEFT JOIN categorias c ON i.id_categoria = c.id_categoria
                    LEFT JOIN marca m ON i.id_marca = m.id_marca
                    LEFT JOIN color col ON i.id_color = col.id_color
                    WHERE i.num_inventario LIKE @num_inventario;";

                using (var consultar = new MySqlCommand(sql, conexion))
                {
                    consultar.Parameters.AddWithValue("@num_inventario", "%" + num_inventario + "%");
                    using (var adaptador = new MySqlDataAdapter(consultar))
                    {
                        adaptador.Fill(tabla);
                    }
                }
            }
            return tabla;
        }

        // --- UTILITIES ---

        public void LimpiarCajas(Control cajasdetexto)
        {
            foreach (Control caja in cajasdetexto.Controls)
            {
                if (caja is System.Windows.Forms.TextBox datos)
                {
                    datos.Clear();
                }
            }
        }

        public void LimpiarComboBox(Control contenedor)
        {
            foreach (Control control in contenedor.Controls)
            {
                if (control is ComboBox combo)
                {
                    if (combo.Items.Count > 0)
                    {
                        combo.SelectedIndex = 0;
                    }
                }
            }
        }
    }
}