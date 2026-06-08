using System;
using System.Collections.Generic;
using Npgsql;
using TaxisSMG.Modelos;

namespace TaxisSMG.Datos
{
    public class RepositorioViaje
    {
        static RepositorioViaje()
        {
            try
            {
                using (var conexion = ConexionBD.ObtenerConexion())
                using (var cmd = new NpgsqlCommand(@"
                    ALTER TABLE viajes
                    ADD COLUMN IF NOT EXISTS es_ruta_larga BOOLEAN NOT NULL DEFAULT FALSE,
                    ADD COLUMN IF NOT EXISTS hora_regreso TIME", conexion))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }

        private const string ColumnasBase = @"
            v.id, v.folio, v.fecha_creacion, v.fecha_programada,
            v.hora_programada, v.taxista_id, t.nombre,
            v.vehiculo_id, veh.placa, v.ruta_destino_final,
            COALESCE(v.observaciones_generales,''), v.estado,
            COUNT(p.id) AS total_pasajeros,
            COALESCE(SUM(p.precio), 0) AS total_ingresos,
            COALESCE(v.tarifa, 0) AS tarifa,
            v.operador_id, COALESCE(uo.nombre_completo, '') AS nombre_operador,
            v.hora_salida, v.hora_llegada,
            COALESCE(v.es_ruta_larga, FALSE), v.hora_regreso";

        private const string JoinsBase = @"
            FROM viajes v
            JOIN taxistas t ON v.taxista_id = t.id
            JOIN vehiculos veh ON v.vehiculo_id = veh.id
            LEFT JOIN pasajeros_viaje p ON v.id = p.viaje_id
            LEFT JOIN usuarios uo ON v.operador_id = uo.id";

        private const string GroupByBase = @"
            GROUP BY v.id, v.folio, v.fecha_creacion, v.fecha_programada,
                     v.hora_programada, v.taxista_id, t.nombre,
                     v.vehiculo_id, veh.placa, v.ruta_destino_final,
                     v.observaciones_generales, v.estado, v.tarifa,
                     v.operador_id, uo.nombre_completo,
                     v.hora_salida, v.hora_llegada,
                     v.es_ruta_larga, v.hora_regreso";

        public List<Viaje> ObtenerPorFiltro(string filtro = "hoy")
        {
            var lista = new List<Viaje>();
            string condicion = filtro switch
            {
                "manana" => "WHERE v.fecha_programada = CURRENT_DATE + INTERVAL '1 day'",
                "todos"  => "WHERE v.fecha_programada >= CURRENT_DATE - INTERVAL '7 days'",
                _        => "WHERE v.fecha_programada = CURRENT_DATE"
            };

            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = $@"
                    SELECT {ColumnasBase}
                    {JoinsBase}
                    {condicion}
                    {GroupByBase}
                    ORDER BY 
                             CASE WHEN v.estado = 'Programado' THEN 0 ELSE 1 END,
                             v.fecha_programada ASC, v.hora_programada ASC";

                using (var cmd = new NpgsqlCommand(sql, conexion))
                using (var lector = cmd.ExecuteReader())
                    while (lector.Read())
                        lista.Add(MapearViaje(lector));
            }
            return lista;
        }

        public Viaje? ObtenerPorId(int id)
        {
            Viaje? viaje = null;
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = $@"
                    SELECT v.id, v.folio, v.fecha_creacion, v.fecha_programada,
                           v.hora_programada, v.taxista_id, t.nombre,
                           v.vehiculo_id, veh.placa, v.ruta_destino_final,
                           COALESCE(v.observaciones_generales,''), v.estado,
                           0::bigint, 0::numeric,
                           COALESCE(v.tarifa, 0),
                           v.operador_id, COALESCE(uo.nombre_completo, '') AS nombre_operador,
                           v.hora_salida, v.hora_llegada,
                           COALESCE(v.es_ruta_larga, FALSE), v.hora_regreso
                    FROM viajes v
                    JOIN taxistas t ON v.taxista_id = t.id
                    JOIN vehiculos veh ON v.vehiculo_id = veh.id
                    LEFT JOIN usuarios uo ON v.operador_id = uo.id
                    WHERE v.id = @id";

                using (var cmd = new NpgsqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var lector = cmd.ExecuteReader())
                        if (lector.Read()) viaje = MapearViaje(lector);
                }

                if (viaje != null)
                {
                    string sqlPax = @"SELECT id, viaje_id, nombre_pasajero, es_menor,
                                             ruta_destino, precio, COALESCE(observacion,'')
                                      FROM pasajeros_viaje WHERE viaje_id = @id ORDER BY id";
                    using (var cmd2 = new NpgsqlCommand(sqlPax, conexion))
                    {
                        cmd2.Parameters.AddWithValue("@id", id);
                        using (var r = cmd2.ExecuteReader())
                            while (r.Read())
                                viaje.Pasajeros.Add(new PasajeroViaje
                                {
                                    Id = r.GetInt32(0), ViajeId = r.GetInt32(1),
                                    NombrePasajero = r.GetString(2), EsMenor = r.GetBoolean(3),
                                    RutaDestino = r.GetString(4), Precio = r.GetDecimal(5),
                                    Observacion = r.GetString(6)
                                });
                    }
                }
            }
            return viaje;
        }

        public int Insertar(Viaje viaje)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = @"
                    INSERT INTO viajes (folio, fecha_programada, hora_programada,
                                       taxista_id, vehiculo_id, ruta_destino_final,
                                       tarifa, observaciones_generales, estado, operador_id,
                                       hora_salida, hora_llegada,
                                       es_ruta_larga, hora_regreso)
                    VALUES (@folio, @fecha, @hora, @taxista_id, @vehiculo_id,
                            @ruta, @tarifa, @obs, @estado, @operador_id,
                            @hora_salida, @hora_llegada,
                            @es_ruta_larga, @hora_regreso)
                    RETURNING id";

                using (var cmd = new NpgsqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@folio", viaje.Folio);
                    cmd.Parameters.AddWithValue("@fecha", viaje.FechaProgramada.Date);
                    cmd.Parameters.AddWithValue("@hora", viaje.HoraProgramada);
                    cmd.Parameters.AddWithValue("@taxista_id", viaje.TaxistaId);
                    cmd.Parameters.AddWithValue("@vehiculo_id", viaje.VehiculoId);
                    cmd.Parameters.AddWithValue("@ruta", viaje.RutaDestinoFinal);
                    cmd.Parameters.AddWithValue("@tarifa", viaje.Tarifa);
                    cmd.Parameters.AddWithValue("@obs",
                        string.IsNullOrEmpty(viaje.ObservacionesGenerales)
                        ? (object)DBNull.Value : viaje.ObservacionesGenerales);
                    cmd.Parameters.AddWithValue("@estado", viaje.Estado);
                    cmd.Parameters.AddWithValue("@operador_id", (object?)viaje.OperadorId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@hora_salida", (object?)viaje.HoraSalida ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@hora_llegada", (object?)viaje.HoraLlegada ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@es_ruta_larga", viaje.EsRutaLarga);
                    cmd.Parameters.AddWithValue("@hora_regreso", (object?)viaje.HoraRegreso ?? DBNull.Value);
                    return (int)(cmd.ExecuteScalar() ?? 0);
                }
            }
        }

