using System;
using Npgsql;
using TaxisSMG.Modelos;

namespace TaxisSMG.Datos
{
    public class RepositorioPasajeroViaje
    {
        /// <summary>
        /// Inserta un pasajero asociado a un viaje.
        /// </summary>
        public void Insertar(PasajeroViaje pasajero)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = @"
                    INSERT INTO pasajeros_viaje
                        (viaje_id, nombre_pasajero, es_menor, ruta_destino, precio, observacion)
                    VALUES (@viaje_id, @nombre, @es_menor, @destino, @precio, @obs)";

                using (var cmd = new NpgsqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@viaje_id", pasajero.ViajeId);
                    cmd.Parameters.AddWithValue("@nombre", pasajero.NombrePasajero);
                    cmd.Parameters.AddWithValue("@es_menor", pasajero.EsMenor);
                    cmd.Parameters.AddWithValue("@destino", pasajero.RutaDestino);
                    cmd.Parameters.AddWithValue("@precio", pasajero.Precio);
                    cmd.Parameters.AddWithValue("@obs",
                        string.IsNullOrEmpty(pasajero.Observacion)
                        ? (object)DBNull.Value : pasajero.Observacion);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Elimina todos los pasajeros de un viaje (para re-inserción al editar).
        /// </summary>
        public void EliminarPorViaje(int viajeId)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                string sql = "DELETE FROM pasajeros_viaje WHERE viaje_id = @viaje_id";
                using (var cmd = new NpgsqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@viaje_id", viajeId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
