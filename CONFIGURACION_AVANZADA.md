# ⚙️ CONFIGURACIÓN AVANZADA

**Para casos especiales y personalizaciones**

---

## 🔐 Base de Datos - Diferentes Escenarios

### Escenario 1: SQL Server Express Local (Predeterminado)

**Archivo**: `appsettings.json`

```json
{
  "ConnectionStrings": {
    "cadenaConexionSQL": "Server=(local); DataBase=GranFortuna; Trusted_Connection=True; TrustServerCertificate=True;"
  }
}
```

**Verificación**:
```sql
-- En SSMS, ejecuta:
SELECT @@SERVERNAME AS [Server Name];
```

---

### Escenario 2: SQL Server con Usuario y Contraseña

Si tu SQL Server requiere credenciales (no Windows Auth):

**Archivo**: `appsettings.json`

```json
{
  "ConnectionStrings": {
    "cadenaConexionSQL": "Server=localhost; Database=GranFortuna; User Id=SA; Password=TuContraseña123; TrustServerCertificate=True;"
  }
}
```

**Donde**:
- `Server`: Nombre del servidor
- `Database`: Nombre de la BD
- `User Id`: Usuario SQL (ej. SA)
- `Password`: Contraseña del usuario

---

### Escenario 3: SQL Server en Red

Si la BD está en otra computadora:

```json
{
  "ConnectionStrings": {
    "cadenaConexionSQL": "Server=192.168.1.100; Database=GranFortuna; User Id=SA; Password=TuContraseña; TrustServerCertificate=True;"
  }
}
```

**Donde**:
- `192.168.1.100` es la IP del servidor SQL
- Asegúrate que el firewall permita conexiones en puerto 1433

---

### Escenario 4: SQL Server en Azure

Si uses SQL Server en Azure:

```json
{
  "ConnectionStrings": {
    "cadenaConexionSQL": "Server=tcp:tuservidor.database.windows.net,1433; Initial Catalog=GranFortuna; Persist Security Info=False; User Id=adminusuario; Password=TuContraseña123!; MultipleActiveResultSets=False; Encrypt=True; TrustServerCertificate=False; Connection Timeout=30;"
  }
}
```

---

## 🔑 Seguridad - JWT Configuration

**Archivo**: `appsettings.json`

```json
{
  "AppSettings": {
    "Secret": "EstaEsMiClaveSuperSecretaParaJWTGranFortuna2024!",
    "ExpirationMinutes": 60
  }
}
```

### Importante para Producción:

1. **Cambia la clave secreta**:
   ```powershell
   # PowerShell: Genera una clave segura
   [convert]::ToBase64String((1..32|ForEach-Object{[byte](Get-Random -Max 256)}))
   ```

2. **Aumenta el tiempo de expiración si es necesario**:
   - 60 minutos = sesión normal
   - 1440 minutos = 1 día completo
   - 10080 minutos = 1 semana

3. **Nunca commits la clave al repositorio**:
   - Usa **User Secrets** en desarrollo
   - Usa **Azure Key Vault** en producción

---

## 🔒 User Secrets (Para Desarrollo Seguro)

En lugar de guardar secretos en `appsettings.json`:

### Paso 1: Inicializar User Secrets

En la carpeta `APIGranFortuna/GranFortuna.API`:

```bash
dotnet user-secrets init
```

### Paso 2: Agregar Secretos

```bash
# Establecer la cadena de conexión
dotnet user-secrets set "ConnectionStrings:cadenaConexionSQL" "Server=(local); DataBase=GranFortuna; Trusted_Connection=True; TrustServerCertificate=True;"

# Establecer JWT Secret
dotnet user-secrets set "AppSettings:Secret" "TuClaveSuperSegura123!@#$%"

# Establecer expiration
dotnet user-secrets set "AppSettings:ExpirationMinutes" "60"
```

### Paso 3: Verificar Secretos

```bash
dotnet user-secrets list
```

**Ventaja**: Los secretos se guardan localmente, no en el repositorio.

---

## 🌐 CORS Configuration

**Archivo**: `Program.cs`

### Desarrollo (Permite todos):
```csharp
builder.Services.AddCors(options =>
{
  options.AddPolicy("AllowAll", policy =>
  {
    policy.AllowAnyOrigin()
          .AllowAnyMethod()
          .AllowAnyHeader();
  });
});
```

### Producción (Específico):
```csharp
builder.Services.AddCors(options =>
{
  options.AddPolicy("AllowSpecific", policy =>
  {
    policy.WithOrigins("https://tudominio.com", "https://www.tudominio.com")
          .AllowAnyMethod()
          .AllowAnyHeader()
          .AllowCredentials();
  });
});
```

