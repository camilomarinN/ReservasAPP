USE ReservasDB;
GO

INSERT INTO Roles (Nombre) VALUES ('Admin');
INSERT INTO Roles (Nombre) VALUES ('Usuario');

INSERT INTO Temporadas (Nombre, FechaInicio, FechaFin, EsTemporadaAlta)
VALUES
('Temporada Alta Inicio Año', '2026-01-01', '2026-01-15', 1),
('Temporada Baja', '2026-01-16', '2026-11-30', 0),
('Temporada Alta Fin Año', '2026-12-01', '2026-12-31', 1);

INSERT INTO TiposTarifa (Nombre, Descripcion)
VALUES
('Alojamiento 1 Habitación', 'Tarifa base por noche para alojamientos de una habitación'),
('Alojamiento 2 Habitaciones', 'Tarifa base por noche para alojamientos de dos o más habitaciones'),
('Apartamento', 'Tarifa base por noche para apartamento'),
('Habitación Apartamento', 'Tarifa por noche para habitación en apartamento'),
('Servicio Adicional', 'Servicios adicionales como lavandería');

INSERT INTO EstadosReserva (Nombre)
VALUES
('Pendiente'),
('Confirmada'),
('Cancelada');

INSERT INTO Sedes (Nombre, Ciudad, Tipo, CapacidadTotal, Direccion, Descripcion, Servicios)
VALUES
('Villeta', 'Villeta', 'Sede Recreativa', 32, NULL, 'Sede recreativa ubicada en Villeta, Cundinamarca.', 'Zonas verdes, sala de estar, televisión, juegos, piscina y alojamientos.'),
('El Placer', 'Fusagasugá', 'Sede Recreativa', 34, NULL, 'Sede recreativa ubicada en Fusagasugá.', 'Alojamientos y bloque de cabañas con cocineta, nevera, terraza y televisión.'),
('Gonzalo Morante', 'Chinchiná', 'Sede Recreativa', 30, NULL, 'Sede recreativa ubicada en Chinchiná.', 'Alojamientos y cabañas con cocineta, baño, sala comedor y televisión.'),
('Tablones', 'Palmira', 'Sede Recreativa', 24, NULL, 'Sede recreativa ubicada en Palmira.', 'Alojamientos con baño, cocineta, comedor, nevera y televisión.'),
('Manguruma', 'Santa Fe de Antioquia', 'Sede Recreativa', 46, NULL, 'Sede recreativa ubicada en Santa Fe de Antioquia.', 'Alojamientos, bloque nuevo, cocina, terraza, nevera y televisión.'),
('Federman', 'Bogotá', 'Sede Recreativa', 4, NULL, 'Sede recreativa ubicada en Bogotá.', 'Zona húmeda, gimnasio, billar, juegos de mesa, cafetería y habitaciones.'),
('Suramericana', 'Medellín', 'Apartamento', 9, NULL, 'Apartamento ubicado en Medellín.', 'Habitaciones en edificio Suramericana.'),
('El Rodadero', 'Santa Marta', 'Apartamento', 20, NULL, 'Apartamentos ubicados en El Rodadero, Santa Marta.', 'Apartamentos con sala comedor, cocina, baños y parqueadero.');

DECLARE @Villeta INT = (SELECT Id FROM Sedes WHERE Nombre = 'Villeta');
DECLARE @ElPlacer INT = (SELECT Id FROM Sedes WHERE Nombre = 'El Placer');
DECLARE @Gonzalo INT = (SELECT Id FROM Sedes WHERE Nombre = 'Gonzalo Morante');
DECLARE @Tablones INT = (SELECT Id FROM Sedes WHERE Nombre = 'Tablones');
DECLARE @Manguruma INT = (SELECT Id FROM Sedes WHERE Nombre = 'Manguruma');
DECLARE @Federman INT = (SELECT Id FROM Sedes WHERE Nombre = 'Federman');
DECLARE @Suramericana INT = (SELECT Id FROM Sedes WHERE Nombre = 'Suramericana');
DECLARE @Rodadero INT = (SELECT Id FROM Sedes WHERE Nombre = 'El Rodadero');