        public void ActualizarEstado(int id, string nuevoEstado)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = "UPDATE viajes SET estado = @estado WHERE id = @id";
                using (var cmd = new NpgsqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@estado", nuevoEstado);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Modificar(Viaje viaje)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = @"
                    UPDATE viajes 
                    SET fecha_programada = @fecha, hora_programada = @hora,
                        taxista_id = @taxista_id, vehiculo_id = @vehiculo_id, 
                        ruta_destino_final = @ruta, tarifa = @tarifa,
                        observaciones_generales = @obs, estado = @estado,
                        operador_id = @operador_id,
                        hora_salida = @hora_salida, hora_llegada = @hora_llegada,
                        es_ruta_larga = @es_ruta_larga, hora_regreso = @hora_regreso
                    WHERE id = @id";

                using (var cmd = new NpgsqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@fecha", viaje.FechaProgramada.Date);
                    cmd.Parameters.AddWithValue("@hora", viaje.HoraProgramada);
                    cmd.Parameters.AddWithValue("@taxista_id", viaje.TaxistaId);
                    cmd.Parameters.AddWithValue("@vehiculo_id", viaje.VehiculoId);
                    cmd.Parameters.AddWithValue("@ruta", viaje.RutaDestinoFinal);
                    cmd.Parameters.AddWithValue("@tarifa", viaje.Tarifa);
                    cmd.Parameters.AddWithValue("@obs",
                        string.IsNullOrEmpty(viaje.ObservacionesGenerales)
                        ? (object)DBNull.Value : viaje.ObservacionesGenerales);
                    cmd.Parameters.AddWithValue("@estado", viaje.Estado);
                    cmd.Parameters.AddWithValue("@operador_id", (object?)viaje.OperadorId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@hora_salida", (object?)viaje.HoraSalida ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@hora_llegada", (object?)viaje.HoraLlegada ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@es_ruta_larga", viaje.EsRutaLarga);
                    cmd.Parameters.AddWithValue("@hora_regreso", (object?)viaje.HoraRegreso ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", viaje.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(int id)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = "DELETE FROM viajes WHERE id = @id";
                using (var cmd = new NpgsqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public Dictionary<int, int> ObtenerConteoViajesPorTaxista(DateTime fecha)
        {
            var conteo = new Dictionary<int, int>();
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = @"
                    SELECT taxista_id, COUNT(*) 
                    FROM viajes 
                    WHERE fecha_programada = @fecha
                    GROUP BY taxista_id";
                using (var cmd = new NpgsqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@fecha", fecha.Date);
                    using (var lector = cmd.ExecuteReader())
                        while (lector.Read())
                            conteo[lector.GetInt32(0)] = (int)lector.GetInt64(1);
                }
            }
            return conteo;
        }

        public Dictionary<int, int> ObtenerConteoViajesPorVehiculo(DateTime fecha)
        {
            var conteo = new Dictionary<int, int>();
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = @"
                    SELECT vehiculo_id, COUNT(*) 
                    FROM viajes 
                    WHERE fecha_programada = @fecha
                    GROUP BY vehiculo_id";
                using (var cmd = new NpgsqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@fecha", fecha.Date);
                    using (var lector = cmd.ExecuteReader())
                        while (lector.Read())
                            conteo[lector.GetInt32(0)] = (int)lector.GetInt64(1);
                }
            }
            return conteo;
        }

        public bool ExisteConflictoHorario(int? taxistaId, int? vehiculoId, DateTime fecha, TimeSpan hora, int excludeViajeId = 0)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = @"
                    SELECT COUNT(*) FROM viajes 
                    WHERE fecha_programada = @fecha
                      AND estado IN ('Programado', 'En Curso')
                      AND id != @exclude
                      AND (
                           (hora_programada >= @hora - INTERVAL '30 minutes' 
                            AND hora_programada <= @hora + INTERVAL '30 minutes')
                      )";

                if (taxistaId.HasValue)
                    sql += " AND taxista_id = @taxista_id";
                if (vehiculoId.HasValue)
                    sql += " AND vehiculo_id = @vehiculo_id";

                if (!taxistaId.HasValue && !vehiculoId.HasValue)
                    return false;

                using (var cmd = new NpgsqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@fecha", fecha.Date);
                    cmd.Parameters.AddWithValue("@hora", hora);
                    cmd.Parameters.AddWithValue("@exclude", excludeViajeId);
                    if (taxistaId.HasValue)
                        cmd.Parameters.AddWithValue("@taxista_id", taxistaId.Value);
                    if (vehiculoId.HasValue)
                        cmd.Parameters.AddWithValue("@vehiculo_id", vehiculoId.Value);
                    long count = (long)(cmd.ExecuteScalar() ?? 0L);
                    return count > 0;
                }
            }
        }

        public int ContarPorFecha(DateTime fecha)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = "SELECT COUNT(*) FROM viajes WHERE fecha_programada = @fecha";
                using (var cmd = new NpgsqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@fecha", fecha.Date);
                    return (int)(long)(cmd.ExecuteScalar() ?? 0L);
                }
            }
        }

