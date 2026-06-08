--
-- PostgreSQL database dump
--

\restrict IF1sb1ddW6BqrfBfqBgKaj11xchHSuwbulPxRM6Q0HO89wUs6rCdTgaasb72jM3

-- Dumped from database version 18.1
-- Dumped by pg_dump version 18.1

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- Name: paquetes; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.paquetes (
    id integer NOT NULL,
    remitente character varying(150) NOT NULL,
    destinatario character varying(150) NOT NULL,
    telefono_destinatario character varying(20),
    direccion_origen character varying(200),
    direccion_destino character varying(200),
    descripcion text,
    peso numeric(10,2) DEFAULT 0,
    precio numeric(10,2) DEFAULT 0 NOT NULL,
    fecha_envio date DEFAULT CURRENT_DATE NOT NULL,
    estado character varying(30) DEFAULT 'Pendiente'::character varying NOT NULL,
    taxista_id integer,
    vehiculo_id integer
);


--
-- Name: paquetes_id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public.paquetes_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: paquetes_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public.paquetes_id_seq OWNED BY public.paquetes.id;


--
-- Name: pasajeros; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.pasajeros (
    id integer NOT NULL,
    nombre character varying(100) NOT NULL,
    apellidos character varying(150) DEFAULT ''::character varying NOT NULL,
    telefono character varying(20) NOT NULL,
    edad integer NOT NULL,
    genero character varying(20) NOT NULL,
    destino character varying(200),
    tiempo_llegada time without time zone,
    tipo character varying(20),
    direccion_origen character varying(200),
    hora_solicitud time without time zone,
    punto_recogida character varying(200),
    hora_reservada time without time zone,
    lugares_reservados integer DEFAULT 1,
    fecha_registro timestamp without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    CONSTRAINT pasajeros_edad_check CHECK ((edad >= 0)),
    CONSTRAINT pasajeros_tipo_check CHECK (((tipo)::text = ANY ((ARRAY['Presencial'::character varying, 'Reservada'::character varying])::text[])))
);


--
-- Name: pasajeros_id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public.pasajeros_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: pasajeros_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public.pasajeros_id_seq OWNED BY public.pasajeros.id;


--
-- Name: pasajeros_viaje; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.pasajeros_viaje (
    id integer NOT NULL,
    viaje_id integer NOT NULL,
    nombre_pasajero character varying(100) NOT NULL,
    es_menor boolean DEFAULT false NOT NULL,
    ruta_destino character varying(150) NOT NULL,
    precio numeric(10,2) DEFAULT 0 NOT NULL,
    observacion text,
    CONSTRAINT pasajeros_viaje_precio_check CHECK ((precio >= (0)::numeric))
);


--
-- Name: pasajeros_viaje_id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public.pasajeros_viaje_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: pasajeros_viaje_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public.pasajeros_viaje_id_seq OWNED BY public.pasajeros_viaje.id;


--
-- Name: registro_unidades_turno; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.registro_unidades_turno (
    id integer NOT NULL,
    turno_id integer NOT NULL,
    vehiculo_id integer NOT NULL,
    hora_entrada time without time zone NOT NULL,
    hora_salida time without time zone,
    observaciones text
);


--
-- Name: registro_unidades_turno_id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public.registro_unidades_turno_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: registro_unidades_turno_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public.registro_unidades_turno_id_seq OWNED BY public.registro_unidades_turno.id;


--
-- Name: rutas_precios; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.rutas_precios (
    id integer NOT NULL,
    origen character varying(150) DEFAULT ''::character varying NOT NULL,
    destino character varying(150) DEFAULT ''::character varying NOT NULL,
    nombre_ruta character varying(100) NOT NULL,
    precio numeric(10,2) NOT NULL,
    estado character varying(20) DEFAULT 'Activo'::character varying NOT NULL,
    CONSTRAINT rutas_precios_precio_check CHECK ((precio >= (0)::numeric))
);


--
-- Name: rutas_precios_id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public.rutas_precios_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: rutas_precios_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public.rutas_precios_id_seq OWNED BY public.rutas_precios.id;


