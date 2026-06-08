using System;
using Npgsql;

namespace TaxisSMG.Datos
{
    public static class ConexionBD
    {
        private static string _cadenaConexion = "Host=localhost;Port=5432;Database=taxiSMG;Username=postgres;Password=postgres";

        public static string CadenaConexion
        {
            get => _cadenaConexion;
            set => _cadenaConexion = value;
        }

        public static NpgsqlConnection ObtenerConexion()
        {
            var conexion = new NpgsqlConnection(_cadenaConexion);
            conexion.Open();
            return conexion;
        }

        public static bool ProbarConexion(out string mensajeError)
        {
            mensajeError = string.Empty;
            try
            {
                using (var conexion = ObtenerConexion())
                {
                    return conexion.State == System.Data.ConnectionState.Open;
                }
            }
            catch (Exception ex)
            {
                mensajeError = ex.Message;
                return false;
            }
        }

        private static bool? _columnasExtendidasVeh = null;
        private static bool? _columnasExtendidasUbi = null;
        private static bool? _columnasExtendidasPas = null;

        public static bool TieneColumnasExtendidas(bool ubicaciones = false)
        {
            if (ubicaciones)
            {
                if (_columnasExtendidasUbi.HasValue)
                    return _columnasExtendidasUbi.Value;

                try
                {
                    using (var conexion = ObtenerConexion())
                    {
                        string sql = @"
                            SELECT COUNT(*) FROM information_schema.columns 
                            WHERE table_name = 'ubicaciones' 
                            AND column_name IN ('telefono', 'fuente')";
                        using (var comando = new NpgsqlCommand(sql, conexion))
                        {
                            long count = (long)(comando.ExecuteScalar() ?? 0L);
                            _columnasExtendidasUbi = count >= 2;
                        }
                    }
                }
                catch
                {
                    _columnasExtendidasUbi = false; // Degradacion suave: asumir columnas NO extendidas
                }
                return _columnasExtendidasUbi.Value;
            }

            if (_columnasExtendidasVeh.HasValue)
                return _columnasExtendidasVeh.Value;

            try
            {
                using (var conexion = ObtenerConexion())
                {
                    string sql = @"
                        SELECT COUNT(*) FROM information_schema.columns 
                        WHERE table_name = 'vehiculos' 
                        AND column_name IN ('color', 'numero_serie', 'capacidad_pasajeros')";
                    using (var comando = new NpgsqlCommand(sql, conexion))
                    {
                        long count = (long)(comando.ExecuteScalar() ?? 0L);
                        _columnasExtendidasVeh = count >= 3;
                    }
                }
            }
            catch
            {
                _columnasExtendidasVeh = false; // Degradacion suave: asumir columnas NO extendidas
            }

            return _columnasExtendidasVeh.Value;
        }

        public static bool TieneColumnasPasajeroExtendidas()
        {
            if (_columnasExtendidasPas.HasValue)
                return _columnasExtendidasPas.Value;

            try
            {
                using (var conexion = ObtenerConexion())
                {
                    string sql = @"
                        SELECT COUNT(*) FROM information_schema.columns 
                        WHERE table_name = 'pasajeros' 
                        AND column_name IN ('destino', 'tiempo_llegada', 'tipo')";
                    using (var comando = new NpgsqlCommand(sql, conexion))
                    {
                        long count = (long)(comando.ExecuteScalar() ?? 0L);
                        _columnasExtendidasPas = count >= 3;
                    }
                }
            }
            catch
            {
                _columnasExtendidasPas = false; // Degradacion suave: asumir columnas NO extendidas
            }

            return _columnasExtendidasPas.Value;
        }


    }
}
