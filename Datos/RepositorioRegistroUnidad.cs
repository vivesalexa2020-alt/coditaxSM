using System;
using System.Collections.Generic;
using Npgsql;
using TaxisSMG.Modelos;

namespace TaxisSMG.Datos
{
    public class RepositorioRegistroUnidad
    {
        static RepositorioRegistroUnidad()
        {
            try
            {
                using (var conexion = ConexionBD.ObtenerConexion())
                using (var cmd = new NpgsqlCommand(@"
                    CREATE TABLE IF NOT EXISTS registro_unidades_turno (
                        id SERIAL PRIMARY KEY,
                        turno_id INT NOT NULL REFERENCES turnos(id) ON DELETE CASCADE,
                        vehiculo_id INT NOT NULL REFERENCES vehiculos(id) ON DELETE RESTRICT,
                        hora_entrada TIME NOT NULL,
                        hora_salida TIME,
                        observaciones TEXT
                    )", conexion))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            catch { /* Tabla ya existe -- creacion idempotente */ }
        }

        public List<RegistroUnidadTurno> ObtenerPorTurno(int turnoId)
        {
            var lista = new List<RegistroUnidadTurno>();
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = @"
                    SELECT r.id, r.turno_id, r.vehiculo_id, v.placa,
                           v.marca || ' ' || v.modelo || ' (' || v.anio || ')',
                           r.hora_entrada, r.hora_salida,
                           COALESCE(r.observaciones, '')
                    FROM registro_unidades_turno r
                    JOIN vehiculos v ON r.vehiculo_id = v.id
                    WHERE r.turno_id = @id
                    ORDER BY r.hora_entrada ASC";
                using (var cmd = new NpgsqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@id", turnoId);
                    using (var lector = cmd.ExecuteReader())
                        while (lector.Read())
                            lista.Add(new RegistroUnidadTurno
                            {
                                Id = lector.GetInt32(0),
                                TurnoId = lector.GetInt32(1),
                                VehiculoId = lector.GetInt32(2),
                                PlacaVehiculo = lector.GetString(3),
                                DescripcionVehiculo = lector.GetString(4),
                                HoraEntrada = lector.GetFieldValue<TimeSpan>(5),
                                HoraSalida = lector.IsDBNull(6) ? null : lector.GetFieldValue<TimeSpan>(6),
                                Observaciones = lector.GetString(7)
                            });
                }
            }
            return lista;
        }

        public void Insertar(RegistroUnidadTurno registro)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = @"
                    INSERT INTO registro_unidades_turno (turno_id, vehiculo_id, hora_entrada, hora_salida, observaciones)
                    VALUES (@turno, @vehiculo, @entrada, @salida, @obs)";
                using (var cmd = new NpgsqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@turno", registro.TurnoId);
                    cmd.Parameters.AddWithValue("@vehiculo", registro.VehiculoId);
                    cmd.Parameters.AddWithValue("@entrada", registro.HoraEntrada);
                    cmd.Parameters.AddWithValue("@salida", (object?)registro.HoraSalida ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@obs",
                        string.IsNullOrEmpty(registro.Observaciones) ? DBNull.Value : registro.Observaciones);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void ActualizarSalida(int id, TimeSpan horaSalida)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = "UPDATE registro_unidades_turno SET hora_salida = @salida WHERE id = @id";
                using (var cmd = new NpgsqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@salida", horaSalida);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