--
-- Name: taxistas; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.taxistas (
    id integer NOT NULL,
    nombre character varying(100) NOT NULL,
    apellidos character varying(150) DEFAULT ''::character varying NOT NULL,
    licencia character varying(50) NOT NULL,
    telefono character varying(20) NOT NULL,
    direccion character varying(200),
    fecha_nacimiento date,
    numero_emergencia character varying(20),
    fecha_vencimiento_licencia date,
    rfc character varying(100),
    foto text,
    activo boolean DEFAULT true NOT NULL
);


--
-- Name: taxistas_id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public.taxistas_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: taxistas_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public.taxistas_id_seq OWNED BY public.taxistas.id;


--
-- Name: turnos; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.turnos (
    id integer NOT NULL,
    operador_id integer NOT NULL,
    fecha_inicio timestamp without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    fecha_fin timestamp without time zone,
    activo boolean DEFAULT true NOT NULL
);


--
-- Name: turnos_id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public.turnos_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: turnos_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public.turnos_id_seq OWNED BY public.turnos.id;


--
-- Name: usuarios; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.usuarios (
    id integer NOT NULL,
    usuario character varying(50) NOT NULL,
    contrasena_hash character varying(64) NOT NULL,
    nombre_completo character varying(100) NOT NULL,
    rol character varying(50) NOT NULL,
    estado character varying(20) DEFAULT 'Activo'::character varying,
    CONSTRAINT usuarios_estado_check CHECK (((estado)::text = ANY ((ARRAY['Activo'::character varying, 'Bloqueado'::character varying])::text[]))),
    CONSTRAINT usuarios_rol_check CHECK (((rol)::text = ANY ((ARRAY['Administrador'::character varying, 'Operador'::character varying])::text[])))
);


--
-- Name: usuarios_id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public.usuarios_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: usuarios_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public.usuarios_id_seq OWNED BY public.usuarios.id;


--
-- Name: vehiculos; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.vehiculos (
    id integer NOT NULL,
    numero_economico character varying(30) DEFAULT ''::character varying NOT NULL,
    placa character varying(20) NOT NULL,
    marca character varying(50) NOT NULL,
    modelo character varying(50) NOT NULL,
    anio integer NOT NULL,
    color character varying(30),
    numero_serie character varying(50),
    capacidad_pasajeros integer DEFAULT 4 NOT NULL,
    tipo_combustible character varying(30) DEFAULT 'Gasolina'::character varying,
    tarjeta_circulacion character varying(100),
    estado character varying(30) DEFAULT 'Disponible'::character varying NOT NULL,
    propietario character varying(150),
    conductor_asignado character varying(150),
    CONSTRAINT vehiculos_capacidad_pasajeros_check CHECK ((capacidad_pasajeros >= 1))
);


--
-- Name: vehiculos_id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public.vehiculos_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: vehiculos_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public.vehiculos_id_seq OWNED BY public.vehiculos.id;


--
-- Name: viajes; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.viajes (
    id integer NOT NULL,
    folio character varying(20) NOT NULL,
    fecha_creacion timestamp without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    fecha_programada date NOT NULL,
    hora_programada time without time zone NOT NULL,
    taxista_id integer NOT NULL,
    vehiculo_id integer NOT NULL,
    ruta_destino_final character varying(150) NOT NULL,
    tarifa numeric(10,2) DEFAULT 0 NOT NULL,
    observaciones_generales text,
    estado character varying(20) DEFAULT 'Programado'::character varying NOT NULL,
    operador_id integer,
    hora_salida time without time zone,
    hora_llegada time without time zone,
    CONSTRAINT viajes_estado_check CHECK (((estado)::text = ANY ((ARRAY['Programado'::character varying, 'En Curso'::character varying, 'Completado'::character varying, 'Cancelado'::character varying])::text[]))),
    CONSTRAINT viajes_tarifa_check CHECK ((tarifa >= (0)::numeric))
);


--
-- Name: viajes_id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public.viajes_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: viajes_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public.viajes_id_seq OWNED BY public.viajes.id;


