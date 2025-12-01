using Microsoft.Data.Sqlite;
using MVC.Models;
using MVC.Interfaces;

namespace MVC.Repositorios;
    public class ProductoRepository : IProductoRepository
    {
        // Cadena de conexión estática o leída de un archivo de configuración (appsettings.json)
        // Para este ejemplo, la definimos directamente:
        private readonly string CadenaConexion = "Data Source=DB/tienda.db";

        // Constructor Síncrono (sin parámetros, necesario para la instanciación directa en el Controller)
        public ProductoRepository()
        {
        }

        /// <summary>
        /// Obtiene todos los productos de la base de datos.
        /// </summary>
        public List<Producto> GetAll()
        {
            var listaProductos = new List<Producto>();

            using var conexion = new SqliteConnection(CadenaConexion);
            conexion.Open();

            string sql = "SELECT IdProducto, Descripcion, Precio FROM Productos";
            using var comando = new SqliteCommand(sql, conexion);
            
            // ExecuteReader se usa para consultas que devuelven filas (SELECT)
            using var reader = comando.ExecuteReader();

            while (reader.Read())
            {
                listaProductos.Add(new Producto
                {
                    IdProducto = reader.GetInt32(0),
                    Descripcion = reader.GetString(1),
                    Precio = reader.GetDecimal(2)
                });
            }
            return listaProductos;
        }

        /// <summary>
        /// Obtiene un producto por su ID.
        /// </summary>
        public Producto GetById(int id)
        {
            Producto producto = null;

            using var conexion = new SqliteConnection(CadenaConexion);
            conexion.Open();

            string sql = "SELECT IdProducto, Descripcion, Precio FROM Productos WHERE IdProducto = @Id";
            using var comando = new SqliteCommand(sql, conexion);
            comando.Parameters.AddWithValue("@Id", id);

            using var reader = comando.ExecuteReader();

            if (reader.Read())
            {
                producto = new Producto
                {
                    IdProducto = reader.GetInt32(0),
                    Descripcion = reader.GetString(1),
                    Precio = reader.GetDecimal(2)
                };
            }
            return producto;
        }

        /// <summary>
        /// Agrega un nuevo producto a la base de datos (Alta).
        /// </summary>
        public void Add(Producto producto)
        {
            using var conexion = new SqliteConnection(CadenaConexion);
            conexion.Open();

            string sql = "INSERT INTO Productos (Descripcion, Precio) VALUES (@Descripcion, @Precio)";
            using var comando = new SqliteCommand(sql, conexion);

            // Uso de parámetros para prevenir la inyección SQL (práctica esencial de seguridad)
            comando.Parameters.AddWithValue("@Descripcion", producto.Descripcion);
            comando.Parameters.AddWithValue("@Precio", producto.Precio);

            // ExecuteNonQuery se usa para comandos que no devuelven filas (INSERT, UPDATE, DELETE)
            comando.ExecuteNonQuery();
        }

        /// <summary>
        /// Actualiza un producto existente.
        /// </summary>
        public void Update(Producto producto)
        {
            using var conexion = new SqliteConnection(CadenaConexion);
            conexion.Open();

            string sql = "UPDATE Productos SET Descripcion = @Descripcion, Precio = @Precio WHERE IdProducto = @Id";
            using var comando = new SqliteCommand(sql, conexion);

            comando.Parameters.AddWithValue("@Descripcion", producto.Descripcion);
            comando.Parameters.AddWithValue("@Precio", producto.Precio);
            comando.Parameters.AddWithValue("@Id", producto.IdProducto);

            comando.ExecuteNonQuery();
        }

        /// Elimina un producto por su ID.
       
     public void Delete(int id)
    {
        using var conexion = new SqliteConnection(CadenaConexion);
        conexion.Open();

        // PASO 1: Borrar referencias en la tabla secundaria (PresupuestosDetalle)
        // Esto evita el error "FOREIGN KEY constraint failed"
        string sqlDetalle = "DELETE FROM PresupuestosDetalle WHERE idProducto = @idProducto";
        
        using (var comandoDetalle = new SqliteCommand(sqlDetalle, conexion))
        {
            comandoDetalle.Parameters.Add(new SqliteParameter("@idProducto", id));
            comandoDetalle.ExecuteNonQuery();
        }

        // PASO 2: Ahora sí, borrar el producto de la tabla principal
        string sqlProducto = "DELETE FROM Productos WHERE idProducto = @idProducto";
        
        using (var comandoProducto = new SqliteCommand(sqlProducto, conexion))
        {
            comandoProducto.Parameters.Add(new SqliteParameter("@idProducto", id));
            comandoProducto.ExecuteNonQuery();
        }

        conexion.Close();
    }
    }
