using System;
using System.Collections.Generic;
using Npgsql;
using TaxisSMG.Modelos;

namespace TaxisSMG.Datos
{
    public class RepositorioPaqueteria
    {
        private const string SqlBase = @"
            SELECT p.id, p.remitente, p.destinatario, p.telefono_destinatario,
                   p.direccion_origen, p.direccion_destino, COALESCE(p.descripcion,''),
                   p.peso, p.precio, p.fecha_envio, p.estado,
                   COALESCE(p.taxista_id,0), COALESCE(t.nombre,''),
                   COALESCE(p.vehiculo_id,0), COALESCE(veh.numero_economico || ' - ' || veh.placa, '')
            FROM paquetes p
            LEFT JOIN taxistas t ON p.taxista_id = t.id
            LEFT JOIN vehiculos veh ON p.vehiculo_id = veh.id";

        public List<Paquete> ObtenerTodos()
        {
            var lista = new List<Paquete>();
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = SqlBase + " ORDER BY p.fecha_envio DESC, p.id DESC";
                using (var cmd = new NpgsqlCommand(sql, conexion))
                using (var lector = cmd.ExecuteReader())
                {
                    while (lector.Read())
                        lista.Add(Mapear(lector));
                }
            }
            return lista;
        }

        public List<Paquete> Buscar(string texto)
        {
            var lista = new List<Paquete>();
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = SqlBase + @"
                               WHERE p.remitente ILIKE @q OR p.destinatario ILIKE @q
                                  OR p.direccion_destino ILIKE @q
                               ORDER BY p.fecha_envio DESC, p.id DESC";
                using (var cmd = new NpgsqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@q", $"%{texto}%");
                    using (var lector = cmd.ExecuteReader())
                    {
                        while (lector.Read())
                            lista.Add(Mapear(lector));
                    }
                }
            }
            return lista;
        }

        public void Insertar(Paquete paquete)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = @"INSERT INTO paquetes (remitente, destinatario, telefono_destinatario, direccion_origen, direccion_destino, descripcion, peso, precio, fecha_envio, estado, taxista_id, vehiculo_id)
                               VALUES (@remitente, @destinatario, @telefono, @origen, @destino, @descripcion, @peso, @precio, @fecha, @estado, @taxista_id, @vehiculo_id)";
                using (var cmd = new NpgsqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@remitente", paquete.Remitente);
                    cmd.Parameters.AddWithValue("@destinatario", paquete.Destinatario);
                    cmd.Parameters.AddWithValue("@telefono", string.IsNullOrEmpty(paquete.TelefonoDestinatario) ? (object)DBNull.Value : paquete.TelefonoDestinatario);
                    cmd.Parameters.AddWithValue("@origen", string.IsNullOrEmpty(paquete.DireccionOrigen) ? (object)DBNull.Value : paquete.DireccionOrigen);
                    cmd.Parameters.AddWithValue("@destino", string.IsNullOrEmpty(paquete.DireccionDestino) ? (object)DBNull.Value : paquete.DireccionDestino);
                    cmd.Parameters.AddWithValue("@descripcion", string.IsNullOrEmpty(paquete.Descripcion) ? (object)DBNull.Value : paquete.Descripcion);
                    cmd.Parameters.AddWithValue("@peso", paquete.Peso);
                    cmd.Parameters.AddWithValue("@precio", paquete.Precio);
                    cmd.Parameters.AddWithValue("@fecha", paquete.FechaEnvio.Date);
                    cmd.Parameters.AddWithValue("@estado", paquete.Estado);
                    cmd.Parameters.AddWithValue("@taxista_id", paquete.TaxistaId > 0 ? (object)paquete.TaxistaId : DBNull.Value);
                    cmd.Parameters.AddWithValue("@vehiculo_id", paquete.VehiculoId > 0 ? (object)paquete.VehiculoId : DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Modificar(Paquete paquete)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = @"UPDATE paquetes SET remitente = @remitente, destinatario = @destinatario, telefono_destinatario = @telefono, direccion_origen = @origen, direccion_destino = @destino, descripcion = @descripcion, peso = @peso, precio = @precio, fecha_envio = @fecha, estado = @estado, taxista_id = @taxista_id, vehiculo_id = @vehiculo_id WHERE id = @id";
                using (var cmd = new NpgsqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@remitente", paquete.Remitente);
                    cmd.Parameters.AddWithValue("@destinatario", paquete.Destinatario);
                    cmd.Parameters.AddWithValue("@telefono", string.IsNullOrEmpty(paquete.TelefonoDestinatario) ? (object)DBNull.Value : paquete.TelefonoDestinatario);
                    cmd.Parameters.AddWithValue("@origen", string.IsNullOrEmpty(paquete.DireccionOrigen) ? (object)DBNull.Value : paquete.DireccionOrigen);
                    cmd.Parameters.AddWithValue("@destino", string.IsNullOrEmpty(paquete.DireccionDestino) ? (object)DBNull.Value : paquete.DireccionDestino);
                    cmd.Parameters.AddWithValue("@descripcion", string.IsNullOrEmpty(paquete.Descripcion) ? (object)DBNull.Value : paquete.Descripcion);
                    cmd.Parameters.AddWithValue("@peso", paquete.Peso);
                    cmd.Parameters.AddWithValue("@precio", paquete.Precio);
                    cmd.Parameters.AddWithValue("@fecha", paquete.FechaEnvio.Date);
                    cmd.Parameters.AddWithValue("@estado", paquete.Estado);
                    cmd.Parameters.AddWithValue("@taxista_id", paquete.TaxistaId > 0 ? (object)paquete.TaxistaId : DBNull.Value);
                    cmd.Parameters.AddWithValue("@vehiculo_id", paquete.VehiculoId > 0 ? (object)paquete.VehiculoId : DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", paquete.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(int id)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = "DELETE FROM paquetes WHERE id = @id";
                using (var cmd = new NpgsqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static Paquete Mapear(NpgsqlDataReader r)
        {
            return new Paquete
            {
                Id = r.GetInt32(0),
                Remitente = r.GetString(1),
                Destinatario = r.GetString(2),
                TelefonoDestinatario = r.IsDBNull(3) ? null : r.GetString(3),
                DireccionOrigen = r.IsDBNull(4) ? null : r.GetString(4),
                DireccionDestino = r.IsDBNull(5) ? null : r.GetString(5),
                Descripcion = r.GetString(6),
                Peso = r.GetDecimal(7),
                Precio = r.GetDecimal(8),
                FechaEnvio = r.GetDateTime(9),
                Estado = r.GetString(10),
                TaxistaId = r.GetInt32(11),
                NombreTaxista = r.IsDBNull(12) ? null : r.GetString(12),
                VehiculoId = r.GetInt32(13),
                DescripcionVehiculo = r.IsDBNull(14) ? null : r.GetString(14)
            };
        }
    }
}