INSERT INTO Alojamientos (SedeId, Nombre, TipoAlojamiento, CapacidadMaxima, CantidadHabitaciones, CantidadBanos, TieneBano, TieneNevera, TieneTelevisor, TieneTerraza, Descripcion)
VALUES
(@Villeta, 'Habitación 1', 'Habitación', 4, 1, 1, 1, 1, 1, 1, 'Cama doble, camarote, baño, nevera, televisor y terraza cubierta.'),
(@Villeta, 'Habitación 2', 'Habitación', 4, 1, 1, 1, 1, 1, 1, 'Cama doble, camarote, baño, nevera, televisor y terraza cubierta.'),
(@Villeta, 'Habitación 3', 'Habitación', 4, 1, 1, 1, 1, 1, 1, 'Cama doble, camarote, baño, nevera, televisor y terraza cubierta.'),
(@Villeta, 'Habitación 4', 'Habitación', 4, 1, 1, 1, 1, 1, 1, 'Cama doble, camarote, baño, nevera, televisor y terraza cubierta.'),
(@Villeta, 'Habitación 5', 'Habitación', 4, 1, 1, 1, 1, 1, 1, 'Cama doble, camarote, baño, nevera, televisor y terraza cubierta.'),
(@Villeta, 'Habitación 6', 'Habitación', 4, 1, 1, 1, 1, 1, 1, 'Cama doble, camarote, baño, nevera, televisor y terraza cubierta.'),
(@Villeta, 'Habitación 7', 'Habitación', 4, 1, 1, 1, 1, 1, 1, 'Cama doble, camarote, baño, nevera, televisor y terraza cubierta.'),
(@Villeta, 'Habitación 8', 'Habitación', 4, 1, 1, 1, 1, 1, 1, 'Cama doble, camarote, baño, nevera, televisor y terraza cubierta.'),
(@ElPlacer, 'Alojamiento 1', 'Alojamiento', 4, 2, 1, 1, 0, 1, 0, 'Dos habitaciones, baño y televisor.'),
(@ElPlacer, 'Alojamiento 2', 'Alojamiento', 6, 2, 1, 1, 0, 1, 0, 'Dos habitaciones, baño y televisor.'),
(@ElPlacer, 'Alojamiento 3', 'Alojamiento', 4, 1, 1, 1, 0, 1, 0, 'Una habitación con cama doble y dos camas sencillas.'),
(@ElPlacer, 'Alojamiento 4', 'Alojamiento', 4, 2, 1, 1, 0, 1, 0, 'Dos habitaciones, baño y televisor.'),
(@ElPlacer, 'Cabaña 5', 'Cabaña', 4, 1, 1, 1, 1, 1, 1, 'Sala de estar, sofá cama, cocineta, nevera y terraza comedor.'),
(@ElPlacer, 'Cabaña 6', 'Cabaña', 4, 1, 1, 1, 1, 1, 1, 'Sala de estar, sofá cama, cocineta, nevera y terraza comedor.'),
(@ElPlacer, 'Cabaña 7', 'Cabaña', 4, 1, 1, 1, 1, 1, 1, 'Sala de estar, sofá cama, cocineta, nevera y terraza comedor.'),
(@ElPlacer, 'Cabaña 8', 'Cabaña', 4, 1, 1, 1, 1, 1, 1, 'Sala de estar, sofá cama, cocineta, nevera y terraza comedor.'),
(@Gonzalo, 'Alojamiento 1', 'Alojamiento', 7, 2, 1, 1, 0, 1, 0, 'Cocineta, baño, televisor y dos habitaciones.'),
(@Gonzalo, 'Alojamiento 2', 'Alojamiento', 7, 2, 1, 1, 0, 1, 0, 'Cocineta, baño, televisor y dos habitaciones.'),
(@Gonzalo, 'Alojamiento 3 Tipo A', 'Cabaña', 6, 2, 2, 1, 0, 1, 0, 'Cocineta, dos baños, sala comedor, televisor y dos habitaciones.'),
(@Gonzalo, 'Alojamiento 4', 'Alojamiento', 3, 1, 1, 1, 0, 1, 0, 'Cocineta, baño, televisor y una habitación.'),
(@Gonzalo, 'Alojamiento 5 Tipo B', 'Cabaña', 3, 1, 1, 1, 0, 1, 0, 'Cocineta, baño, sala con sofá, televisor y una habitación.'),
(@Gonzalo, 'Alojamiento 6 Tipo B', 'Cabaña', 3, 1, 1, 1, 0, 1, 0, 'Cocineta, baño, sala con sofá, televisor y una habitación.'),
(@Tablones, 'Alojamiento 1', 'Alojamiento', 4, 1, 1, 1, 1, 1, 0, 'Habitación con cama doble y camarote, baño, cocineta, nevera y comedor.'),
(@Tablones, 'Alojamiento 2', 'Alojamiento', 4, 1, 1, 1, 1, 1, 0, 'Habitación con cama doble y camarote, baño, cocineta, nevera y comedor.'),
(@Tablones, 'Alojamiento 3', 'Alojamiento', 8, 2, 1, 1, 1, 1, 0, 'Dos habitaciones, sala de estar, baño y cocineta.'),
(@Tablones, 'Alojamiento 4', 'Alojamiento', 8, 2, 1, 1, 1, 1, 0, 'Dos habitaciones, sala de estar, baño y cocineta.'),
(@Manguruma, 'Alojamiento 1', 'Alojamiento', 4, 1, 1, 1, 0, 1, 1, 'Cama doble, camarote, baño, terraza y televisor.'),
(@Manguruma, 'Alojamiento 2', 'Alojamiento', 5, 1, 1, 1, 0, 1, 1, 'Cama doble, camarote, sofá cama, baño, terraza y televisor.'),
(@Manguruma, 'Alojamiento 3', 'Alojamiento', 5, 1, 1, 1, 0, 1, 1, 'Cama doble, camarote, sofá cama, baño, terraza y televisor.'),
(@Manguruma, 'Bloque Nuevo 4', 'Cabaña', 4, 1, 1, 1, 1, 1, 1, 'Habitación con dos camas gemelas, camarote, baño, cocina, nevera y terraza comedor.'),
(@Manguruma, 'Bloque Nuevo 5', 'Cabaña', 4, 1, 1, 1, 1, 1, 1, 'Habitación con dos camas gemelas, camarote, baño, cocina, nevera y terraza comedor.'),
(@Manguruma, 'Bloque Nuevo 6', 'Cabaña', 4, 1, 1, 1, 1, 1, 1, 'Habitación con dos camas gemelas, camarote, baño, cocina, nevera y terraza comedor.'),
(@Manguruma, 'Bloque Nuevo 7', 'Cabaña', 4, 1, 1, 1, 1, 1, 1, 'Habitación con dos camas gemelas, camarote, baño, cocina, nevera y terraza comedor.'),
(@Manguruma, 'Bloque Nuevo 8', 'Cabaña', 4, 1, 1, 1, 1, 1, 1, 'Habitación con dos camas gemelas, camarote, baño, cocina, nevera y terraza comedor.'),
(@Manguruma, 'Bloque Nuevo 9', 'Cabaña', 4, 1, 1, 1, 1, 1, 1, 'Habitación con dos camas gemelas, camarote, baño, cocina, nevera y terraza comedor.'),
(@Manguruma, 'Bloque Nuevo 10', 'Cabaña', 4, 1, 1, 1, 1, 1, 1, 'Habitación con dos camas gemelas, camarote, baño, cocina, nevera y terraza comedor.'),
(@Manguruma, 'Bloque Nuevo 11', 'Cabaña', 4, 1, 1, 1, 1, 1, 1, 'Habitación con dos camas gemelas, camarote, baño, cocina, nevera y terraza comedor.'),
(@Federman, 'Habitación 1', 'Habitación', 1, 1, 1, 1, 0, 0, 0, 'Habitación para alojamiento de asociados.'),
(@Federman, 'Habitación 2', 'Habitación', 1, 1, 1, 1, 0, 0, 0, 'Habitación para alojamiento de asociados.'),
(@Federman, 'Habitación 3', 'Habitación', 1, 1, 1, 1, 0, 0, 0, 'Habitación para alojamiento de asociados.'),
(@Federman, 'Habitación 4', 'Habitación', 1, 1, 1, 1, 0, 0, 0, 'Habitación para alojamiento de asociados.'),
(@Suramericana, 'Habitación 1', 'Habitación Apartamento', 2, 1, 1, 1, 0, 0, 0, 'Dos camas sencillas y baño privado.'),
(@Suramericana, 'Habitación 2', 'Habitación Apartamento', 2, 1, 0, 0, 0, 0, 0, 'Dos camas sencillas.'),
(@Suramericana, 'Habitación 3', 'Habitación Apartamento', 2, 1, 0, 0, 0, 0, 0, 'Dos camas sencillas.'),
(@Suramericana, 'Habitación 4', 'Habitación Apartamento', 2, 1, 0, 0, 0, 0, 0, 'Dos camas sencillas.'),
(@Suramericana, 'Habitación 5', 'Habitación Apartamento', 1, 1, 1, 1, 0, 0, 0, 'Una cama sencilla y baño privado.'),
(@Rodadero, 'Apartamento 202', 'Apartamento', 8, 3, 2, 1, 1, 0, 0, 'Sala comedor, cocina, dos baños, tres habitaciones y parqueadero.'),
(@Rodadero, 'Apartamento 301', 'Apartamento', 6, 2, 1, 1, 1, 0, 0, 'Sala comedor, cocina, un baño, dos habitaciones y parqueadero.'),
(@Rodadero, 'Apartamento 401', 'Apartamento', 6, 2, 1, 1, 1, 0, 0, 'Sala comedor, cocina, un baño, dos habitaciones y parqueadero.');