--
-- Name: paquetes id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.paquetes ALTER COLUMN id SET DEFAULT nextval('public.paquetes_id_seq'::regclass);


--
-- Name: pasajeros id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.pasajeros ALTER COLUMN id SET DEFAULT nextval('public.pasajeros_id_seq'::regclass);


--
-- Name: pasajeros_viaje id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.pasajeros_viaje ALTER COLUMN id SET DEFAULT nextval('public.pasajeros_viaje_id_seq'::regclass);


--
-- Name: registro_unidades_turno id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.registro_unidades_turno ALTER COLUMN id SET DEFAULT nextval('public.registro_unidades_turno_id_seq'::regclass);


--
-- Name: rutas_precios id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.rutas_precios ALTER COLUMN id SET DEFAULT nextval('public.rutas_precios_id_seq'::regclass);


--
-- Name: taxistas id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.taxistas ALTER COLUMN id SET DEFAULT nextval('public.taxistas_id_seq'::regclass);


--
-- Name: turnos id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.turnos ALTER COLUMN id SET DEFAULT nextval('public.turnos_id_seq'::regclass);


--
-- Name: usuarios id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.usuarios ALTER COLUMN id SET DEFAULT nextval('public.usuarios_id_seq'::regclass);


--
-- Name: vehiculos id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.vehiculos ALTER COLUMN id SET DEFAULT nextval('public.vehiculos_id_seq'::regclass);


--
-- Name: viajes id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.viajes ALTER COLUMN id SET DEFAULT nextval('public.viajes_id_seq'::regclass);


--
-- Data for Name: paquetes; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public.paquetes VALUES (2, 'Juan P├®rez', 'Luisa G├│mez', '5544445555', 'san miguel el grande', 'tlaxiaco', 'Documentos', 0.50, 80.00, '2026-06-07', 'Pendiente', 1, 1);
INSERT INTO public.paquetes VALUES (3, 'Laura R├¡os', 'Roberto Vega', '5555556666', 'san miguel el grande', 'palo de letra', 'quesos', 1.00, 80.00, '2026-06-08', 'Pendiente', 3, 3);
INSERT INTO public.paquetes VALUES (1, 'Sof├¡a L├│pez', 'Miguel Soto', '5533334444', 'san miguel el grande', 'tlaxiaco', 'Ropa', 2.00, 100.00, '2026-06-07', 'En tr├ínsito', 2, 4);


--
-- Data for Name: pasajeros; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public.pasajeros VALUES (2, 'Carlos', 'Mart├¡nez Ruiz', '5523456789', 45, 'Masculino', 'Tlaxiaco', '23:20:03.815042', 'Presencial', 'Iturbide', '09:15:00', NULL, NULL, 1, '2026-06-07 22:36:28.178783');
INSERT INTO public.pasajeros VALUES (1, 'Mar├¡a', 'Garc├¡a L├│pez', '5512345678', 30, 'Femenino', 'Tlaxiaco', '23:19:47.276992', 'Presencial', 'San Miguel el Grande', '08:30:00', NULL, NULL, 1, '2026-06-07 22:36:28.178783');
INSERT INTO public.pasajeros VALUES (4, 'Pedro', 'S├ínchez D├¡az', '5545678901', 35, 'Masculino', 'Tlaxiaco', '23:22:17.197636', 'Presencial', 'San Miguel el Grande', '10:00:00', NULL, NULL, 1, '2026-06-07 22:36:28.178783');
INSERT INTO public.pasajeros VALUES (3, 'Ana', 'Hern├índez Cruz', '5534567890', 28, 'Femenino', 'Tlaxiaco', '12:19:47.276', 'Reservada', 'Iturbide', NULL, 'Iturbide', '11:00:00', 1, '2026-06-07 22:36:28.178783');


--
-- Data for Name: pasajeros_viaje; Type: TABLE DATA; Schema: public; Owner: -
--



