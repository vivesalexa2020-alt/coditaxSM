using System;
using System.Collections.Generic;
using Npgsql;
using TaxisSMG.Modelos;

namespace TaxisSMG.Datos
{
    public class RepositorioTurno
    {
        static RepositorioTurno()
        {
            try
            {
                using (var conexion = ConexionBD.ObtenerConexion())
                {
                    using (var cmd = new NpgsqlCommand(@"
                        CREATE TABLE IF NOT EXISTS turnos (
                            id SERIAL PRIMARY KEY,
                            operador_id INT NOT NULL REFERENCES usuarios(id) ON DELETE RESTRICT,
                            fecha_inicio TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
                            fecha_fin TIMESTAMP,
                            activo BOOLEAN NOT NULL DEFAULT TRUE
                        )", conexion))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    using (var cmd = new NpgsqlCommand(@"
                        ALTER TABLE turnos
                        ADD COLUMN IF NOT EXISTS total_ingresos NUMERIC(10,2) NOT NULL DEFAULT 0,
                        ADD COLUMN IF NOT EXISTS total_viajes INT NOT NULL DEFAULT 0,
                        ADD COLUMN IF NOT EXISTS total_pasajeros INT NOT NULL DEFAULT 0,
                        ADD COLUMN IF NOT EXISTS total_paquetes INT NOT NULL DEFAULT 0", conexion))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { /* Tabla ya existe -- creacion idempotente */ }
        }

        public Turno? ObtenerActivoPorOperador(int operadorId)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = @"
                    SELECT t.id, t.operador_id, u.nombre_completo,
                           t.fecha_inicio, t.fecha_fin, t.activo,
                           COALESCE(t.total_ingresos, 0), COALESCE(t.total_viajes, 0),
                           COALESCE(t.total_pasajeros, 0), COALESCE(t.total_paquetes, 0)
                    FROM turnos t
                    JOIN usuarios u ON t.operador_id = u.id
                    WHERE t.operador_id = @op AND t.activo = TRUE
                    ORDER BY t.fecha_inicio DESC LIMIT 1";
                using (var cmd = new NpgsqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@op", operadorId);
                    using (var lector = cmd.ExecuteReader())
                        if (lector.Read())
                            return MapearTurno(lector);
                }
            }
            return null;
        }

        public int IniciarTurno(int operadorId)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = @"
                    INSERT INTO turnos (operador_id, fecha_inicio, activo)
                    VALUES (@op, @fecha, TRUE) RETURNING id";
                using (var cmd = new NpgsqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@op", operadorId);
                    cmd.Parameters.AddWithValue("@fecha", DateTime.Now);
                    return (int)(cmd.ExecuteScalar() ?? 0);
                }
            }
        }

        public void CerrarTurno(int turnoId, decimal totalIngresos = 0, int totalViajes = 0, int totalPasajeros = 0, int totalPaquetes = 0)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = @"UPDATE turnos SET fecha_fin = @fin, activo = FALSE,
                               total_ingresos = @ingresos, total_viajes = @viajes,
                               total_pasajeros = @pasajeros, total_paquetes = @paquetes
                               WHERE id = @id";
                using (var cmd = new NpgsqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@fin", DateTime.Now);
                    cmd.Parameters.AddWithValue("@ingresos", totalIngresos);
                    cmd.Parameters.AddWithValue("@viajes", totalViajes);
                    cmd.Parameters.AddWithValue("@pasajeros", totalPasajeros);
                    cmd.Parameters.AddWithValue("@paquetes", totalPaquetes);
                    cmd.Parameters.AddWithValue("@id", turnoId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Turno> ObtenerTodos(DateTime? desde = null, DateTime? hasta = null, int? operadorId = null)
        {
            var lista = new List<Turno>();
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = @"
                    SELECT t.id, t.operador_id, u.nombre_completo,
                           t.fecha_inicio, t.fecha_fin, t.activo,
                           COALESCE(t.total_ingresos, 0), COALESCE(t.total_viajes, 0),
                           COALESCE(t.total_pasajeros, 0), COALESCE(t.total_paquetes, 0)
                    FROM turnos t
                    JOIN usuarios u ON t.operador_id = u.id
                    WHERE 1=1";
                if (desde.HasValue) sql += " AND t.fecha_inicio >= @desde";
                if (hasta.HasValue) sql += " AND t.fecha_inicio <= @hasta";
                if (operadorId.HasValue) sql += " AND t.operador_id = @op";
                sql += " ORDER BY t.fecha_inicio DESC";

                using (var cmd = new NpgsqlCommand(sql, conexion))
                {
                    if (desde.HasValue) cmd.Parameters.AddWithValue("@desde", desde.Value.Date);
                    if (hasta.HasValue) cmd.Parameters.AddWithValue("@hasta", hasta.Value.Date.AddDays(1));
                    if (operadorId.HasValue) cmd.Parameters.AddWithValue("@op", operadorId.Value);
                    using (var lector = cmd.ExecuteReader())
                        while (lector.Read())
                            lista.Add(MapearTurno(lector));
                }
            }
            return lista;
        }

        private Turno MapearTurno(NpgsqlDataReader r)
        {
            return new Turno
            {
                Id = r.GetInt32(0),
                OperadorId = r.GetInt32(1),
                NombreOperador = r.GetString(2),
                FechaInicio = r.GetDateTime(3),
                FechaFin = r.IsDBNull(4) ? null : r.GetDateTime(4),
                Activo = r.GetBoolean(5),
                TotalIngresos = r.IsDBNull(6) ? 0 : r.GetDecimal(6),
                TotalViajes = r.IsDBNull(7) ? 0 : r.GetInt32(7),
                TotalPasajeros = r.IsDBNull(8) ? 0 : r.GetInt32(8),
                TotalPaquetes = r.IsDBNull(9) ? 0 : r.GetInt32(9)
            };
        }
    }
}
