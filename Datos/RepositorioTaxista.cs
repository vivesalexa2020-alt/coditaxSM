using System;
using System.Collections.Generic;
using Npgsql;
using TaxisSMG.Modelos;

namespace TaxisSMG.Datos
{
    public class RepositorioTaxista
    {
        public List<Taxista> ObtenerTodos(bool soloActivos = false)
        {
            var lista = new List<Taxista>();
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string columnas = "id, nombre, apellidos, licencia, telefono, direccion, rfc, fecha_nacimiento, numero_emergencia, fecha_vencimiento_licencia, foto, activo";

                string sql = soloActivos
                    ? $"SELECT {columnas} FROM taxistas WHERE activo = TRUE ORDER BY nombre ASC, apellidos ASC"
                    : $"SELECT {columnas} FROM taxistas ORDER BY id DESC";

                using (var comando = new NpgsqlCommand(sql, conexion))
                using (var lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        var t = new Taxista
                        {
                            Id = lector.GetInt32(0),
                            Nombre = lector.GetString(1),
                            Apellidos = lector.GetString(2),
                            Licencia = lector.GetString(3),
                            Telefono = lector.GetString(4),
                            Direccion = lector.IsDBNull(5) ? null : lector.GetString(5),
                            RFC = lector.IsDBNull(6) ? null : lector.GetString(6),
                            FechaNacimiento = lector.IsDBNull(7) ? null : lector.GetDateTime(7),
                            NumeroEmergencia = lector.IsDBNull(8) ? null : lector.GetString(8),
                            FechaVencimientoLicencia = lector.IsDBNull(9) ? null : lector.GetDateTime(9),
                            Foto = lector.IsDBNull(10) ? null : lector.GetString(10),
                            Activo = lector.GetBoolean(11)
                        };
                        lista.Add(t);
                    }
                }
            }
            return lista;
        }

        public void Insertar(Taxista taxista)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = @"
                    INSERT INTO taxistas (nombre, apellidos, licencia, telefono, direccion, rfc, fecha_nacimiento, numero_emergencia, fecha_vencimiento_licencia, foto, activo)
                    VALUES (@nombre, @apellidos, @licencia, @telefono, @direccion, @rfc, @fecha_nacimiento, @numero_emergencia, @fecha_vencimiento_licencia, @foto, @activo)";

                using (var comando = new NpgsqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@nombre", taxista.Nombre);
                    comando.Parameters.AddWithValue("@apellidos", taxista.Apellidos);
                    comando.Parameters.AddWithValue("@licencia", taxista.Licencia);
                    comando.Parameters.AddWithValue("@telefono", taxista.Telefono);
                    comando.Parameters.AddWithValue("@direccion", string.IsNullOrEmpty(taxista.Direccion) ? DBNull.Value : (object)taxista.Direccion);
                    comando.Parameters.AddWithValue("@rfc", string.IsNullOrEmpty(taxista.RFC) ? DBNull.Value : (object)taxista.RFC);
                    comando.Parameters.AddWithValue("@fecha_nacimiento", taxista.FechaNacimiento.HasValue ? (object)taxista.FechaNacimiento.Value.Date : DBNull.Value);
                    comando.Parameters.AddWithValue("@numero_emergencia", string.IsNullOrEmpty(taxista.NumeroEmergencia) ? DBNull.Value : (object)taxista.NumeroEmergencia);
                    comando.Parameters.AddWithValue("@fecha_vencimiento_licencia", taxista.FechaVencimientoLicencia.HasValue ? (object)taxista.FechaVencimientoLicencia.Value.Date : DBNull.Value);
                    comando.Parameters.AddWithValue("@foto", string.IsNullOrEmpty(taxista.Foto) ? DBNull.Value : (object)taxista.Foto);
                    comando.Parameters.AddWithValue("@activo", taxista.Activo);
                    comando.ExecuteNonQuery();
                }
            }
        }

        public void Modificar(Taxista taxista)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = @"
                    UPDATE taxistas SET nombre = @nombre, apellidos = @apellidos, licencia = @licencia, telefono = @telefono,
                        direccion = @direccion, rfc = @rfc, fecha_nacimiento = @fecha_nacimiento,
                        numero_emergencia = @numero_emergencia, fecha_vencimiento_licencia = @fecha_vencimiento_licencia,
                        foto = @foto, activo = @activo
                    WHERE id = @id";

                using (var comando = new NpgsqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@nombre", taxista.Nombre);
                    comando.Parameters.AddWithValue("@apellidos", taxista.Apellidos);
                    comando.Parameters.AddWithValue("@licencia", taxista.Licencia);
                    comando.Parameters.AddWithValue("@telefono", taxista.Telefono);
                    comando.Parameters.AddWithValue("@direccion", string.IsNullOrEmpty(taxista.Direccion) ? DBNull.Value : (object)taxista.Direccion);
                    comando.Parameters.AddWithValue("@rfc", string.IsNullOrEmpty(taxista.RFC) ? DBNull.Value : (object)taxista.RFC);
                    comando.Parameters.AddWithValue("@fecha_nacimiento", taxista.FechaNacimiento.HasValue ? (object)taxista.FechaNacimiento.Value.Date : DBNull.Value);
                    comando.Parameters.AddWithValue("@numero_emergencia", string.IsNullOrEmpty(taxista.NumeroEmergencia) ? DBNull.Value : (object)taxista.NumeroEmergencia);
                    comando.Parameters.AddWithValue("@fecha_vencimiento_licencia", taxista.FechaVencimientoLicencia.HasValue ? (object)taxista.FechaVencimientoLicencia.Value.Date : DBNull.Value);
                    comando.Parameters.AddWithValue("@foto", string.IsNullOrEmpty(taxista.Foto) ? DBNull.Value : (object)taxista.Foto);
                    comando.Parameters.AddWithValue("@activo", taxista.Activo);
                    comando.Parameters.AddWithValue("@id", taxista.Id);
                    comando.ExecuteNonQuery();
                }
            }
        }

        public bool LicenciaExiste(string licencia, int? excluirId = null)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = "SELECT COUNT(*) FROM taxistas WHERE licencia = @licencia";
                if (excluirId.HasValue)
                    sql += " AND id != @id";

                using (var comando = new NpgsqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@licencia", licencia);
                    if (excluirId.HasValue)
                        comando.Parameters.AddWithValue("@id", excluirId.Value);
                    return (long)(comando.ExecuteScalar() ?? 0) > 0;
                }
            }
        }

        public void Eliminar(int id)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = "DELETE FROM taxistas WHERE id = @id";
                using (var comando = new NpgsqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@id", id);
                    comando.ExecuteNonQuery();
                }
            }
        }
    }
}
