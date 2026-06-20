IF DB_ID('ReservasDB') IS NULL
BEGIN
    CREATE DATABASE ReservasDB;
END
GO

USE ReservasDB;
GO

IF OBJECT_ID('ReservaAlojamientos', 'U') IS NOT NULL DROP TABLE ReservaAlojamientos;
IF OBJECT_ID('Pagos', 'U') IS NOT NULL DROP TABLE Pagos;
IF OBJECT_ID('Reservas', 'U') IS NOT NULL DROP TABLE Reservas;
IF OBJECT_ID('Tarifas', 'U') IS NOT NULL DROP TABLE Tarifas;
IF OBJECT_ID('Festivos', 'U') IS NOT NULL DROP TABLE Festivos;
IF OBJECT_ID('EstadosReserva', 'U') IS NOT NULL DROP TABLE EstadosReserva;
IF OBJECT_ID('PasswordResetTokens', 'U') IS NOT NULL DROP TABLE PasswordResetTokens;
IF OBJECT_ID('Usuarios', 'U') IS NOT NULL DROP TABLE Usuarios;
IF OBJECT_ID('TiposTarifa', 'U') IS NOT NULL DROP TABLE TiposTarifa;
IF OBJECT_ID('Alojamientos', 'U') IS NOT NULL DROP TABLE Alojamientos;
IF OBJECT_ID('Sedes', 'U') IS NOT NULL DROP TABLE Sedes;
IF OBJECT_ID('Temporadas', 'U') IS NOT NULL DROP TABLE Temporadas;
GO

CREATE TABLE Temporadas (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    FechaInicio DATE NOT NULL,
    FechaFin DATE NOT NULL,
    EsTemporadaAlta BIT NOT NULL DEFAULT 0,
    Activo BIT NOT NULL DEFAULT 1,
    CONSTRAINT CK_Temporadas_Fechas CHECK (FechaFin >= FechaInicio)
);

CREATE TABLE Sedes (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(150) NOT NULL,
    Ciudad NVARCHAR(100) NOT NULL,
    Tipo NVARCHAR(50) NOT NULL,
    CapacidadTotal INT NOT NULL,
    Direccion NVARCHAR(255) NULL,
    Descripcion NVARCHAR(MAX) NULL,
    Servicios NVARCHAR(MAX) NULL,
    ImagenUrl NVARCHAR(500) NULL,
    Activo BIT NOT NULL DEFAULT 1,
    CONSTRAINT CK_Sedes_Capacidad CHECK (CapacidadTotal > 0)
);

CREATE TABLE Alojamientos (
    Id INT PRIMARY KEY IDENTITY(1,1),
    SedeId INT NOT NULL,
    Nombre NVARCHAR(150) NOT NULL,
    TipoAlojamiento NVARCHAR(100) NOT NULL,
    CapacidadMaxima INT NOT NULL,
    CapacidadVisitas INT NOT NULL DEFAULT 10,
    CantidadHabitaciones INT NOT NULL,
    CantidadBanos INT NOT NULL DEFAULT 1,
    TieneBano BIT NOT NULL DEFAULT 0,
    TieneCocina BIT NOT NULL DEFAULT 0,
    TieneNevera BIT NOT NULL DEFAULT 0,
    TieneTelevisor BIT NOT NULL DEFAULT 0,
    TieneTerraza BIT NOT NULL DEFAULT 0,
    TieneParqueadero BIT NOT NULL DEFAULT 0,
    Descripcion NVARCHAR(MAX) NULL,
    Activo BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_Alojamientos_Sedes FOREIGN KEY (SedeId) REFERENCES Sedes(Id),
    CONSTRAINT CK_Alojamientos_Capacidad CHECK (CapacidadMaxima > 0),
    CONSTRAINT CK_Alojamientos_CapacidadVisitas CHECK (CapacidadVisitas >= 0),
    CONSTRAINT CK_Alojamientos_Habitaciones CHECK (CantidadHabitaciones > 0)
);

CREATE TABLE TiposTarifa (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(255) NULL
);

CREATE TABLE Tarifas (
    Id INT PRIMARY KEY IDENTITY(1,1),
    SedeId INT NOT NULL,
    AlojamientoId INT NULL,
    TemporadaId INT NULL,
    TipoTarifaId INT NOT NULL,
    CantidadPersonasMin INT NOT NULL,
    CantidadPersonasMax INT NOT NULL,
    Precio DECIMAL(18,2) NOT NULL,
    PrecioPersonaAdicional DECIMAL(18,2) NULL,
    EsTarifaEspecial BIT NOT NULL DEFAULT 0,
    Activo BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_Tarifas_Sedes FOREIGN KEY (SedeId) REFERENCES Sedes(Id),
    CONSTRAINT FK_Tarifas_Alojamientos FOREIGN KEY (AlojamientoId) REFERENCES Alojamientos(Id),
    CONSTRAINT FK_Tarifas_Temporadas FOREIGN KEY (TemporadaId) REFERENCES Temporadas(Id),
    CONSTRAINT FK_Tarifas_TiposTarifa FOREIGN KEY (TipoTarifaId) REFERENCES TiposTarifa(Id),
    CONSTRAINT CK_Tarifas_RangoPersonas CHECK (CantidadPersonasMax >= CantidadPersonasMin),
    CONSTRAINT CK_Tarifas_Precio CHECK (Precio >= 0)
);

