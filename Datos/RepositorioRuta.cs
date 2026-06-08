using System;
using System.Collections.Generic;
using Npgsql;
using TaxisSMG.Modelos;

namespace TaxisSMG.Datos
{
    public class RepositorioRuta
    {
        public List<RutaPrecio> ObtenerTodos()
        {
            var lista = new List<RutaPrecio>();
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = "SELECT id, COALESCE(origen,''), COALESCE(destino,''), precio, COALESCE(estado,'Activo'), nombre_ruta FROM rutas_precios ORDER BY id DESC";
                using (var comando = new NpgsqlCommand(sql, conexion))
                using (var lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        lista.Add(Mapear(lector));
                    }
                }
            }
            return lista;
        }

        public List<RutaPrecio> Buscar(string texto)
        {
            var lista = new List<RutaPrecio>();
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = @"SELECT id, COALESCE(origen,''), COALESCE(destino,''), precio, COALESCE(estado,'Activo'), nombre_ruta
                               FROM rutas_precios
                               WHERE origen ILIKE @q OR destino ILIKE @q OR nombre_ruta ILIKE @q
                               ORDER BY id DESC";
                using (var comando = new NpgsqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@q", $"%{texto}%");
                    using (var lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                            lista.Add(Mapear(lector));
                    }
                }
            }
            return lista;
        }

        public void Insertar(RutaPrecio ruta)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = "INSERT INTO rutas_precios (origen, destino, precio, estado, nombre_ruta) VALUES (@origen, @destino, @precio, @estado, @nombre)";
                using (var comando = new NpgsqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@origen", ruta.Origen);
                    comando.Parameters.AddWithValue("@destino", ruta.Destino);
                    comando.Parameters.AddWithValue("@precio", ruta.Precio);
                    comando.Parameters.AddWithValue("@estado", ruta.Estado);
                    comando.Parameters.AddWithValue("@nombre", string.IsNullOrWhiteSpace(ruta.NombreRuta) ? $"{ruta.Origen} → {ruta.Destino}" : ruta.NombreRuta);
                    comando.ExecuteNonQuery();
                }
            }
        }

        public void Modificar(RutaPrecio ruta)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = "UPDATE rutas_precios SET origen = @origen, destino = @destino, precio = @precio, estado = @estado, nombre_ruta = @nombre WHERE id = @id";
                using (var comando = new NpgsqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@origen", ruta.Origen);
                    comando.Parameters.AddWithValue("@destino", ruta.Destino);
                    comando.Parameters.AddWithValue("@precio", ruta.Precio);
                    comando.Parameters.AddWithValue("@estado", ruta.Estado);
                    comando.Parameters.AddWithValue("@nombre", string.IsNullOrWhiteSpace(ruta.NombreRuta) ? $"{ruta.Origen} → {ruta.Destino}" : ruta.NombreRuta);
                    comando.Parameters.AddWithValue("@id", ruta.Id);
                    comando.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(int id)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = "DELETE FROM rutas_precios WHERE id = @id";
                using (var comando = new NpgsqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@id", id);
                    comando.ExecuteNonQuery();
                }
            }
        }

        private static RutaPrecio Mapear(NpgsqlDataReader r)
        {
            return new RutaPrecio
            {
                Id = r.GetInt32(0),
                Origen = r.GetString(1),
                Destino = r.GetString(2),
                Precio = r.GetDecimal(3),
                Estado = r.GetString(4),
                NombreRuta = r.GetString(5)
            };
        }
    }
}

