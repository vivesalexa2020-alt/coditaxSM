using System;
using System.Collections.Generic;
using Npgsql;
using TaxisSMG.Modelos;

namespace TaxisSMG.Datos
{
    public class RepositorioUsuario
    {
        public Usuario? ObtenerPorUsuario(string nombreUsuario)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = "SELECT id, usuario, contrasena_hash, nombre_completo, rol, COALESCE(estado,'Activo') FROM usuarios WHERE usuario = @usuario";
                using (var comando = new NpgsqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@usuario", nombreUsuario);
                    using (var lector = comando.ExecuteReader())
                    {
                        if (lector.Read())
                        {
                            return new Usuario
                            {
                                Id = lector.GetInt32(0),
                                NombreUsuario = lector.GetString(1),
                                ContrasenaHash = lector.GetString(2),
                                NombreCompleto = lector.GetString(3),
                                Rol = lector.GetString(4),
                                Estado = lector.GetString(5)
                            };
                        }
                    }
                }
            }
            return null;
        }

        public List<Usuario> ObtenerTodos()
        {
            var lista = new List<Usuario>();
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = "SELECT id, usuario, contrasena_hash, nombre_completo, rol, COALESCE(estado,'Activo') FROM usuarios ORDER BY id DESC";
                using (var comando = new NpgsqlCommand(sql, conexion))
                {
                    using (var lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            lista.Add(new Usuario
                            {
                                Id = lector.GetInt32(0),
                                NombreUsuario = lector.GetString(1),
                                ContrasenaHash = lector.GetString(2),
                                NombreCompleto = lector.GetString(3),
                                Rol = lector.GetString(4),
                                Estado = lector.GetString(5)
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public void Insertar(Usuario usuario)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = "INSERT INTO usuarios (usuario, contrasena_hash, nombre_completo, rol, estado) VALUES (@usuario, @contrasena, @nombre, @rol, @estado)";
                using (var comando = new NpgsqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@usuario", usuario.NombreUsuario);
                    comando.Parameters.AddWithValue("@contrasena", usuario.ContrasenaHash);
                    comando.Parameters.AddWithValue("@nombre", usuario.NombreCompleto);
                    comando.Parameters.AddWithValue("@rol", usuario.Rol);
                    comando.Parameters.AddWithValue("@estado", usuario.Estado);
                    comando.ExecuteNonQuery();
                }
            }
        }

        public void Modificar(Usuario usuario)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = "UPDATE usuarios SET usuario = @usuario, contrasena_hash = @contrasena, nombre_completo = @nombre, rol = @rol, estado = @estado WHERE id = @id";
                using (var comando = new NpgsqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@id", usuario.Id);
                    comando.Parameters.AddWithValue("@usuario", usuario.NombreUsuario);
                    comando.Parameters.AddWithValue("@contrasena", usuario.ContrasenaHash);
                    comando.Parameters.AddWithValue("@nombre", usuario.NombreCompleto);
                    comando.Parameters.AddWithValue("@rol", usuario.Rol);
                    comando.Parameters.AddWithValue("@estado", usuario.Estado);
                    comando.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(int id)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = "DELETE FROM usuarios WHERE id = @id";
                using (var comando = new NpgsqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@id", id);
                    comando.ExecuteNonQuery();
                }
            }
        }

        public void ActualizarContrasena(int idUsuario, string nuevoHash)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = "UPDATE usuarios SET contrasena_hash = @hash WHERE id = @id";
                using (var comando = new NpgsqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@hash", nuevoHash);
                    comando.Parameters.AddWithValue("@id", idUsuario);
                    comando.ExecuteNonQuery();
                }
            }
        }
    }
}