--
-- Data for Name: registro_unidades_turno; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public.registro_unidades_turno VALUES (1, 1, 2, '22:22:10', NULL, 'Unidad lista');
INSERT INTO public.registro_unidades_turno VALUES (2, 2, 3, '22:22:14', NULL, 'En revisi├│n previa');
INSERT INTO public.registro_unidades_turno VALUES (3, 3, 4, '22:22:23', NULL, 'Disponible para servicio');
INSERT INTO public.registro_unidades_turno VALUES (4, 4, 1, '06:30:00', NULL, 'Turno matutino');


--
-- Data for Name: rutas_precios; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public.rutas_precios VALUES (4, 'san miguel el grande', 'Oaxaca de Juarez', 'san miguel el grande  ->  Oaxaca de Juarez', 270.00, 'Activo');
INSERT INTO public.rutas_precios VALUES (3, 'San miguel el grande', 'Tlaxiaco', 'San miguel el grande  ->  Tlaxiaco', 100.00, 'Activo');
INSERT INTO public.rutas_precios VALUES (1, 'Guadalupe Victoria', 'Tlaxiaco', 'Guadalupe Victoria  ->  Tlaxiaco', 80.00, 'Activo');
INSERT INTO public.rutas_precios VALUES (2, 'Iturbide', 'Tlaxiaco', 'Iturbide  ->  Tlaxiaco', 120.00, 'Activo');


--
-- Data for Name: taxistas; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public.taxistas VALUES (4, 'Fernando', 'Morales D├¡az', 'LIC005', '5544455566', 'san miguel el grande', '1992-02-02', '5545673333', '2027-09-30', 'FEMD920202JKL', NULL, true);
INSERT INTO public.taxistas VALUES (2, 'Miguel', 'Hern├índez Soto', 'LIC003', '5522233344', 'san miguel el grande', '1990-09-09', '5523451111', '2027-03-10', 'MIHS900909DEF', NULL, true);
INSERT INTO public.taxistas VALUES (3, 'Ra├║l', 'Castillo Vega', 'LIC004', '5533344455', 'san miguel el grande', '1988-08-08', '5534562222', '2028-01-15', 'RACV880808GHI', NULL, true);
INSERT INTO public.taxistas VALUES (1, 'Jos├®', 'L├│pez Ram├¡rez', 'LIC002', '5511122233', 'san miguel el grande', '1985-05-05', '5512340000', '2026-12-20', 'JOLR850505ABC', NULL, true);


--
-- Data for Name: turnos; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public.turnos VALUES (1, 2, '2026-06-07 17:04:07', NULL, false);
INSERT INTO public.turnos VALUES (2, 2, '2026-06-07 22:21:49', NULL, false);
INSERT INTO public.turnos VALUES (3, 1, '2026-06-07 22:21:57', NULL, false);
INSERT INTO public.turnos VALUES (4, 2, '2026-06-08 06:00:00', NULL, true);


--
-- Data for Name: usuarios; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public.usuarios VALUES (1, 'admin', '8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', 'Administrador del Sistema', 'Administrador', 'Activo');
INSERT INTO public.usuarios VALUES (2, 'operador', '8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', 'Operador de Turno', 'Operador', 'Activo');


--
-- Data for Name: vehiculos; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public.vehiculos VALUES (1, 'TX002', 'XYZ111', 'Toyota', 'Corolla', 2021, 'Rojo', 'WBAAC3107KE123456', 4, 'Gasolina', NULL, 'Disponible', 'pepe pica papas', 'Ra├║l Castillo Vega');
INSERT INTO public.vehiculos VALUES (2, 'TX003', 'LMN222', 'Chevrolet', 'Aveo', 2020, 'rojo', 'JTDKN3DU4F0123456', 4, 'Gasolina', NULL, 'Disponible', 'Maclovio Vaca Arg├╝ello', 'Miguel Hern├índez Soto');
INSERT INTO public.vehiculos VALUES (3, 'TX004', 'QWE333', 'Kia', 'Rio', 2023, 'rojo', '3VW2B7AJ1HM123456', 4, 'Gasolina', NULL, 'Disponible', 'Sebastian Sanchez Aparicio', 'Jos├® L├│pez Ram├¡rez');
INSERT INTO public.vehiculos VALUES (4, 'TX005', 'RTY444', 'Nissan', 'Sentra', 2022, 'rojo', '1GCK9EC3H1234567', 4, 'Gasolina', NULL, 'Disponible', 'Alfonso Reyes Santiago', 'Fernando Morales D├¡az');