DECLARE @TipoUna INT = (SELECT Id FROM TiposTarifa WHERE Nombre = 'Alojamiento 1 Habitación');
DECLARE @TipoDos INT = (SELECT Id FROM TiposTarifa WHERE Nombre = 'Alojamiento 2 Habitaciones');
DECLARE @TipoApto INT = (SELECT Id FROM TiposTarifa WHERE Nombre = 'Apartamento');
DECLARE @TipoHabApto INT = (SELECT Id FROM TiposTarifa WHERE Nombre = 'Habitación Apartamento');
DECLARE @TipoServicio INT = (SELECT Id FROM TiposTarifa WHERE Nombre = 'Servicio Adicional');

INSERT INTO Tarifas (SedeId, AlojamientoId, TemporadaId, TipoTarifaId, CantidadPersonasMin, CantidadPersonasMax, Precio, PrecioPersonaAdicional, EsTarifaEspecial)
SELECT SedeId, Id, NULL,
       CASE WHEN CantidadHabitaciones >= 2 THEN @TipoDos ELSE @TipoUna END,
       1, 4,
       CASE WHEN CantidadHabitaciones >= 2 THEN 90000 ELSE 70000 END,
       16000,
       0
FROM Alojamientos
WHERE SedeId IN (@Villeta, @ElPlacer, @Gonzalo, @Tablones, @Manguruma, @Federman);