---

## 🎯 Base de Datos - Crear Manual

Si prefieres crear las tablas tú mismo sin el script:

```sql
-- Crear Base de Datos
CREATE DATABASE GranFortuna;

-- Usar la BD
USE GranFortuna;

-- Crear tabla Usuarios
CREATE TABLE Usuarios (
    UsuarioId INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Email NVARCHAR(255) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    Rol NVARCHAR(50) NOT NULL DEFAULT 'Administrador',
    FechaCreacion DATETIME2 DEFAULT GETDATE(),
    Activo BIT DEFAULT 1
);

-- Crear tabla CategoriasMenu
CREATE TABLE CategoriasMenu (
    CategoriaId INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(255),
    TipoCliente NVARCHAR(50) NOT NULL,
    Activo BIT DEFAULT 1
);

-- Crear tabla Menus
CREATE TABLE Menus (
    MenuId INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(150) NOT NULL,
    Descripcion NVARCHAR(500),
    Precio DECIMAL(10,2) NOT NULL,
    CategoriaId INT NOT NULL,
    ImagenUrl NVARCHAR(500),
    Disponible BIT DEFAULT 1,
    FechaCreacion DATETIME2 DEFAULT GETDATE(),
    FOREIGN KEY (CategoriaId) REFERENCES CategoriasMenu(CategoriaId)
);

-- Crear tabla Mesas
CREATE TABLE Mesas (
    MesaId INT PRIMARY KEY IDENTITY(1,1),
    NumeroMesa NVARCHAR(20) NOT NULL UNIQUE,
    Capacidad INT NOT NULL,
    Estado NVARCHAR(50) DEFAULT 'Disponible',
    Ubicacion NVARCHAR(100)
);

-- Crear tabla Ordenes
CREATE TABLE Ordenes (
    OrdenId INT PRIMARY KEY IDENTITY(1,1),
    MesaId INT NOT NULL,
    Estado NVARCHAR(50) DEFAULT 'Pendiente',
    Total DECIMAL(10,2) DEFAULT 0,
    FechaCreacion DATETIME2 DEFAULT GETDATE(),
    FechaCierre DATETIME2,
    FOREIGN KEY (MesaId) REFERENCES Mesas(MesaId)
);

-- Crear tabla DetalleOrden
CREATE TABLE DetalleOrden (
    DetalleOrdenId INT PRIMARY KEY IDENTITY(1,1),
    OrdenId INT NOT NULL,
    MenuId INT NOT NULL,
    Cantidad INT NOT NULL DEFAULT 1,
    PrecioUnitario DECIMAL(10,2) NOT NULL,
    Subtotal DECIMAL(10,2) NOT NULL,
    Comentarios NVARCHAR(500),
    FOREIGN KEY (OrdenId) REFERENCES Ordenes(OrdenId),
    FOREIGN KEY (MenuId) REFERENCES Menus(MenuId)
);

-- Crear tabla Facturas
CREATE TABLE Facturas (
    FacturaId INT PRIMARY KEY IDENTITY(1,1),
    OrdenId INT NOT NULL UNIQUE,
    NumeroFactura NVARCHAR(50) UNIQUE NOT NULL,
    Subtotal DECIMAL(10,2) NOT NULL,
    Impuesto DECIMAL(10,2) NOT NULL,
    Total DECIMAL(10,2) NOT NULL,
    MetodoPago NVARCHAR(50) NOT NULL,
    FechaEmision DATETIME2 DEFAULT GETDATE(),
    UsuarioId INT NOT NULL,
    FOREIGN KEY (OrdenId) REFERENCES Ordenes(OrdenId),
    FOREIGN KEY (UsuarioId) REFERENCES Usuarios(UsuarioId)
);

-- Crear tabla Reportes
CREATE TABLE Reportes (
    ReporteId INT PRIMARY KEY IDENTITY(1,1),
    TipoReporte NVARCHAR(100) NOT NULL,
    FechaInicio DATETIME2 NOT NULL,
    FechaFin DATETIME2 NOT NULL,
    UsuarioId INT NOT NULL,
    FechaGeneracion DATETIME2 DEFAULT GETDATE(),
    RutaArchivo NVARCHAR(500)
);
```

---

## 📊 Datos de Prueba

### Insertar Categorías de Ejemplo:

```sql
INSERT INTO CategoriasMenu (Nombre, Descripcion, TipoCliente, Activo) 
VALUES 
('Aperitivos', 'Entradas y botanas', 'General', 1),
('Platos Principales', 'Comida fuerte', 'General', 1),
('Bebidas', 'Bebidas frescas y calientes', 'General', 1),
('Postres', 'Dulces y postres', 'General', 1);
```

