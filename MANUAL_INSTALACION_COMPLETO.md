# 📋 MANUAL COMPLETO DE INSTALACIÓN - GRAN FORTUNA

**Última actualización**: Febrero 2026  
**Versión del Manual**: 1.0

---

## 📑 Tabla de Contenidos

1. [Requisitos del Sistema](#requisitos-del-sistema)
2. [Instalación de Herramientas](#instalación-de-herramientas)
3. [Configuración de la Base de Datos](#configuración-de-la-base-de-datos)
4. [Configuración del Backend (.NET)](#configuración-del-backend-net)
5. [Configuración del Frontend (Angular)](#configuración-del-frontend-angular)
6. [Ejecución de la Aplicación](#ejecución-de-la-aplicación)
7. [Creación del Primer Usuario](#creación-del-primer-usuario)
8. [Verifica que Todo Funcione](#verifica-que-todo-funcione)
9. [Solución de Problemas (Troubleshooting)](#solución-de-problemas-troubleshooting)

---

## 📋 Requisitos del Sistema

Antes de comenzar, asegúrate de tener instalado en tu computadora:

### Software Requerido:

| Software | Versión Mínima | Descripción |
|----------|----------------|-------------|
| Windows/Mac/Linux | Cualquiera | Sistema Operativo |
| Node.js | 18.13.0 LTS | Para ejecutar Angular |
| Visual Studio Code / Visual Studio | 2022+ | Editor para ver/modificar código |
| .NET SDK | 8.0 | Framework para el backend |
| SQL Server | Express o superior | Base de datos del proyecto |
| Git (Opcional) | Última versión | Control de versiones |

### Recursos de Hardware Mínimos:

- **RAM**: 8 GB mínimo (16 GB recomendado)
- **Espacio en disco**: 10 GB libres
- **Conexión a Internet**: Para descargar dependencias

---

## 🛠️ Instalación de Herramientas

### Paso 1: Instalar Node.js

Node.js incluye npm (Node Package Manager) que necesitamos para Angular.

#### En Windows:
1. Abre tu navegador y ve a: https://nodejs.org/
2. Descarga la versión **LTS** (Long Term Support - versión estable)
3. Ejecuta el instalador (.msi)
4. Sigue los pasos del instalador (acepta todos los valores por defecto)
5. **Reinicia tu computadora**

#### Verifica la instalación:
```bash
node --version
npm --version
```

Deberías ver números de versión como: `v18.19.0` y `9.8.1`

---

### Paso 2: Instalar .NET SDK 8.0

El SDK de .NET es necesario para compilar y ejecutar el backend.

#### En Windows:
1. Ve a: https://dotnet.microsoft.com/download
2. Busca y descarga **.NET 8.0 SDK**
3. Ejecuta el instalador
4. Sigue los pasos (valores por defecto están bien)
5. **Reinicia tu computadora**

#### Verifica la instalación:
```bash
dotnet --version
```

Deberías ver: `8.0.x`

---

### Paso 3: Instalar SQL Server Express

SQL Server es la base de datos que usa el proyecto.

#### En Windows:
1. Ve a: https://www.microsoft.com/sql-server/sql-server-downloads
2. Descarga **SQL Server Express** (gratis)
3. Ejecuta el instalador
4. Selecciona: **Instalación personalizada**
5. **IMPORTANTE**: En la pantalla de características, asegúrate de seleccionar:
   - ✅ Servicios de motor de base de datos
   - ✅ SQL Server Management Studio (SSMS)

#### Después de instalar SQL Server:
1. Abre **SQL Server Management Studio (SSMS)**
2. En la pantalla de conexión:
   - **Nombre del servidor**: `(local)\SQLEXPRESS`
   - **Autenticación**: Windows Authentication
3. Haz clic en **Connect**

---

### Paso 4: Instalar Visual Studio Code (Opcional pero recomendado)

Para editar el código más fácilmente:

1. Ve a: https://code.visualstudio.com/
2. Descarga e instala
3. Abre VS Code
4. Ve a **Extensions** (Ctrl+Shift+X) e instala:
   - "C# Dev Kit" (para desarrollar .NET)
   - "Angular Language Service" (para Angular)

---

## 💾 Configuración de la Base de Datos

### Paso 1: Crear la Base de Datos

1. **Abre SQL Server Management Studio (SSMS)**
2. Conéctate con:
   - **Servidor**: `(local)\SQLEXPRESS`
   - **Autenticación**: Windows Authentication

3. Luego:
   - Haz clic derecho en **Databases**
   - Selecciona **New Query**
   - **Copia y pega TODO el contenido** del archivo:
     ```
     ScritoParaBaseDeDatosGranFortuna.sql
     ```
   - Presiona **F5** o haz clic en **Execute**

4. **Verifica que se creó la base de datos:**
   - En el panel izquierdo, expande **Databases**
   - Deberías ver una base de datos llamada **GranFortuna**

### Paso 2: Tablas Creadas

El script crea automáticamente estas tablas:

- **Usuarios** - Para el personal del restaurante
- **CategoriasMenu** - Categorías de platos
- **Menus** - Comidas/bebidas disponibles
- **Mesas** - Mesas del restaurante
- **Ordenes** - Pedidos realizados
- **DetalleOrden** - Ítems en cada orden
- **Facturas** - Recibos/comprobantes
- **Reportes** - Reportes del negocio

---

## 🔧 Configuración del Backend (.NET)

### Paso 1: Verifica la Cadena de Conexión

1. Navega a la carpeta del proyecto en tu computadora:
   ```
   C:\Users\USUARIO\Desktop\vivero_verde_vida\fortuna-app\APIGranFortuna\GranFortuna.API\
   ```

2. Abre el archivo: `appsettings.json` con un editor de texto

3. Verifica que contenga:
   ```json
   {
     "ConnectionStrings": {
       "cadenaConexionSQL": "Server=(local); DataBase=GranFortuna; Trusted_Connection=True; TrustServerCertificate=True;"
     },
     "AppSettings": {
       "Secret": "EstaEsMiClaveSuperSecretaParaJWTGranFortuna2024!",
       "ExpirationMinutes": 60
     }
   }
   ```

4. **Si tienes SQL Server con usuario/contraseña personalizado**, modifica la cadena:
   ```json
   "cadenaConexionSQL": "Server=TU_SERVIDOR; Database=GranFortuna; User Id=SA; Password=TU_CONTRASEÑA; TrustServerCertificate=True;"
   ```

### Paso 2: Abre el Backend en Visual Studio o VS Code

#### Opción A: Con Visual Studio 2022:
1. Abre **Visual Studio 2022**
2. Haz clic en **Open a project or solution**
3. Navega a: `APIGranFortuna\APIGranFortuna.sln`
4. Haz clic en **Open**

#### Opción B: Con VS Code:
1. Abre **VS Code**
2. Presiona **Ctrl+K Ctrl+O** (o File > Open Folder)
3. Navega a: `APIGranFortuna` y abre esa carpeta

### Paso 3: Restaura las Dependencias

Abre una **terminal/línea de comandos** en la carpeta `APIGranFortuna`:

```bash
dotnet restore
```

Esto descargará todas las librerías necesarias (.NET packages).

---

## 🎨 Configuración del Frontend (Angular)

### Paso 1: Navega a la Carpeta del Frontend

En tu terminal, navega a:
```bash
cd gran-fortuma-app
```

La ruta completa sería:
```
C:\Users\USUARIO\Desktop\vivero_verde_vida\fortuna-app\gran-fortuma-app
```

### Paso 2: Instala las Dependencias de Angular

Ejecuta:
```bash
npm install
```

**Esto puede tardar 5-10 minutos** la primera vez. Espera a que termine.

### Paso 3: Verifica la Configuración de la API

Abre la carpeta `src/app/` en VS Code y busca los archivos de servicio. Verifica que los servicios apunten a:

```typescript
// Ejemplo en un servicio
private apiUrl = 'http://localhost:5245/api';
```

La URL debe ser: `http://localhost:5245` (es donde correrá el backend)

---

## ▶️ Ejecución de la Aplicación

### Paso 1: Inicia la API del Backend

#### En Visual Studio:
1. En la parte superior, selecciona: **GranFortuna.API**
2. Presiona **F5** o haz clic en el botón **Start Debugging** (▶️)

#### En VS Code o Terminal:
1. Abre una terminal en la carpeta: `APIGranFortuna/GranFortuna.API/`
2. Ejecuta:
   ```bash
   dotnet run
   ```

**Deberías ver algo como:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5245
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to exit.
```

✅ **El backend está corriendo** en `http://localhost:5245`

### Paso 2: Inicia el Frontend de Angular

En **otra terminal** (mantén la del backend abierta):

1. Navega a la carpeta:
   ```bash
   cd gran-fortuma-app
   ```

2. Ejecuta:
   ```bash
   npm start
   ```

   O también puedes usar:
   ```bash
   ng serve
   ```

**Deberías ver algo como:**
```
✔ Compiled successfully.
⠙ Building...

✔ Buildpack registered successfully
Application bundle generation complete. [3.45 seconds]

Initial Chunk Files   | Names         |  Raw Size
main.js               |  main         |   2.54 MB | 
polyfills.js          |  polyfills    | 830.56 kB |
styles.css            |  styles       |  10.23 kB |

Initial Total         |  3.39 MB

Application running on: http://localhost:4200/
```

✅ **El frontend está corriendo** en `http://localhost:4200`

### Paso 3: Abre el Navegador

1. Abre tu navegador (Chrome, Firefox, Edge, etc.)
2. Visita: `http://localhost:4200`

**Deberías ver la aplicación cargada en tu navegador** ✅

---

## 👤 Creación del Primer Usuario

### Método 1: Usando SQL Server Management Studio (Recomendado)

1. Abre **SQL Server Management Studio (SSMS)**
2. Conéctate a tu servidor
3. Expande **Databases > GranFortuna > Tables**
4. Haz clic derecho en **Usuarios** y selecciona **Select Top 1000 Rows**

5. En la ventana de query, inserta un usuario:

```sql
INSERT INTO Usuarios (Nombre, Email, PasswordHash, Rol, Activo) 
VALUES ('Admin', 'admin@granfortuna.com', '123456', 'Administrador', 1);
```

⚠️ **NOTA**: La contraseña debería estar hasheada. Pero para desarrollo inicial, esto funciona.

6. Presiona **F5** para ejecutar

### Método 2: Usando la API (Más Seguro para Producción)

Si el proyecto tiene un endpoint de registro/creación de usuarios:

**En Postman o un cliente HTTP:**

```
POST http://localhost:5245/api/usuarios/crear
Content-Type: application/json

{
  "nombre": "Admin",
  "email": "admin@granfortuna.com",
  "password": "Admin123!",
  "rol": "Administrador"
}
```

### Método 3: Script de Seeding (Si está implementado)

Algunos proyectos tienen un script para crear datos iniciales. Checa si existe `Data/Seed.cs`.

---

### Primeras Credenciales para Iniciar Sesión

Una vez creado el usuario:

**Email**: `admin@granfortuna.com`  
**Contraseña**: `123456` (o la que hayas puesto)

Intenta iniciar sesión en la aplicación en `http://localhost:4200`

---

## ✅ Verifica que Todo Funcione

### Checklist Final:

- [ ] SQL Server está ejecutándose
- [ ] La base de datos `GranFortuna` existe en SQL Server
- [ ] El backend está corriendo en `http://localhost:5245`
- [ ] El frontend está corriendo en `http://localhost:4200`
- [ ] Puedes ver la aplicación en el navegador
- [ ] Existe al menos un usuario en la base de datos
- [ ] Puedes iniciar sesión con las credenciales creadas
- [ ] La aplicación responde sin errores en la consola

### Pruebas Rápidas:

1. **Prueba la API en Swagger** (si está habilitado):
   - Abre: `http://localhost:5245/swagger`
   - Deberías ver documentación de los endpoints

2. **Prueba el Frontend**:
   - Abre: `http://localhost:4200`
   - Intenta iniciar sesión
   - Navega entre páginas

3. **Verifica la conexión de la BD**:
   - En SSMS, ejecuta: `SELECT * FROM Usuarios;`
   - Deberías ver tu usuario creado

---

## 🐛 Solución de Problemas (Troubleshooting)

### Problema 1: "Node is not recognized"

**Causa**: Node.js no está instalado o no está en la ruta del sistema.

**Solución**:
1. Instala Node.js desde: https://nodejs.org/
2. Reinicia tu computadora
3. Abre una nueva terminal
4. Ejecuta: `node --version`

---

### Problema 2: "dotnet is not recognized"

**Causa**: .NET SDK no está instalado o no está en la ruta del sistema.

**Solución**:
1. Descarga e instala .NET 8 SDK desde: https://dotnet.microsoft.com/download
2. Reinicia tu computadora
3. Abre una nueva terminal
4. Ejecuta: `dotnet --version`

---

### Problema 3: "Cannot connect to server (local)\SQLEXPRESS"

**Causa**: SQL Server no está instalado o no está corriendo.

**Solución**:
1. Ve a **Servicios** (services.msc en Windows)
2. Busca **SQL Server (SQLEXPRESS)**
3. Si está detenido, haz clic derecho y selecciona **Start**
4. Si no existe, instala SQL Server Express desde: https://www.microsoft.com/sql-server

---

### Problema 4: "ERROR: Cannot find database 'GranFortuna'"

**Causa**: El script SQL no se ejecutó correctamente.

**Solución**:
1. Abre SSMS y conéctate
2. Abre el archivo `ScritoParaBaseDeDatosGranFortuna.sql`
3. Presiona **F5** para ejecutar
4. Si hay errores, copia el error en Google o pídele ayuda a tu equipo

---

### Problema 5: "The connection string is invalid"

**Causa**: La cadena de conexión en `appsettings.json` no es correcta.

**Solución**:
1. Verifica que el nombre del servidor sea correcto:
   - Ejecuta en SSMS: `SELECT @@SERVERNAME;`
   - Copia el resultado
   - Pégalo en `appsettings.json` en lugar de `(local)`

2. Si usas credenciales SQL:
   ```json
   "cadenaConexionSQL": "Server=TU_SERVIDOR; Database=GranFortuna; User Id=SA; Password=TU_PASSWORD; TrustServerCertificate=True;"
   ```

3. Reinicia el backend después de cambiar la cadena

---

### Problema 6: "The port 5245 is already in use"

**Causa**: Otro programa o otra instancia del backend está usando ese puerto.

**Solución**:
1. Para el backend (Ctrl+C en la terminal)
2. Espera 5 segundos
3. Ejecuta nuevamente: `dotnet run`

O encuentra qué está usando el puerto:
```bash
# En Windows PowerShell
Get-Process -Id (Get-NetTCPConnection -LocalPort 5245).OwningProcess
```

---

### Problema 7: "npm install falla"

**Causa**: Problema de conexión o permisos.

**Solución**:
1. Borra la carpeta `node_modules`:
   ```bash
   rm -r node_modules
   rm package-lock.json
   ```

2. Intenta nuevamente:
   ```bash
   npm install
   ```

3. Si sigue fallando, intenta con:
   ```bash
   npm install --legacy-peer-deps
   ```

---

### Problema 8: "ng command not found"

**Causa**: Angular CLI no está instalado globalmente.

**Solución**:

Instala Angular CLI:
```bash
npm install -g @angular/cli
```

Luego usa:
```bash
ng serve
```

O simplemente usa:
```bash
npm start
```

---

### Problema 9: "CORS error when calling the API"

**Causa**: El frontend y backend no se están comunicando correctamente.

**Solución**:
1. Verifica que el backend esté corriendo en `http://localhost:5245`
2. Verifica que los servicios del frontend apunten a esta URL
3. Si cambias de URL, reinicia el frontend:
   - Presiona **Ctrl+C** en la terminal de Angular
   - Ejecuta nuevamente: `npm start`

---

### Problema 10: "Login fails / Usuario no se autentica"

**Causa**: El usuario no existe o la contraseña es incorrecta.

**Solución**:
1. Verifica en SSMS que el usuario existe:
   ```sql
   SELECT * FROM Usuarios WHERE Email = 'admin@granfortuna.com';
   ```

2. Si no existe, insértalo:
   ```sql
   INSERT INTO Usuarios (Nombre, Email, PasswordHash, Rol, Activo) 
   VALUES ('Admin', 'admin@granfortuna.com', '123456', 'Administrador', 1);
   ```

3. Intenta iniciar sesión nuevamente

---

### Problema 11: "Error al ejecutar dotnet run"

**Causa**: Hay referencias faltantes o el proyecto no se compiló.

**Solución**:
1. Navega a la carpeta `APIGranFortuna`
2. Ejecuta:
   ```bash
   dotnet clean
   dotnet restore
   dotnet build
   ```

3. Si aún hay errores, revisa la consola con cuidado y busca el error específico

---

### Problema 12: "La aplicación se ve mal / CSS no carga"

**Causa**: Problema con los estilos de Angular.

**Solución**:
1. Borra la carpeta `.angular`:
   ```bash
   rm -r .angular
   ```

2. Reconstruye:
   ```bash
   ng build
   ng serve
   ```

---

## 📞 Support / Ayuda Adicional

Si aún tienes problemas después de estos pasos:

1. **Revisa los logs**: Copia los mensajes de error exactos
2. **Google**: Busca el error específico
3. **Pide ayuda**: Comparte el error con tu equipo
4. **Documentación oficial**:
   - Node.js: https://nodejs.org/docs/
   - .NET: https://learn.microsoft.com/dotnet/
   - Angular: https://angular.io/docs
   - SQL Server: https://learn.microsoft.com/sql/

---

## 📝 Notas Importantes

1. **Desarrollo**: Este manual es para desarrollo local. Para producción, la configuración es diferente.

2. **Contraseñas**: Las contraseñas en appsettings.json deberían estar encriptadas. Esto es solo para desarrollo.

3. **CORS**: Actualmente permite todos los orígenes. En producción, especifica solo los orígenes permitidos.

4. **JWT Secret**: Deberías cambiar la clave secreta en producción.

5. **Base de Datos Backups**: Regularmente haz backups de tu base de datos.

---

## ✨ Conclusión

¡Felicidades! Si llegaste hasta aquí sin errores, tu ambiente de desarrollo está completamente configurado.

Puedes comenzar a:
- Desarrollar nuevas features
- Ejecutar pruebas
- Hacer deploy en environments

**Happy Coding! 🚀**

---

**Versión**: 1.0  
**Última actualización**: Febrero 2026  
**Creado para**: Equipo de Desarrollo Gran Fortuna