CREATE TABLE Roles (
    Id INT PRIMARY KEY IDENTITY,
    Nombre NVARCHAR(50) NOT NULL
);

CREATE TABLE Usuarios (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombres NVARCHAR(150) NOT NULL,
    Apellidos NVARCHAR(150) NOT NULL,
    Documento NVARCHAR(50) NOT NULL,
    Correo NVARCHAR(150) NOT NULL,
    Telefono NVARCHAR(50) NULL,
    FechaRegistro DATETIME NOT NULL DEFAULT GETDATE(),
    Activo BIT NOT NULL DEFAULT 1,
    RolId INT NOT NULL DEFAULT 2,
    PasswordHash NVARCHAR(255) NOT NULL DEFAULT ''
);

CREATE TABLE PasswordResetTokens (
    Id INT PRIMARY KEY IDENTITY(1,1),
    UsuarioId INT NOT NULL,
    TokenHash NVARCHAR(500) NOT NULL,
    FechaExpiracion DATETIME NOT NULL,
    Usado BIT NOT NULL DEFAULT 0,
    FechaCreacion DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_PasswordResetTokens_Usuarios
        FOREIGN KEY (UsuarioId)
        REFERENCES Usuarios(Id)
        ON DELETE CASCADE
);

CREATE TABLE EstadosReserva (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(50) NOT NULL
);

CREATE TABLE Reservas (
    Id INT PRIMARY KEY IDENTITY(1,1),
    UsuarioId INT NOT NULL,
    EstadoReservaId INT NOT NULL,
    FechaReserva DATETIME NOT NULL DEFAULT GETDATE(),
    FechaIngreso DATE NOT NULL,
    FechaSalida DATE NOT NULL,
    CantidadPersonas INT NOT NULL,
    CantidadHabitaciones INT NOT NULL DEFAULT 1,
    IncluyeLavanderia BIT NOT NULL DEFAULT 0,
    Total DECIMAL(18,2) NOT NULL,
    Observaciones NVARCHAR(MAX) NULL,
    CONSTRAINT FK_Reservas_Usuarios FOREIGN KEY (UsuarioId) REFERENCES Usuarios(Id),
    CONSTRAINT FK_Reservas_EstadosReserva FOREIGN KEY (EstadoReservaId) REFERENCES EstadosReserva(Id),
    CONSTRAINT CK_Reservas_Fechas CHECK (FechaSalida > FechaIngreso),
    CONSTRAINT CK_Reservas_Personas CHECK (CantidadPersonas > 0),
    CONSTRAINT CK_Reservas_Habitaciones CHECK (CantidadHabitaciones > 0)
);

CREATE TABLE ReservaAlojamientos (
    Id INT PRIMARY KEY IDENTITY(1,1),
    ReservaId INT NOT NULL,
    AlojamientoId INT NOT NULL,
    PrecioNoche DECIMAL(18,2) NOT NULL,
    CantidadNoches INT NOT NULL,
    Subtotal DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_ReservaAlojamientos_Reservas FOREIGN KEY (ReservaId) REFERENCES Reservas(Id),
    CONSTRAINT FK_ReservaAlojamientos_Alojamientos FOREIGN KEY (AlojamientoId) REFERENCES Alojamientos(Id)
);

CREATE TABLE Pagos (
    Id INT PRIMARY KEY IDENTITY(1,1),
    ReservaId INT NOT NULL,
    FechaPago DATETIME NULL,
    Valor DECIMAL(18,2) NOT NULL,
    EstadoPago NVARCHAR(50) NOT NULL DEFAULT 'Pendiente',
    ReferenciaPago NVARCHAR(100) NULL,
    ComprobanteUrl NVARCHAR(500) NULL,
    CONSTRAINT FK_Pagos_Reservas FOREIGN KEY (ReservaId) REFERENCES Reservas(Id)
);

CREATE TABLE Festivos (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Fecha DATE NOT NULL,
    Nombre NVARCHAR(150) NOT NULL
);

CREATE UNIQUE INDEX UX_Usuarios_Correo ON Usuarios(Correo);
CREATE UNIQUE INDEX UX_PasswordResetTokens_TokenHash ON PasswordResetTokens(TokenHash);
CREATE UNIQUE INDEX UX_Usuarios_Documento ON Usuarios(Documento);
CREATE UNIQUE INDEX UX_Festivos_Fecha ON Festivos(Fecha);
GO