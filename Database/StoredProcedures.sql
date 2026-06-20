USE ReservasDB;
GO

CREATE OR ALTER PROCEDURE SP_ConsultarDisponibilidad
(
    @FechaIngreso DATE,
    @FechaSalida DATE,
    @SedeId INT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    IF @FechaSalida <= @FechaIngreso
    BEGIN
        RAISERROR('La fecha de salida debe ser mayor a la fecha de ingreso.', 16, 1);
        RETURN;
    END

    SELECT
        A.Id AS AlojamientoId,
        S.Id AS SedeId,
        S.Nombre AS Sede,
        S.Ciudad,
        S.Tipo AS TipoSede,
        A.Nombre AS Alojamiento,
        A.TipoAlojamiento,
        A.CapacidadMaxima,
        A.CantidadHabitaciones,
        A.CantidadBanos,
        A.Descripcion
    FROM Alojamientos A
    INNER JOIN Sedes S ON A.SedeId = S.Id
    WHERE
        A.Activo = 1
        AND S.Activo = 1
        AND (@SedeId IS NULL OR S.Id = @SedeId)
        AND NOT EXISTS
        (
            SELECT 1
            FROM ReservaAlojamientos RA
            INNER JOIN Reservas R ON RA.ReservaId = R.Id
            INNER JOIN EstadosReserva ER ON R.EstadoReservaId = ER.Id
            WHERE
                RA.AlojamientoId = A.Id
                AND ER.Nombre <> 'Cancelada'
                AND @FechaIngreso < R.FechaSalida
                AND @FechaSalida > R.FechaIngreso
        )
    ORDER BY S.Nombre, A.Nombre;
END;
GO

CREATE OR ALTER PROCEDURE SP_ConsultarDisponibilidadPersonas
(
    @FechaIngreso DATE,
    @FechaSalida DATE,
    @CantidadPersonas INT,
    @SedeId INT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    IF @CantidadPersonas <= 0
    BEGIN
        RAISERROR('La cantidad de personas debe ser mayor a cero.', 16, 1);
        RETURN;
    END

    IF @FechaSalida <= @FechaIngreso
    BEGIN
        RAISERROR('La fecha de salida debe ser mayor a la fecha de ingreso.', 16, 1);
        RETURN;
    END

    SELECT
        A.Id AS AlojamientoId,
        S.Id AS SedeId,
        S.Nombre AS Sede,
        S.Ciudad,
        S.Tipo AS TipoSede,
        A.Nombre AS Alojamiento,
        A.TipoAlojamiento,
        A.CapacidadMaxima,
        A.CantidadHabitaciones,
        A.CantidadBanos,
        A.Descripcion
    FROM Alojamientos A
    INNER JOIN Sedes S ON A.SedeId = S.Id
    WHERE
        A.Activo = 1
        AND S.Activo = 1
        AND A.CapacidadMaxima >= @CantidadPersonas
        AND (@SedeId IS NULL OR S.Id = @SedeId)
        AND NOT EXISTS
        (
            SELECT 1
            FROM ReservaAlojamientos RA
            INNER JOIN Reservas R ON RA.ReservaId = R.Id
            INNER JOIN EstadosReserva ER ON R.EstadoReservaId = ER.Id
            WHERE
                RA.AlojamientoId = A.Id
                AND ER.Nombre <> 'Cancelada'
                AND @FechaIngreso < R.FechaSalida
                AND @FechaSalida > R.FechaIngreso
        )
    ORDER BY S.Nombre, A.Nombre;
END;
GO

CREATE OR ALTER PROCEDURE SP_ConsultarTarifas
(
    @SedeId INT,
    @FechaReferencia DATE,
    @CantidadPersonas INT,
    @AlojamientoId INT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TemporadaId INT;

    SELECT TOP 1 @TemporadaId = Id
    FROM Temporadas
    WHERE @FechaReferencia BETWEEN FechaInicio AND FechaFin
      AND Activo = 1
    ORDER BY EsTemporadaAlta DESC;

    SELECT
        S.Id AS SedeId,
        S.Nombre AS Sede,
        A.Id AS AlojamientoId,
        A.Nombre AS Alojamiento,
        A.TipoAlojamiento,
        TT.Nombre AS TipoTarifa,
        T.CantidadPersonasMin,
        T.CantidadPersonasMax,
        T.Precio,
        T.PrecioPersonaAdicional,
        T.EsTarifaEspecial,
        TE.Nombre AS Temporada
    FROM Tarifas T
    INNER JOIN Sedes S ON T.SedeId = S.Id
    LEFT JOIN Alojamientos A ON T.AlojamientoId = A.Id
    INNER JOIN TiposTarifa TT ON T.TipoTarifaId = TT.Id
    LEFT JOIN Temporadas TE ON T.TemporadaId = TE.Id
    WHERE
        T.Activo = 1
        AND T.SedeId = @SedeId
        AND (@AlojamientoId IS NULL OR T.AlojamientoId = @AlojamientoId OR T.AlojamientoId IS NULL)
        AND (T.TemporadaId = @TemporadaId OR T.TemporadaId IS NULL)
        AND (
            @CantidadPersonas BETWEEN T.CantidadPersonasMin AND T.CantidadPersonasMax
            OR T.PrecioPersonaAdicional IS NOT NULL
            OR T.AlojamientoId IS NULL
        )
    ORDER BY A.Nombre, T.EsTarifaEspecial, T.CantidadPersonasMin;
END;
GO

CREATE OR ALTER PROCEDURE SP_CalcularTarifa
(
    @AlojamientoId INT,
    @FechaIngreso DATE,
    @FechaSalida DATE,
    @CantidadPersonas INT,
    @IncluirLavanderia BIT = 0
)
AS
BEGIN
    SET NOCOUNT ON;
    SET DATEFIRST 1;

    IF @CantidadPersonas <= 0
    BEGIN
        RAISERROR(
            'La cantidad de personas debe ser mayor a cero.',
            16,
            1
        );

        RETURN;
    END

    IF @FechaSalida <= @FechaIngreso
    BEGIN
        RAISERROR(
            'La fecha de salida debe ser mayor a la fecha de ingreso.',
            16,
            1
        );

        RETURN;
    END

    DECLARE @SedeId INT;
    DECLARE @CapacidadMaxima INT;
    DECLARE @CapacidadVisitas INT;

    SELECT
        @SedeId = SedeId,
        @CapacidadMaxima = CapacidadMaxima,
        @CapacidadVisitas = ISNULL(CapacidadVisitas, 0)
    FROM Alojamientos
    WHERE Id = @AlojamientoId
    AND Activo = 1;

    IF @SedeId IS NULL
    BEGIN
        RAISERROR(
            'El alojamiento no existe o no está activo.',
            16,
            1
        );

        RETURN;
    END

    IF @CantidadPersonas > (@CapacidadMaxima + @CapacidadVisitas)
    BEGIN
        RAISERROR(
            'La cantidad de personas supera la capacidad permitida del alojamiento.',
            16,
            1
        );

        RETURN;
    END

    IF EXISTS
    (
        SELECT 1
        FROM ReservaAlojamientos RA
        INNER JOIN Reservas R
            ON RA.ReservaId = R.Id
        INNER JOIN EstadosReserva ER
            ON R.EstadoReservaId = ER.Id
        WHERE
            RA.AlojamientoId = @AlojamientoId
            AND ER.Nombre <> 'Cancelada'
            AND @FechaIngreso < R.FechaSalida
            AND @FechaSalida > R.FechaIngreso
    )
    BEGIN
        RAISERROR(
            'El alojamiento no está disponible en el rango de fechas seleccionado.',
            16,
            1
        );

        RETURN;
    END

    ;WITH Noches AS
    (
        SELECT @FechaIngreso AS Fecha

        UNION ALL

        SELECT DATEADD(DAY, 1, Fecha)
        FROM Noches
        WHERE DATEADD(DAY, 1, Fecha) < @FechaSalida
    ),

    NochesConTemporada AS
    (
        SELECT
            N.Fecha,
            T.Id AS TemporadaId,
            T.EsTemporadaAlta,

            CASE
                WHEN DATEPART(WEEKDAY, N.Fecha) BETWEEN 1 AND 4
                     AND ISNULL(T.EsTemporadaAlta, 0) = 0
                     AND F.Id IS NULL
                THEN 1
                ELSE 0
            END AS PuedeSerEspecial

        FROM Noches N

        OUTER APPLY
        (
            SELECT TOP 1
                Id,
                EsTemporadaAlta
            FROM Temporadas
            WHERE
                N.Fecha BETWEEN FechaInicio AND FechaFin
                AND Activo = 1
            ORDER BY EsTemporadaAlta DESC
        ) T

        LEFT JOIN Festivos F
            ON F.Fecha = N.Fecha
    ),

    TarifaPorNoche AS
    (
        SELECT
            N.Fecha,
            N.PuedeSerEspecial,
            TA.Precio,
            TA.PrecioPersonaAdicional,
            TA.CantidadPersonasMax,
            TA.EsTarifaEspecial

        FROM NochesConTemporada N

        OUTER APPLY
        (
            SELECT TOP 1 T.*
            FROM Tarifas T
            WHERE
                T.Activo = 1
                AND T.AlojamientoId = @AlojamientoId
                AND (
                    T.TemporadaId = N.TemporadaId
                    OR T.TemporadaId IS NULL
                )
                AND
                (
                    @CantidadPersonas BETWEEN
                    T.CantidadPersonasMin
                    AND T.CantidadPersonasMax

                    OR T.PrecioPersonaAdicional IS NOT NULL
                )
                AND
                (
                    T.EsTarifaEspecial = N.PuedeSerEspecial
                    OR T.EsTarifaEspecial = 0
                )

            ORDER BY
                CASE
                    WHEN T.EsTarifaEspecial = N.PuedeSerEspecial
                    THEN 0
                    ELSE 1
                END,

                CASE
                    WHEN T.TemporadaId IS NULL
                    THEN 1
                    ELSE 0
                END,

                CASE
                    WHEN @CantidadPersonas BETWEEN
                         T.CantidadPersonasMin
                         AND T.CantidadPersonasMax
                    THEN 0
                    ELSE 1
                END
        ) TA
    ),

    Calculo AS
    (
        SELECT
            Fecha,
            EsTarifaEspecial,
            Precio,
            PrecioPersonaAdicional,

            CASE
                WHEN PrecioPersonaAdicional IS NOT NULL
                     AND @CantidadPersonas > CantidadPersonasMax
                THEN @CantidadPersonas - CantidadPersonasMax
                ELSE 0
            END AS PersonasAdicionales,

            ISNULL(PrecioPersonaAdicional, 0) *
            CASE
                WHEN PrecioPersonaAdicional IS NOT NULL
                     AND @CantidadPersonas > CantidadPersonasMax
                THEN @CantidadPersonas - CantidadPersonasMax
                ELSE 0
            END AS ValorPersonasAdicionales,

            Precio +
            (
                ISNULL(PrecioPersonaAdicional, 0)
                *
                CASE
                    WHEN PrecioPersonaAdicional IS NOT NULL
                         AND @CantidadPersonas > CantidadPersonasMax
                    THEN @CantidadPersonas - CantidadPersonasMax
                    ELSE 0
                END
            ) AS ValorNoche

        FROM TarifaPorNoche
    )

    SELECT
        @AlojamientoId AS AlojamientoId,
        @FechaIngreso AS FechaIngreso,
        @FechaSalida AS FechaSalida,

        DATEDIFF(
            DAY,
            @FechaIngreso,
            @FechaSalida
        ) AS CantidadNoches,

        @CantidadPersonas AS CantidadPersonas,

        SUM(
            CASE
                WHEN EsTarifaEspecial = 0
                THEN 1
                ELSE 0
            END
        ) AS NochesOrdinarias,

        SUM(
            CASE
                WHEN EsTarifaEspecial = 1
                THEN 1
                ELSE 0
            END
        ) AS NochesEspeciales,

        SUM(
            CASE
                WHEN EsTarifaEspecial = 0
                THEN ValorNoche
                ELSE 0
            END
        ) AS ValorOrdinario,

        SUM(
            CASE
                WHEN EsTarifaEspecial = 1
                THEN ValorNoche
                ELSE 0
            END
        ) AS ValorEspecial,

        MAX(PersonasAdicionales) AS PersonasAdicionales,

        SUM(ValorPersonasAdicionales)
            AS ValorPersonasAdicionales,

        CASE
            WHEN @IncluirLavanderia = 1
            THEN ISNULL(
                (
                    SELECT TOP 1 Precio
                    FROM Tarifas
                    WHERE
                        SedeId = @SedeId
                        AND AlojamientoId IS NULL
                        AND Activo = 1
                ),
                0
            )
            ELSE 0
        END AS ValorLavanderia,

        SUM(ValorNoche)
        +
        CASE
            WHEN @IncluirLavanderia = 1
            THEN ISNULL(
                (
                    SELECT TOP 1 Precio
                    FROM Tarifas
                    WHERE
                        SedeId = @SedeId
                        AND AlojamientoId IS NULL
                        AND Activo = 1
                ),
                0
            )
            ELSE 0
        END AS Total

    FROM Calculo

    OPTION (MAXRECURSION 366);
END;
GO