### Insertar Menús de Ejemplo:

```sql
INSERT INTO Menus (Nombre, Descripcion, Precio, CategoriaId, Disponible)
VALUES 
('Alitas BBQ', 'Alitas con salsa BBQ', 45.00, 1, 1),
('Ensalada César', 'Ensalada fresca con pollo', 85.00, 2, 1),
('Pasta Carbonara', 'Pasta con salsa de huevo y tocino', 75.00, 2, 1),
('Jugo Natural', 'Jugo de frutas naturales', 35.00, 3, 1),
('Flan', 'Flan casero con caramelo', 25.00, 4, 1);
```

### Insertar Mesas de Ejemplo:

```sql
INSERT INTO Mesas (NumeroMesa, Capacidad, Estado, Ubicacion)
VALUES 
('1', 2, 'Disponible', 'Entrada'),
('2', 4, 'Disponible', 'Centro'),
('3', 4, 'Disponible', 'Centro'),
('4', 6, 'Disponible', 'Terraza'),
('5', 2, 'Disponible', 'Ventana');
```

---

## 🔄 Migraciones (Entity Framework)

Si modificas las entidades, usa migraciones:

```bash
# Crear una nueva migración
dotnet ef migrations add NombreDeLaMigracion -p GranFortuna.DAL -s GranFortuna.API

# Aplicar migraciones a la BD
dotnet ef database update -p GranFortuna.DAL -s GranFortuna.API

# Ver el estado de migraciones
dotnet ef migrations list -p GranFortuna.DAL -s GranFortuna.API
```

---

## 🧪 Pruebas Automatizadas

Para ejecutar pruebas si existen:

```bash
# Ejecutar todas las pruebas
dotnet test

# Pruebas de un proyecto específico
dotnet test GranFortuna.BLL.Tests/
```

---

## 📈 Performance y Optimización

### Compiled Queries:
```csharp
// En lugar de LINQ dinámico
var query = EF.CompileAsyncQuery((GranFortunaContext ctx, int id) =>
    ctx.Menus.Where(m => m.MenuId == id));

var menu = await query(_context, menuId).FirstOrDefaultAsync();
```

### Pagination:
```csharp
public async Task<IEnumerable<MenuDto>> GetPaginatedMenus(int pageNumber, int pageSize)
{
    return await _menuService
        .AsNoTracking()
        .OrderByDescending(m => m.MenuId)
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();
}
```

---

## 🐛 Debugging Avanzado

### En Visual Studio Code:

Crea `.vscode/launch.json`:
```json
{
    "version": "0.2.0",
    "configurations": [
        {
            "name": ".NET Core launch",
            "type": "coreclr",
            "request": "launch",
            "preLaunchTask": "build",
            "program": "${workspaceFolder}/APIGranFortuna/GranFortuna.API/bin/Debug/net8.0/GranFortuna.API.dll",
            "args": [],
            "cwd": "${workspaceFolder}/APIGranFortuna/GranFortuna.API",
            "stopAtEntry": false,
            "serverReadyAction": {
                "pattern": "\\bNow listening on:\\s+(https?://\\S+)",
                "uriFormat": "%s",
                "action": "openExternally"
            }
        }
    ]
}
```

Crea `.vscode/tasks.json`:
```json
{
    "version": "2.0.0",
    "tasks": [
        {
            "label": "build",
            "command": "dotnet",
            "type": "shell",
            "args": [
                "build",
                "${workspaceFolder}/APIGranFortuna/GranFortuna.API/GranFortuna.API.csproj"
            ]
        }
    ]
}
```

---

## 🌍 Deploy a Producción

### En IIS (Windows Server):

```bash
# Compilar en modo Release
dotnet publish -c Release -o ./publish

# Comprime la carpeta publish
# Copia a IIS
# Configurar pool de aplicaciones en IIS
```

### En Azure:

```bash
# Crear WebApp en Azure
az webapp create --resource-group myResourceGroup --plan myAppServicePlan --name myWebApp

# Deploy desde Git
git remote add azure [tu-url-azure]
git push azure main
```

---

## 📝 Notas Importantes

✅ **Siempre** haz backup de la BD antes de cambios importantes  
✅ **Nunca** commits secretos al repositorio  
✅ **Usa** variables de entorno en producción  
✅ **Valida** entrada de usuarios siempre  
✅ **Encripta** contraseñas con bcrypt o similar  

---

**Siguiente documento**: Vuelve a MANUAL_INSTALACION_COMPLETO.md para troubleshooting