INSERT INTO Tarifas (SedeId, AlojamientoId, TemporadaId, TipoTarifaId, CantidadPersonasMin, CantidadPersonasMax, Precio, PrecioPersonaAdicional, EsTarifaEspecial)
SELECT SedeId, Id, NULL,
       CASE WHEN CantidadHabitaciones >= 2 THEN @TipoDos ELSE @TipoUna END,
       1, 4,
       CASE WHEN CantidadHabitaciones >= 2 THEN 37000 ELSE 27000 END,
       11000,
       1
FROM Alojamientos
WHERE SedeId IN (@Villeta, @ElPlacer, @Gonzalo, @Tablones, @Manguruma, @Federman);

INSERT INTO Tarifas (SedeId, AlojamientoId, TemporadaId, TipoTarifaId, CantidadPersonasMin, CantidadPersonasMax, Precio, PrecioPersonaAdicional, EsTarifaEspecial)
SELECT @Suramericana, Id, NULL, @TipoHabApto, 1, 1, 63000, NULL, 0
FROM Alojamientos
WHERE SedeId = @Suramericana;

INSERT INTO Tarifas (SedeId, AlojamientoId, TemporadaId, TipoTarifaId, CantidadPersonasMin, CantidadPersonasMax, Precio, PrecioPersonaAdicional, EsTarifaEspecial)
SELECT @Suramericana, Id, NULL, @TipoHabApto, 2, 2, 75000, NULL, 0
FROM Alojamientos
WHERE SedeId = @Suramericana AND CapacidadMaxima >= 2;

