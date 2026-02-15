# Documentación del Proyecto: Gran Fortuna

## 1. Descripción General

Este documento detalla la arquitectura, tecnologías, configuración y despliegue del proyecto **Gran Fortuna**.

El proyecto es una aplicación full-stack que consta de:
- **Backend**: Una API RESTful desarrollada con .NET 8 que gestiona la lógica de negocio y el acceso a datos.
- **Frontend**: Una Single-Page Application (SPA) desarrollada con Angular 18 que consume la API y presenta la interfaz de usuario.

El sistema parece estar diseñado para la gestión de un restaurante o negocio similar, con funcionalidades para manejar usuarios, menús y categorías.

## 2. Arquitectura y Tecnologías

### Backend (APIGranFortuna)
- **Framework**: .NET 8
- **Lenguaje**: C#
- **Arquitectura**: Sigue un enfoque de N-Capas bien definido:
  - `GranFortuna.API`: Capa de presentación (controladores de la API).
  - `GranFortuna.BLL`: Capa de lógica de negocio.
  - `GranFortuna.DAL`: Capa de acceso a datos (repositorios y DbContext).
  - `GranFortuna.MODEL`: Entidades de la base de datos.
  - `GranFortuna.DTO`: Data Transfer Objects para la comunicación entre capas.
  - `GranFortuna.IOC`: Inversión de Control para la inyección de dependencias.
- **Base de Datos**: SQL Server. Se utiliza Entity Framework Core como ORM.
- **Autenticación**: Basada en JSON Web Tokens (JWT).

### Frontend (gran-fortuma-app)
- **Framework**: Angular 18
- **Lenguaje**: TypeScript
- **Gestor de Paquetes**: npm
- **CLI**: Angular CLI

## 3. Requisitos Previos

Antes de instalar y ejecutar el proyecto, asegúrate de tener instalado el siguiente software:

- **Node.js**: Versión `18.13.0` o superior. Se recomienda la última versión LTS.
- **Angular CLI**: Versión `18.x`.
- **.NET SDK**: Versión `8.0`.
- **SQL Server**: Una instancia local o remota de SQL Server (Express, Developer, etc.).
- **Editor de Código**: Visual Studio 2022 o superior, o Visual Studio Code.

## 4. Instalación y Configuración

Sigue estos pasos para configurar el entorno de desarrollo local.

### Backend (APIGranFortuna)

1. **Configurar la Base de Datos**:
   - Abre tu instancia de SQL Server.
   - Ejecuta el script `ScritoParaBaseDeDatosGranFortuna.sql` ubicado en la raíz del proyecto. Esto creará la base de datos `GranFortuna` con todas las tablas y relaciones necesarias.

2. **Configurar la Cadena de Conexión**:
   - Abre el archivo `APIGranFortuna/GranFortuna.API/appsettings.json`.
   - Modifica la cadena de conexión `cadenaConexionSQL` para que apunte a tu instancia de SQL Server. Asegúrate de que las credenciales sean correctas.

   ```json
   "ConnectionStrings": {
     "cadenaConexionSQL": "Server=TU_SERVIDOR; DataBase=GranFortuna; Trusted_Connection=True; TrustServerCertificate=True;"
   }
   ```
   *Reemplaza `TU_SERVIDOR` por el nombre de tu servidor SQL (ej. `localhost\SQLEXPRESS`).*

3. **Ejecutar la API**:
   - Abre la solución `APIGranFortuna.sln` con Visual Studio o navega a la carpeta `APIGranFortuna/GranFortuna.API` en tu terminal.
   - Ejecuta el siguiente comando:
     ```bash
     dotnet run
     ```
   - La API se ejecutará por defecto en `http://localhost:5245`.

### Frontend (gran-fortuma-app)

1. **Instalar Dependencias**:
   - Navega a la carpeta `gran-fortuma-app` en tu terminal.
   - Ejecuta el siguiente comando para instalar todas las dependencias del proyecto:
     ```bash
     npm install
     ```

2. **Configurar la URL de la API**:
   - El proyecto frontend necesita saber la dirección de la API del backend. Esta configuración se encuentra probablemente en los archivos de servicio.
   - **Importante**: Revisa los archivos dentro de `gran-fortuma-app/src/app/services/` y asegúrate de que las URLs apunten al backend en ejecución (ej. `http://localhost:5245`).

3. **Ejecutar la Aplicación**:
   - En la misma carpeta (`gran-fortuma-app`), ejecuta el siguiente comando para iniciar el servidor de desarrollo de Angular:
     ```bash
     ng serve
     ```
   - Abre tu navegador y visita `http://localhost:4200/`. La aplicación debería cargarse y estar lista para interactuar con el backend.

## 5. Comandos Útiles

### Backend
- **Ejecutar el proyecto**: `dotnet run` (dentro de `APIGranFortuna/GranFortuna.API`)
- **Restaurar paquetes NuGet**: `dotnet restore` (en la raíz de `APIGranFortuna`)

### Frontend
- **Instalar dependencias**: `npm install`
- **Iniciar servidor de desarrollo**: `ng serve`
- **Crear una compilación de producción**: `ng build`