        public (int viajesHoy, int pasajerosHoy, decimal ingresosHoy) ObtenerResumenHoy()
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = @"
                    SELECT COUNT(DISTINCT v.id),
                           COUNT(p.id),
                           COALESCE(SUM(v.tarifa), 0)
                    FROM viajes v
                    LEFT JOIN pasajeros_viaje p ON v.id = p.viaje_id
                    WHERE v.fecha_programada = CURRENT_DATE";
                using (var cmd = new NpgsqlCommand(sql, conexion))
                using (var lector = cmd.ExecuteReader())
                    if (lector.Read())
                        return ((int)lector.GetInt64(0), (int)lector.GetInt64(1), lector.GetDecimal(2));
            }
            return (0, 0, 0);
        }

        public (List<int> taxistaIds, List<int> vehiculoIds) ObtenerIdsRutaLargaHoy()
        {
            var taxistas = new List<int>();
            var vehiculos = new List<int>();
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = @"
                    SELECT taxista_id, vehiculo_id FROM viajes
                    WHERE fecha_programada = CURRENT_DATE
                      AND es_ruta_larga = TRUE
                      AND estado IN ('Programado', 'En Curso')";
                using (var cmd = new NpgsqlCommand(sql, conexion))
                using (var lector = cmd.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        taxistas.Add(lector.GetInt32(0));
                        vehiculos.Add(lector.GetInt32(1));
                    }
                }
            }
            return (taxistas, vehiculos);
        }

        public (int[] conteos, string[] etiquetas) ObtenerViajesPorSemana()
        {
            var conteos = new int[7];
            var etiquetas = new string[7];
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = @"
                    SELECT v.fecha_programada, COUNT(DISTINCT v.id)
                    FROM viajes v
                    WHERE v.fecha_programada >= CURRENT_DATE - INTERVAL '6 days'
                      AND v.fecha_programada <= CURRENT_DATE
                    GROUP BY v.fecha_programada
                    ORDER BY v.fecha_programada ASC";
                using (var cmd = new NpgsqlCommand(sql, conexion))
                using (var lector = cmd.ExecuteReader())
                {
                    var datos = new Dictionary<DateTime, int>();
                    while (lector.Read())
                        datos[lector.GetDateTime(0).Date] = (int)lector.GetInt64(1);

                    for (int i = 0; i < 7; i++)
                    {
                        var dia = DateTime.Today.AddDays(-6 + i);
                        etiquetas[i] = dia.ToString("ddd");
                        conteos[i] = datos.TryGetValue(dia, out var c) ? c : 0;
                    }
                }
            }
            return (conteos, etiquetas);
        }

        public List<Viaje> Filtrar(string? textoBusqueda, string? estado,
                                   DateTime fechaInicio, DateTime fechaFin)
        {
            var lista = new List<Viaje>();
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = $@"
                    SELECT {ColumnasBase}
                    {JoinsBase}
                    WHERE v.fecha_programada >= @inicio AND v.fecha_programada <= @fin";

                if (!string.IsNullOrWhiteSpace(estado))
                    sql += " AND v.estado = @estado";

                if (!string.IsNullOrWhiteSpace(textoBusqueda))
                    sql += @" AND (v.folio ILIKE @busqueda
                               OR t.nombre ILIKE @busqueda
                               OR veh.placa ILIKE @busqueda)";

                sql += $@" {GroupByBase}
                    ORDER BY v.fecha_programada DESC, v.hora_programada DESC";

                using (var cmd = new NpgsqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@inicio", fechaInicio.Date);
                    cmd.Parameters.AddWithValue("@fin", fechaFin.Date);
                    if (!string.IsNullOrWhiteSpace(estado))
                        cmd.Parameters.AddWithValue("@estado", estado);
                    if (!string.IsNullOrWhiteSpace(textoBusqueda))
                        cmd.Parameters.AddWithValue("@busqueda", $"%{textoBusqueda}%");
                    using (var lector = cmd.ExecuteReader())
                        while (lector.Read()) lista.Add(MapearViaje(lector));
                }
            }
            return lista;
        }

        public List<Viaje> Filtrar(DateTime fechaInicio, DateTime fechaFin,
                                   int? taxistaId = null, int? vehiculoId = null,
                                   int? operadorId = null)
        {
            var lista = new List<Viaje>();
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = $@"
                    SELECT {ColumnasBase}
                    {JoinsBase}
                    WHERE v.fecha_programada >= @inicio AND v.fecha_programada <= @fin";

                if (taxistaId.HasValue) sql += " AND v.taxista_id = @taxista_id";
                if (vehiculoId.HasValue) sql += " AND v.vehiculo_id = @vehiculo_id";
                if (operadorId.HasValue) sql += " AND v.operador_id = @operador_id";

                sql += $@" {GroupByBase}
                    ORDER BY 
                        CASE WHEN v.estado = 'Programado' THEN 0 ELSE 1 END,
                        v.fecha_programada DESC, v.hora_programada DESC";

                using (var cmd = new NpgsqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@inicio", fechaInicio.Date);
                    cmd.Parameters.AddWithValue("@fin", fechaFin.Date);
                    if (taxistaId.HasValue) cmd.Parameters.AddWithValue("@taxista_id", taxistaId.Value);
                    if (vehiculoId.HasValue) cmd.Parameters.AddWithValue("@vehiculo_id", vehiculoId.Value);
                    if (operadorId.HasValue) cmd.Parameters.AddWithValue("@operador_id", operadorId.Value);
                    using (var lector = cmd.ExecuteReader())
                        while (lector.Read()) lista.Add(MapearViaje(lector));
                }
            }
            return lista;
        }

        private Viaje MapearViaje(NpgsqlDataReader r)
        {
            return new Viaje
            {
                Id = r.GetInt32(0), Folio = r.GetString(1),
                FechaCreacion = r.GetDateTime(2), FechaProgramada = r.GetDateTime(3),
                HoraProgramada = r.IsDBNull(4) ? TimeSpan.Zero : r.GetFieldValue<TimeSpan>(4),
                TaxistaId = r.GetInt32(5), NombreTaxista = r.GetString(6),
                VehiculoId = r.GetInt32(7), PlacaVehiculo = r.GetString(8),
                RutaDestinoFinal = r.IsDBNull(9) ? string.Empty : r.GetString(9),
                ObservacionesGenerales = r.GetString(10),
                Estado = r.GetString(11),
                TotalPasajeros = (int)r.GetInt64(12), TotalIngresos = r.GetDecimal(13),
                Tarifa = r.GetDecimal(14),
                OperadorId = r.IsDBNull(15) ? null : (int?)r.GetInt32(15),
                NombreOperador = r.GetString(16),
                HoraSalida = r.IsDBNull(17) ? null : r.GetFieldValue<TimeSpan>(17),
                HoraLlegada = r.IsDBNull(18) ? null : r.GetFieldValue<TimeSpan>(18),
                EsRutaLarga = r.GetBoolean(19),
                HoraRegreso = r.IsDBNull(20) ? null : r.GetFieldValue<TimeSpan>(20)
            };
        }
    }
}