INSERT INTO Tarifas (SedeId, AlojamientoId, TemporadaId, TipoTarifaId, CantidadPersonasMin, CantidadPersonasMax, Precio, PrecioPersonaAdicional, EsTarifaEspecial)
SELECT @Rodadero, A.Id, T.Id, @TipoApto, 1, A.CapacidadMaxima,
       CASE
           WHEN A.Nombre = 'Apartamento 202' AND T.EsTemporadaAlta = 0 THEN 103000
           WHEN A.Nombre = 'Apartamento 202' AND T.EsTemporadaAlta = 1 THEN 143000
           WHEN A.Nombre IN ('Apartamento 301', 'Apartamento 401') AND T.EsTemporadaAlta = 0 THEN 89000
           ELSE 124000
       END,
       NULL,
       0
FROM Alojamientos A
CROSS JOIN Temporadas T
WHERE A.SedeId = @Rodadero;

INSERT INTO Tarifas
(
    SedeId,
    AlojamientoId,
    TemporadaId,
    TipoTarifaId,
    CantidadPersonasMin,
    CantidadPersonasMax,
    Precio,
    PrecioPersonaAdicional,
    EsTarifaEspecial
)
VALUES
(@Villeta, NULL, NULL, @TipoServicio, 1, 99, 18000, NULL, 0),
(@ElPlacer, NULL, NULL, @TipoServicio, 1, 99, 18000, NULL, 0),
(@Gonzalo, NULL, NULL, @TipoServicio, 1, 99, 18000, NULL, 0),
(@Tablones, NULL, NULL, @TipoServicio, 1, 99, 18000, NULL, 0),
(@Manguruma, NULL, NULL, @TipoServicio, 1, 99, 18000, NULL, 0),
(@Federman, NULL, NULL, @TipoServicio, 1, 99, 18000, NULL, 0),
(@Suramericana, NULL, NULL, @TipoServicio, 1, 99, 18000, NULL, 0),
(@Rodadero, NULL, NULL, @TipoServicio, 1, 99, 18000, NULL, 0);

INSERT INTO Festivos (Fecha, Nombre)
VALUES
('2026-01-01', 'Año Nuevo'),
('2026-01-12', 'Día de los Reyes Magos'),
('2026-03-23', 'Día de San José'),
('2026-04-02', 'Jueves Santo'),
('2026-04-03', 'Viernes Santo'),
('2026-05-01', 'Día del Trabajo'),
('2026-05-18', 'Ascensión del Señor'),
('2026-06-08', 'Corpus Christi'),
('2026-06-15', 'Sagrado Corazón'),
('2026-06-29', 'San Pedro y San Pablo'),
('2026-07-20', 'Día de la Independencia'),
('2026-08-07', 'Batalla de Boyacá'),
('2026-08-17', 'Asunción de la Virgen'),
('2026-10-12', 'Día de la Raza'),
('2026-11-02', 'Todos los Santos'),
('2026-11-16', 'Independencia de Cartagena'),
('2026-12-08', 'Inmaculada Concepción'),
('2026-12-25', 'Navidad');
GO

-- UPDATE al usuario administrador: UPDATE Usuarios SET RolId = 1 WHERE Correo = 'AdminReservas@gmail.com';