--
-- Data for Name: viajes; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public.viajes VALUES (8, 'VJ-20260607-001', '2026-06-07 23:50:26.474771', '2026-06-07', '08:00:00', 4, 4, 'san miguel el grande  ->  Oaxaca de Juarez', 270.00, 'ninguno', 'Programado', NULL, '17:30:02.095', '21:30:02.11');
INSERT INTO public.viajes VALUES (9, 'VJ-20260607-002', '2026-06-07 23:51:20.1521', '2026-06-07', '08:00:00', 1, 3, 'san miguel el grande  ->  Oaxaca de Juarez', 270.00, NULL, 'Programado', NULL, NULL, NULL);
INSERT INTO public.viajes VALUES (10, 'VJ-20260608-001', '2026-06-08 00:05:45.489269', '2026-06-08', '08:00:00', 4, 1, 'san miguel el grande  ->  Oaxaca de Juarez', 270.00, 'ninguno', 'Programado', NULL, '08:05:14.643', '09:05:14.643');
INSERT INTO public.viajes VALUES (11, 'VJ-20260608-002', '2026-06-08 00:06:38.641703', '2026-06-08', '08:30:00', 1, 3, 'San miguel el grande  ->  Tlaxiaco', 100.00, 'ninguno', 'Programado', NULL, '09:05:14.643', '10:05:14.643');
INSERT INTO public.viajes VALUES (12, 'VJ-20260608-003', '2026-06-08 00:07:16.553414', '2026-06-08', '09:00:00', 2, 2, 'Iturbide  ->  Tlaxiaco', 120.00, NULL, 'Programado', NULL, '10:05:14.643', '11:05:14.643');
INSERT INTO public.viajes VALUES (13, 'VJ-20260608-004', '2026-06-08 00:07:48.344827', '2026-06-08', '08:00:00', 3, 4, 'Guadalupe Victoria  ->  Tlaxiaco', 80.00, 'ninguno', 'Programado', NULL, '12:05:14.643', '01:05:14.643');


--
-- Name: paquetes_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.paquetes_id_seq', 9, true);


--
-- Name: pasajeros_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.pasajeros_id_seq', 4, true);


--
-- Name: pasajeros_viaje_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.pasajeros_viaje_id_seq', 4, true);


--
-- Name: registro_unidades_turno_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.registro_unidades_turno_id_seq', 4, true);


--
-- Name: rutas_precios_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.rutas_precios_id_seq', 4, true);


--
-- Name: taxistas_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.taxistas_id_seq', 4, true);


--
-- Name: turnos_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.turnos_id_seq', 4, true);


--
-- Name: usuarios_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.usuarios_id_seq', 4, true);


--
-- Name: vehiculos_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.vehiculos_id_seq', 4, true);


--
-- Name: viajes_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.viajes_id_seq', 13, true);


--
-- Name: paquetes paquetes_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.paquetes
    ADD CONSTRAINT paquetes_pkey PRIMARY KEY (id);


--
-- Name: pasajeros pasajeros_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.pasajeros
    ADD CONSTRAINT pasajeros_pkey PRIMARY KEY (id);


--
-- Name: pasajeros_viaje pasajeros_viaje_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.pasajeros_viaje
    ADD CONSTRAINT pasajeros_viaje_pkey PRIMARY KEY (id);


--
-- Name: registro_unidades_turno registro_unidades_turno_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.registro_unidades_turno
    ADD CONSTRAINT registro_unidades_turno_pkey PRIMARY KEY (id);


--
-- Name: rutas_precios rutas_precios_nombre_ruta_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.rutas_precios
    ADD CONSTRAINT rutas_precios_nombre_ruta_key UNIQUE (nombre_ruta);


