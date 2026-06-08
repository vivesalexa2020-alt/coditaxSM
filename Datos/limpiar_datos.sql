-- ============================================================
-- Limpia todos los datos de la base taxiSMG
-- Mantiene la estructura de tablas y los usuarios admin/operador
-- ============================================================

TRUNCATE TABLE ubicaciones CASCADE;
TRUNCATE TABLE paquetes CASCADE;
TRUNCATE TABLE pasajeros_viaje CASCADE;
TRUNCATE TABLE registro_unidades_turno CASCADE;
TRUNCATE TABLE turnos CASCADE;
TRUNCATE TABLE viajes CASCADE;
TRUNCATE TABLE reservaciones CASCADE;
TRUNCATE TABLE pasajeros CASCADE;
TRUNCATE TABLE rutas_precios CASCADE;
TRUNCATE TABLE taxistas CASCADE;
TRUNCATE TABLE vehiculos CASCADE;

-- Reinicia los contadores auto-incrementales (SERIAL)
ALTER SEQUENCE ubicaciones_id_seq RESTART WITH 1;
ALTER SEQUENCE paquetes_id_seq RESTART WITH 1;
ALTER SEQUENCE pasajeros_viaje_id_seq RESTART WITH 1;
ALTER SEQUENCE registro_unidades_turno_id_seq RESTART WITH 1;
ALTER SEQUENCE turnos_id_seq RESTART WITH 1;
ALTER SEQUENCE viajes_id_seq RESTART WITH 1;
ALTER SEQUENCE reservaciones_id_seq RESTART WITH 1;
ALTER SEQUENCE pasajeros_id_seq RESTART WITH 1;
ALTER SEQUENCE rutas_precios_id_seq RESTART WITH 1;
ALTER SEQUENCE taxistas_id_seq RESTART WITH 1;
ALTER SEQUENCE vehiculos_id_seq RESTART WITH 1;
-- No reiniciamos usuarios_id_seq para mantener admin/operador con sus IDs originales
