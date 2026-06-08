using System;
using System.Collections.Generic;
using Npgsql;
using TaxisSMG.Modelos;

namespace TaxisSMG.Datos
{
    public class RepositorioPasajero
    {
        public List<Pasajero> ObtenerTodos()
        {
            var lista = new List<Pasajero>();
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = @"SELECT id, nombre, apellidos,
                               telefono, edad, genero, destino, tiempo_llegada, tipo,
                               direccion_origen, hora_solicitud, punto_recogida,
                               hora_reservada, lugares_reservados, fecha_registro
                               FROM pasajeros ORDER BY fecha_registro DESC";
                using (var cmd = new NpgsqlCommand(sql, conexion))
                using (var lector = cmd.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        lista.Add(new Pasajero
                        {
                            Id = lector.GetInt32(0),
                            Nombre = lector.GetString(1),
                            Apellidos = lector.GetString(2),
                            Telefono = lector.GetString(3),
                            Edad = lector.GetInt32(4),
                            Genero = lector.GetString(5),
                            Destino = lector.IsDBNull(6) ? null : lector.GetString(6),
                            TiempoLlegada = lector.IsDBNull(7) ? null : lector.GetTimeSpan(7),
                            Tipo = lector.IsDBNull(8) ? null : lector.GetString(8),
                            DireccionOrigen = lector.IsDBNull(9) ? null : lector.GetString(9),
                            HoraSolicitud = lector.IsDBNull(10) ? null : lector.GetTimeSpan(10),
                            PuntoRecogida = lector.IsDBNull(11) ? null : lector.GetString(11),
                            HoraReservada = lector.IsDBNull(12) ? null : lector.GetTimeSpan(12),
                            LugaresReservados = lector.IsDBNull(13) ? 1 : lector.GetInt32(13),
                            FechaRegistro = lector.GetDateTime(14)
                        });
                    }
                }
            }
            return lista;
        }

        public void Insertar(Pasajero pasajero)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = @"INSERT INTO pasajeros (nombre, apellidos,
                               telefono, edad, genero, destino, tiempo_llegada, tipo,
                               direccion_origen, hora_solicitud, punto_recogida,
                               hora_reservada, lugares_reservados)
                               VALUES (@nombre, @apellidos, @telefono, @edad,
                                       @genero, @destino, @tiempo, @tipo,
                                       @direccion, @hora, @recogida, @hora_res, @lugares)";
                using (var cmd = new NpgsqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@nombre", pasajero.Nombre);
                    cmd.Parameters.AddWithValue("@apellidos", pasajero.Apellidos);
                    cmd.Parameters.AddWithValue("@telefono", pasajero.Telefono);
                    cmd.Parameters.AddWithValue("@edad", pasajero.Edad);
                    cmd.Parameters.AddWithValue("@genero", pasajero.Genero);
                    cmd.Parameters.AddWithValue("@destino", string.IsNullOrEmpty(pasajero.Destino) ? (object)DBNull.Value : pasajero.Destino);
                    cmd.Parameters.AddWithValue("@tiempo", (object?)pasajero.TiempoLlegada ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@tipo", string.IsNullOrEmpty(pasajero.Tipo) ? (object)DBNull.Value : pasajero.Tipo);
                    cmd.Parameters.AddWithValue("@direccion", string.IsNullOrEmpty(pasajero.DireccionOrigen) ? (object)DBNull.Value : pasajero.DireccionOrigen);
                    cmd.Parameters.AddWithValue("@hora", (object?)pasajero.HoraSolicitud ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@recogida", string.IsNullOrEmpty(pasajero.PuntoRecogida) ? (object)DBNull.Value : pasajero.PuntoRecogida);
                    cmd.Parameters.AddWithValue("@hora_res", (object?)pasajero.HoraReservada ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@lugares", pasajero.LugaresReservados);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Modificar(Pasajero pasajero)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = @"UPDATE pasajeros SET nombre = @nombre, apellidos = @apellidos,
                               telefono = @telefono, edad = @edad,
                               genero = @genero, destino = @destino, tiempo_llegada = @tiempo,
                               tipo = @tipo, direccion_origen = @direccion, hora_solicitud = @hora,
                               punto_recogida = @recogida, hora_reservada = @hora_res,
                               lugares_reservados = @lugares
                               WHERE id = @id";
                using (var cmd = new NpgsqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@nombre", pasajero.Nombre);
                    cmd.Parameters.AddWithValue("@apellidos", pasajero.Apellidos);
                    cmd.Parameters.AddWithValue("@telefono", pasajero.Telefono);
                    cmd.Parameters.AddWithValue("@edad", pasajero.Edad);
                    cmd.Parameters.AddWithValue("@genero", pasajero.Genero);
                    cmd.Parameters.AddWithValue("@destino", string.IsNullOrEmpty(pasajero.Destino) ? (object)DBNull.Value : pasajero.Destino);
                    cmd.Parameters.AddWithValue("@tiempo", (object?)pasajero.TiempoLlegada ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@tipo", string.IsNullOrEmpty(pasajero.Tipo) ? (object)DBNull.Value : pasajero.Tipo);
                    cmd.Parameters.AddWithValue("@direccion", string.IsNullOrEmpty(pasajero.DireccionOrigen) ? (object)DBNull.Value : pasajero.DireccionOrigen);
                    cmd.Parameters.AddWithValue("@hora", (object?)pasajero.HoraSolicitud ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@recogida", string.IsNullOrEmpty(pasajero.PuntoRecogida) ? (object)DBNull.Value : pasajero.PuntoRecogida);
                    cmd.Parameters.AddWithValue("@hora_res", (object?)pasajero.HoraReservada ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@lugares", pasajero.LugaresReservados);
                    cmd.Parameters.AddWithValue("@id", pasajero.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(int id)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = "DELETE FROM pasajeros WHERE id = @id";
                using (var cmd = new NpgsqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}

