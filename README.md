# ACT - API Backend

API RESTful con .NET 9, EF Core y PostgreSQL usando Clean Architecture.

## 🚀 Quick Start con Docker


# Construir y levantar
docker compose -f docker/docker-compose.yml up -d

# Ver logs
docker compose -f docker/docker-compose.yml logs -f

# Aplicar migraciones
docker compose -f docker/docker-compose.yml exec api dotnet ef database update

# Detener
docker compose -f docker/docker-compose.yml down
```

**Acceso:** `http://localhost:8081/swagger`

## 💻 Ejecución Local


# Restaurar
dotnet restore

# Migrar base de datos
cd Infrastructure
dotnet ef database update --startup-project ../Api

# Ejecutar
cd ../Api
dotnet run
```

**Acceso:** `http://localhost:5000/swagger`

## 📁 Estructura

```
ACT/
├── Domain/          # Entidades, Value Objects
├── Application/     # Casos de uso, Interfaces
├── Infrastructure/  # EF Core, Repositorios
└── Api/            # Controllers, DTOs
```

## 🔧 Requisitos

- .NET 9 SDK
- Docker Desktop (para containers)
- PostgreSQL 16 (para ejecución local)

## 🗃️ Migraciones

# Crear
dotnet ef migrations add NombreMigracion --project Infrastructure --startup-project Api

# Aplicar
dotnet ef database update --startup-project Api

# Revertir
dotnet ef migrations remove --startup-project Api
```

## ⚙️ Configuración

**appsettings.Development.json:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5433;Database=actdb;Username=postgres;Password=postgres"
  }
}
```