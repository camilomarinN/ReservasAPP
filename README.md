# ReservasApp

Sistema web para la gestión de reservas de alojamientos recreativos y apartamentos turísticos, desarrollado con **ASP.NET Core MVC** y **SQL Server**.

Permite administrar sedes, alojamientos, tarifas por temporada y reservas, con control de disponibilidad en tiempo real, autenticación de usuarios y manejo de roles.

> 📖 Documentación técnica completa disponible en la [Wiki del repositorio](../../wiki).

---

## Tabla de contenido

- [Funcionalidades](#funcionalidades)
- [Stack tecnológico](#stack-tecnológico)
- [Arquitectura](#arquitectura)
- [Estructura del proyecto](#estructura-del-proyecto)
- [Requisitos previos](#requisitos-previos)
- [Instalación y configuración](#instalación-y-configuración)
- [Ejecución](#ejecución)
- [Roadmap](#roadmap)
- [Licencia](#licencia)

---

## Funcionalidades

**Implementadas**

- Registro, inicio y cierre de sesión con autenticación por cookies.
- Recuperación de contraseña vía correo electrónico (token de un solo uso).
- Dashboard administrativo.
- Gestión de usuarios (creación, edición, activación/desactivación, soft delete).
- Gestión de sedes y alojamientos.
- Gestión de tarifas y temporadas (alta/baja).
- Consulta de disponibilidad en tiempo real por fechas, sede, número de personas y habitaciones.
- Flujo completo de reserva: consulta → selección → confirmación → cálculo de tarifa → almacenamiento.
- Cancelación de reservas.
- Validación de conflictos de fechas y capacidad máxima.
- Validaciones de formularios en backend (Data Annotations) y frontend (Bootstrap + JS).

**Pendientes**

- Auditoría de acciones.
- Historial de reservas.
- Exportación de reportes.

Más detalle de reglas de negocio en la [Wiki](../../wiki).

---

## Stack tecnológico

| Tecnología | Versión | Uso |
|---|---|---|
| ASP.NET Core MVC | .NET 8 | Framework principal |
| C# | .NET 8 | Lógica de backend |
| SQL Server | 2022 | Base de datos |
| Entity Framework Core | 8.0.8 | Acceso a datos (ORM) |
| Stored Procedures | T-SQL | Lógica SQL centralizada (disponibilidad, reservas, tarifas) |
| Razor Views | ASP.NET | Renderizado de frontend |
| Bootstrap | 5 | Diseño responsive |
| jQuery / JavaScript | ES6 | Interactividad e interacción con `jquery-validation` |
| MailKit | 4.16.0 | Envío de correos (recuperación de contraseña) |
| Cookie Authentication | ASP.NET Core | Autenticación basada en Claims |

---

## Arquitectura

El proyecto sigue el patrón **MVC (Model–View–Controller)** con una separación adicional en capas para desacoplar la lógica de negocio del acceso a datos:

```
Presentación (Views/Razor)
        ↓
Controladores (Controllers)
        ↓
Servicios (Services)        ← Lógica de negocio
        ↓
Repositorios (Repositories) ← Entity Framework Core + Stored Procedures
        ↓
Base de Datos (SQL Server)
```

- **Controllers**: reciben las peticiones HTTP, validan el modelo y orquestan la llamada a los servicios.
- **Services**: contienen la lógica de negocio (cálculo de tarifas, validación de disponibilidad, reglas de reservas).
- **Repositories**: acceso a datos mediante EF Core y ejecución de Stored Procedures.
- **Models / ViewModels**: entidades de dominio y modelos específicos para cada vista.

Cada capa expone una interfaz (`IXxxService`, `IXxxRepository`), inyectada vía el contenedor de dependencias nativo de ASP.NET Core.

---

## Estructura del proyecto

```
ReservasApp/
├── Controllers/          # Controladores MVC
├── Models/                # Entidades del dominio (Usuario, Reserva, Alojamiento, etc.)
│   └── Configurations/    # Configuración fuertemente tipada (ej. SmtpSettings)
├── ViewModels/             # Modelos específicos para vistas
├── Services/               # Lógica de negocio
│   └── Interfaces/
├── Repositories/            # Acceso a datos (EF Core + Stored Procedures)
│   └── Interfaces/
├── Data/                    # AppDbContext (EF Core)
├── Views/                   # Vistas Razor (.cshtml)
├── Database/                 # Scripts SQL
│   ├── creacion_bd.sql
│   ├── inserts.sql
│   └── StoredProcedures.sql
├── wwwroot/                  # Recursos estáticos (CSS, JS, librerías)
├── appsettings.json           # Configuración (plantilla, sin credenciales reales)
└── Program.cs                  # Punto de entrada y configuración de servicios
```

---

## Requisitos previos

- [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (Express, Developer o superior) + [SSMS](https://learn.microsoft.com/sql/ssms/download-sql-server-management-studio-ssms) (recomendado)
- Visual Studio 2022 o Visual Studio Code con la extensión C#
- Una cuenta de Gmail con [contraseña de aplicación](https://myaccount.google.com/apppasswords) habilitada (para el envío de correos de recuperación de contraseña)

---

## Instalación y configuración

### 1. Clonar el repositorio

```bash
git clone https://github.com/<tu-usuario>/ReservasApp.git
cd ReservasApp
```

### 2. Configurar la base de datos

Ejecutar los scripts en `Database/` **en este orden** sobre tu instancia de SQL Server:

```sql
1. creacion_bd.sql        -- Crea la base de datos ReservasDB y sus tablas
2. inserts.sql            -- Datos iniciales (roles, estados, usuario administrador)
3. StoredProcedures.sql   -- Procedimientos almacenados usados por el sistema
```

### 3. Configurar `appsettings.json`

El repositorio incluye `appsettings.json` como **plantilla**, sin credenciales reales. Completa los siguientes valores antes de ejecutar el proyecto:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=TU_SERVIDOR;Database=ReservasDB;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "SmtpSettings": {
    "Host": "smtp.gmail.com",
    "Port": 587,
    "EnableSSL": true,
    "User": "TU_CORREO@gmail.com",
    "Password": "TU_APP_PASSWORD",
    "FromName": "Reservas App"
  }
}
```

- `TU_SERVIDOR`: nombre de tu instancia de SQL Server (ej. `.\SQLEXPRESS` o `localhost`).
- `TU_CORREO` / `TU_APP_PASSWORD`: cuenta de Gmail y su [contraseña de aplicación](https://myaccount.google.com/apppasswords) (no la contraseña normal de la cuenta).

> ⚠️ **Importante:** nunca subas credenciales reales a `appsettings.json` en el repositorio. Para desarrollo local, se recomienda usar [.NET User Secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) en lugar de editar el archivo directamente:
> ```bash
> dotnet user-secrets init
> dotnet user-secrets set "ConnectionStrings:DefaultConnection" "tu cadena real"
> dotnet user-secrets set "SmtpSettings:Password" "tu app password real"
> ```

### 4. Restaurar dependencias

```bash
dotnet restore
```

---

## Ejecución

```bash
dotnet run
```

La aplicación quedará disponible en `https://localhost:{puerto}` (el puerto se define en `Properties/launchSettings.json`).

### Usuario administrador

El usuario administrador inicial se deja preconfigurado mediante el `UPDATE` incluido en `inserts.sql`. Revisa ese script para conocer (o ajustar) el correo y credenciales del primer usuario con rol `Admin`.

---

## Roadmap

- [ ] Auditoría de acciones de usuarios
- [ ] Historial de reservas
- [ ] Exportación de reportes (PDF/Excel)
- [ ] Logging centralizado
- [ ] Panel estadístico

---

## Licencia

Proyecto desarrollado con fines académicos / de evaluación técnica. Ajusta esta sección según el uso que le quieras dar al repositorio (ej. MIT License si lo vas a hacer público y reutilizable).

---

**Autor:** Camilo Marín Naranjo
