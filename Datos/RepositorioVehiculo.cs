using System;
using System.Collections.Generic;
using Npgsql;
using TaxisSMG.Modelos;

namespace TaxisSMG.Datos
{
    public class RepositorioVehiculo
    {
        public List<Vehiculo> ObtenerTodos(bool soloActivos = false)
        {
            var lista = new List<Vehiculo>();
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string columnas = "id, numero_economico, placa, marca, modelo, anio, color, numero_serie, capacidad_pasajeros, tipo_combustible, tarjeta_circulacion, estado, propietario, conductor_asignado";

                string sql = soloActivos
                    ? $"SELECT {columnas} FROM vehiculos WHERE estado = 'Disponible' ORDER BY numero_economico ASC"
                    : $"SELECT {columnas} FROM vehiculos ORDER BY id DESC";

                using (var comando = new NpgsqlCommand(sql, conexion))
                using (var lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        lista.Add(new Vehiculo
                        {
                            Id = lector.GetInt32(0),
                            NumeroEconomico = lector.GetString(1),
                            Placa = lector.GetString(2),
                            Marca = lector.GetString(3),
                            Modelo = lector.GetString(4),
                            Anio = lector.GetInt32(5),
                            Color = lector.IsDBNull(6) ? null : lector.GetString(6),
                            NumeroSerie = lector.IsDBNull(7) ? null : lector.GetString(7),
                            CapacidadPasajeros = lector.IsDBNull(8) ? 4 : lector.GetInt32(8),
                            TipoCombustible = lector.IsDBNull(9) ? null : lector.GetString(9),
                            TarjetaCirculacion = lector.IsDBNull(10) ? null : lector.GetString(10),
                            Estado = lector.GetString(11),
                            Propietario = lector.IsDBNull(12) ? null : lector.GetString(12),
                            ConductorAsignado = lector.IsDBNull(13) ? null : lector.GetString(13)
                        });
                    }
                }
            }
            return lista;
        }

        public void Insertar(Vehiculo vehiculo)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = @"
                    INSERT INTO vehiculos (numero_economico, placa, marca, modelo, anio, color, numero_serie, capacidad_pasajeros, tipo_combustible, tarjeta_circulacion, estado, propietario, conductor_asignado)
                    VALUES (@num_economico, @placa, @marca, @modelo, @anio, @color, @numero_serie, @capacidad_pasajeros, @tipo_combustible, @tarjeta_circulacion, @estado, @propietario, @conductor_asignado)";
                using (var comando = new NpgsqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@num_economico", vehiculo.NumeroEconomico);
                    comando.Parameters.AddWithValue("@placa", vehiculo.Placa);
                    comando.Parameters.AddWithValue("@marca", vehiculo.Marca);
                    comando.Parameters.AddWithValue("@modelo", vehiculo.Modelo);
                    comando.Parameters.AddWithValue("@anio", vehiculo.Anio);
                    comando.Parameters.AddWithValue("@color", string.IsNullOrEmpty(vehiculo.Color) ? DBNull.Value : (object)vehiculo.Color);
                    comando.Parameters.AddWithValue("@numero_serie", string.IsNullOrEmpty(vehiculo.NumeroSerie) ? DBNull.Value : (object)vehiculo.NumeroSerie);
                    comando.Parameters.AddWithValue("@capacidad_pasajeros", vehiculo.CapacidadPasajeros);
                    comando.Parameters.AddWithValue("@tipo_combustible", string.IsNullOrEmpty(vehiculo.TipoCombustible) ? "Gasolina" : (object)vehiculo.TipoCombustible);
                    comando.Parameters.AddWithValue("@tarjeta_circulacion", string.IsNullOrEmpty(vehiculo.TarjetaCirculacion) ? DBNull.Value : (object)vehiculo.TarjetaCirculacion);
                    comando.Parameters.AddWithValue("@estado", vehiculo.Estado);
                    comando.Parameters.AddWithValue("@propietario", string.IsNullOrEmpty(vehiculo.Propietario) ? DBNull.Value : (object)vehiculo.Propietario);
                    comando.Parameters.AddWithValue("@conductor_asignado", string.IsNullOrEmpty(vehiculo.ConductorAsignado) ? DBNull.Value : (object)vehiculo.ConductorAsignado);
                    comando.ExecuteNonQuery();
                }
            }
        }

        public void Modificar(Vehiculo vehiculo)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = @"
                    UPDATE vehiculos SET numero_economico = @num_economico, placa = @placa, marca = @marca, modelo = @modelo, anio = @anio,
                        color = @color, numero_serie = @numero_serie,
                        capacidad_pasajeros = @capacidad_pasajeros, tipo_combustible = @tipo_combustible,
                        tarjeta_circulacion = @tarjeta_circulacion, estado = @estado,
                        propietario = @propietario, conductor_asignado = @conductor_asignado
                    WHERE id = @id";
                using (var comando = new NpgsqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@num_economico", vehiculo.NumeroEconomico);
                    comando.Parameters.AddWithValue("@placa", vehiculo.Placa);
                    comando.Parameters.AddWithValue("@marca", vehiculo.Marca);
                    comando.Parameters.AddWithValue("@modelo", vehiculo.Modelo);
                    comando.Parameters.AddWithValue("@anio", vehiculo.Anio);
                    comando.Parameters.AddWithValue("@color", string.IsNullOrEmpty(vehiculo.Color) ? DBNull.Value : (object)vehiculo.Color);
                    comando.Parameters.AddWithValue("@numero_serie", string.IsNullOrEmpty(vehiculo.NumeroSerie) ? DBNull.Value : (object)vehiculo.NumeroSerie);
                    comando.Parameters.AddWithValue("@capacidad_pasajeros", vehiculo.CapacidadPasajeros);
                    comando.Parameters.AddWithValue("@tipo_combustible", string.IsNullOrEmpty(vehiculo.TipoCombustible) ? "Gasolina" : (object)vehiculo.TipoCombustible);
                    comando.Parameters.AddWithValue("@tarjeta_circulacion", string.IsNullOrEmpty(vehiculo.TarjetaCirculacion) ? DBNull.Value : (object)vehiculo.TarjetaCirculacion);
                    comando.Parameters.AddWithValue("@estado", vehiculo.Estado);
                    comando.Parameters.AddWithValue("@propietario", string.IsNullOrEmpty(vehiculo.Propietario) ? DBNull.Value : (object)vehiculo.Propietario);
                    comando.Parameters.AddWithValue("@conductor_asignado", string.IsNullOrEmpty(vehiculo.ConductorAsignado) ? DBNull.Value : (object)vehiculo.ConductorAsignado);
                    comando.Parameters.AddWithValue("@id", vehiculo.Id);
                    comando.ExecuteNonQuery();
                }
            }
        }

        public bool PlacaExiste(string placa, int? excluirId = null)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = "SELECT COUNT(*) FROM vehiculos WHERE placa = @placa";
                if (excluirId.HasValue)
                    sql += " AND id != @id";

                using (var comando = new NpgsqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@placa", placa);
                    if (excluirId.HasValue)
                        comando.Parameters.AddWithValue("@id", excluirId.Value);

                    return Convert.ToInt32(comando.ExecuteScalar()) > 0;
                }
            }
        }

        public void Eliminar(int id)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = "DELETE FROM vehiculos WHERE id = @id";
                using (var comando = new NpgsqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@id", id);
                    comando.ExecuteNonQuery();
                }
            }
        }

        public List<Vehiculo> ObtenerDisponibles(string? nombreConductor, DateTime fecha, TimeSpan hora)
        {
            var lista = new List<Vehiculo>();
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string columnas = "v.id, v.numero_economico, v.placa, v.marca, v.modelo, v.anio, v.color, v.numero_serie, v.capacidad_pasajeros, v.tipo_combustible, v.tarjeta_circulacion, v.estado, v.propietario, v.conductor_asignado";

                string sql = $@"
                    SELECT {columnas}
                    FROM vehiculos v
                    WHERE v.estado = 'Disponible'
                      AND v.id NOT IN (
                          SELECT vi.vehiculo_id FROM viajes vi
                          WHERE vi.fecha_programada = @fecha
                            AND vi.estado IN ('Programado', 'En Curso')
                            AND vi.hora_programada BETWEEN @hora - INTERVAL '30 minutes'
                                                       AND @hora + INTERVAL '30 minutes'
                      )
                      AND v.id NOT IN (
                          SELECT vi2.vehiculo_id FROM viajes vi2
                          WHERE vi2.fecha_programada = @fecha
                            AND vi2.es_ruta_larga = TRUE
                            AND vi2.estado IN ('Programado', 'En Curso')
                      )";

                if (!string.IsNullOrEmpty(nombreConductor))
                    sql += " AND v.conductor_asignado ILIKE @conductor";

                sql += " ORDER BY v.numero_economico ASC";

                using (var cmd = new NpgsqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@fecha", fecha.Date);
                    cmd.Parameters.AddWithValue("@hora", hora);
                    if (!string.IsNullOrEmpty(nombreConductor))
                        cmd.Parameters.AddWithValue("@conductor", $"%{nombreConductor}%");

                    using (var lector = cmd.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            lista.Add(new Vehiculo
                            {
                                Id = lector.GetInt32(0),
                                NumeroEconomico = lector.GetString(1),
                                Placa = lector.GetString(2),
                                Marca = lector.GetString(3),
                                Modelo = lector.GetString(4),
                                Anio = lector.GetInt32(5),
                                Color = lector.IsDBNull(6) ? null : lector.GetString(6),
                                NumeroSerie = lector.IsDBNull(7) ? null : lector.GetString(7),
                                CapacidadPasajeros = lector.IsDBNull(8) ? 4 : lector.GetInt32(8),
                                TipoCombustible = lector.IsDBNull(9) ? null : lector.GetString(9),
                                TarjetaCirculacion = lector.IsDBNull(10) ? null : lector.GetString(10),
                                Estado = lector.GetString(11),
                                Propietario = lector.IsDBNull(12) ? null : lector.GetString(12),
                                ConductorAsignado = lector.IsDBNull(13) ? null : lector.GetString(13)
                            });
                        }
                    }
                }
            }
            return lista;
        }
    }
}