--
-- Name: rutas_precios rutas_precios_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.rutas_precios
    ADD CONSTRAINT rutas_precios_pkey PRIMARY KEY (id);


--
-- Name: taxistas taxistas_licencia_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.taxistas
    ADD CONSTRAINT taxistas_licencia_key UNIQUE (licencia);


--
-- Name: taxistas taxistas_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.taxistas
    ADD CONSTRAINT taxistas_pkey PRIMARY KEY (id);


--
-- Name: turnos turnos_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.turnos
    ADD CONSTRAINT turnos_pkey PRIMARY KEY (id);


--
-- Name: usuarios usuarios_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.usuarios
    ADD CONSTRAINT usuarios_pkey PRIMARY KEY (id);


--
-- Name: usuarios usuarios_usuario_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.usuarios
    ADD CONSTRAINT usuarios_usuario_key UNIQUE (usuario);


--
-- Name: vehiculos vehiculos_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.vehiculos
    ADD CONSTRAINT vehiculos_pkey PRIMARY KEY (id);


--
-- Name: vehiculos vehiculos_placa_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.vehiculos
    ADD CONSTRAINT vehiculos_placa_key UNIQUE (placa);


--
-- Name: viajes viajes_folio_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.viajes
    ADD CONSTRAINT viajes_folio_key UNIQUE (folio);


--
-- Name: viajes viajes_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.viajes
    ADD CONSTRAINT viajes_pkey PRIMARY KEY (id);


--
-- Name: idx_viajes_estado; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_viajes_estado ON public.viajes USING btree (estado);


--
-- Name: idx_viajes_fecha; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_viajes_fecha ON public.viajes USING btree (fecha_programada);


--
-- Name: paquetes paquetes_taxista_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.paquetes
    ADD CONSTRAINT paquetes_taxista_id_fkey FOREIGN KEY (taxista_id) REFERENCES public.taxistas(id);


--
-- Name: paquetes paquetes_vehiculo_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.paquetes
    ADD CONSTRAINT paquetes_vehiculo_id_fkey FOREIGN KEY (vehiculo_id) REFERENCES public.vehiculos(id);


--
-- Name: pasajeros_viaje pasajeros_viaje_viaje_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.pasajeros_viaje
    ADD CONSTRAINT pasajeros_viaje_viaje_id_fkey FOREIGN KEY (viaje_id) REFERENCES public.viajes(id) ON DELETE CASCADE;


--
-- Name: registro_unidades_turno registro_unidades_turno_turno_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.registro_unidades_turno
    ADD CONSTRAINT registro_unidades_turno_turno_id_fkey FOREIGN KEY (turno_id) REFERENCES public.turnos(id) ON DELETE CASCADE;


--
-- Name: registro_unidades_turno registro_unidades_turno_vehiculo_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.registro_unidades_turno
    ADD CONSTRAINT registro_unidades_turno_vehiculo_id_fkey FOREIGN KEY (vehiculo_id) REFERENCES public.vehiculos(id) ON DELETE RESTRICT;


--
-- Name: turnos turnos_operador_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.turnos
    ADD CONSTRAINT turnos_operador_id_fkey FOREIGN KEY (operador_id) REFERENCES public.usuarios(id) ON DELETE RESTRICT;


--
-- Name: viajes viajes_operador_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.viajes
    ADD CONSTRAINT viajes_operador_id_fkey FOREIGN KEY (operador_id) REFERENCES public.usuarios(id);


--
-- Name: viajes viajes_taxista_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.viajes
    ADD CONSTRAINT viajes_taxista_id_fkey FOREIGN KEY (taxista_id) REFERENCES public.taxistas(id) ON DELETE RESTRICT;


--
-- Name: viajes viajes_vehiculo_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.viajes
    ADD CONSTRAINT viajes_vehiculo_id_fkey FOREIGN KEY (vehiculo_id) REFERENCES public.vehiculos(id) ON DELETE RESTRICT;


--
-- PostgreSQL database dump complete
--

\unrestrict IF1sb1ddW6BqrfBfqBgKaj11xchHSuwbulPxRM6Q0HO89wUs6rCdTgaasb72jM3

