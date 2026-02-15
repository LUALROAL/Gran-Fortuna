# 🤖 SCRIPT DE AUTOMATIZACIÓN (WINDOWS)

**Para automatizar parte de la configuración**

---

## 📝 Script PowerShell para Setup Automático

Copia el siguiente código en un archivo llamado `setup.ps1` en la raíz del proyecto:

```powershell
# ========================================
# SCRIPT DE SETUP - GRAN FORTUNA
# ========================================
# Ejecuta este script como Administrador
# ========================================

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  SETUP AUTOMÁTICO - GRAN FORTUNA      " -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Variables
$projectPath = Get-Location
$backendPath = "$projectPath\APIGranFortuna\GranFortuna.API"
$frontendPath = "$projectPath\gran-fortuma-app"

# ========== VERIFICACIONES INICIALES ==========

Write-Host "📋 Verificando requisitos instalados..." -ForegroundColor Yellow
Write-Host ""

# Verificar Node.js
Write-Host "1️⃣  Verificando Node.js..." -ForegroundColor Cyan
$nodeVersion = node --version 2>$null
if ($nodeVersion) {
    Write-Host "   ✅ Node.js $nodeVersion encontrado" -ForegroundColor Green
} else {
    Write-Host "   ❌ Node.js NO ENCONTRADO" -ForegroundColor Red
    Write-Host "   Por favor instala Node.js desde: https://nodejs.org/" -ForegroundColor Yellow
    exit
}

# Verificar .NET SDK
Write-Host ""
Write-Host "2️⃣  Verificando .NET SDK..." -ForegroundColor Cyan
$dotnetVersion = dotnet --version 2>$null
if ($dotnetVersion) {
    Write-Host "   ✅ .NET $dotnetVersion encontrado" -ForegroundColor Green
} else {
    Write-Host "   ❌ .NET SDK NO ENCONTRADO" -ForegroundColor Red
    Write-Host "   Por favor instala .NET 8 SDK desde: https://dotnet.microsoft.com/download" -ForegroundColor Yellow
    exit
}

# Verificar npm
Write-Host ""
Write-Host "3️⃣  Verificando npm..." -ForegroundColor Cyan
$npmVersion = npm --version 2>$null
if ($npmVersion) {
    Write-Host "   ✅ npm $npmVersion encontrado" -ForegroundColor Green
} else {
    Write-Host "   ❌ npm NO ENCONTRADO" -ForegroundColor Red
    exit
}

Write-Host ""
Write-Host "✅ Todos los requisitos están instalados" -ForegroundColor Green
Write-Host ""

# ========== RESTAURAR DEPENDENCIAS DEL BACKEND ==========

Write-Host "📦 Restaurando dependencias del Backend..." -ForegroundColor Yellow
Write-Host ""

Push-Location $backendPath
Write-Host "   Ejecutando: dotnet restore" -ForegroundColor Cyan
dotnet restore
if ($LASTEXITCODE -eq 0) {
    Write-Host "   ✅ Backend - Dependencias restauradas" -ForegroundColor Green
} else {
    Write-Host "   ❌ Error al restaurar dependencias del backend" -ForegroundColor Red
}
Pop-Location

Write-Host ""

# ========== INSTALAR DEPENDENCIAS DEL FRONTEND ==========

Write-Host "📦 Instalando dependencias del Frontend..." -ForegroundColor Yellow
Write-Host ""

Push-Location $frontendPath

# Verificar si node_modules existe
if (Test-Path "node_modules") {
    Write-Host "   node_modules ya existe" -ForegroundColor Cyan
    $reinstall = Read-Host "   ¿Deseas reinstalar? (s/n)"
    if ($reinstall -eq "s" -or $reinstall -eq "S") {
        Write-Host "   Eliminando node_modules anterior..." -ForegroundColor Cyan
        Remove-Item -Recurse -Force node_modules
        Write-Host "   Eliminando package-lock.json..." -ForegroundColor Cyan
        Remove-Item -Force package-lock.json
    }
}

Write-Host "   Ejecutando: npm install" -ForegroundColor Cyan
npm install

if ($LASTEXITCODE -eq 0) {
    Write-Host "   ✅ Frontend - Dependencias instaladas" -ForegroundColor Green
} else {
    Write-Host "   ⚠️  Hubo un error, pero continúa..." -ForegroundColor Yellow
}

Pop-Location

Write-Host ""

# ========== INFORMACIÓN FINAL ==========

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  ✅ SETUP COMPLETADO                   " -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

Write-Host "📋 Próximos pasos:" -ForegroundColor Yellow
Write-Host ""
Write-Host "1. Ejecuta la base de datos:" -ForegroundColor Cyan
Write-Host "   • Abre SQL Server Management Studio (SSMS)" -ForegroundColor White
Write-Host "   • Ejecuta el script: ScritoParaBaseDeDatosGranFortuna.sql" -ForegroundColor White
Write-Host ""

Write-Host "2. Inicia el Backend (Terminal 1):" -ForegroundColor Cyan
Write-Host "   cd .\APIGranFortuna\GranFortuna.API" -ForegroundColor White
Write-Host "   dotnet run" -ForegroundColor White
Write-Host ""

Write-Host "3. Inicia el Frontend (Terminal 2):" -ForegroundColor Cyan
Write-Host "   cd .\gran-fortuma-app" -ForegroundColor White
Write-Host "   npm start" -ForegroundColor White
Write-Host ""

Write-Host "4. Abre el navegador:" -ForegroundColor Cyan
Write-Host "   http://localhost:4200" -ForegroundColor White
Write-Host ""

Write-Host "📚 Consulta GUIA_RAPIDA.md para más detalles" -ForegroundColor Green
Write-Host ""
```

---

## 🚀 Cómo Usar el Script

### En Windows PowerShell:

1. **Abre PowerShell como Administrador**
   - Presiona Windows + R
   - Escribe: `powershell`
   - Presiona Ctrl+Shift+Enter (para ejecutar como Admin)

2. **Navega a la carpeta del proyecto**
   ```powershell
   cd C:\Users\USUARIO\Desktop\vivero_verde_vida\fortuna-app
   ```

3. **Ejecuta el script**
   ```powershell
   .\setup.ps1
   ```

4. **Si ves un error de permisos**, ejecuta primero:
   ```powershell
   Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
   ```

   Luego intenta de nuevo.

---

## 📊 Script Alternativo para Batch (CMD)

Si prefieres usar Batch (Command Prompt), crea un archivo `setup.bat`:

```batch
@echo off
REM ========================================
REM SETUP AUTOMÁTICO - GRAN FORTUNA
REM ========================================

echo.
echo ========================================
echo   SETUP AUTOMÁTICO - GRAN FORTUNA      
echo ========================================
echo.

REM Verificar Node.js
echo Verificando Node.js...
node --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ❌ Node.js no encontrado
    echo Por favor instala: https://nodejs.org/
    pause
    exit /b 1
)
echo ✅ Node.js encontrado

REM Verificar .NET
echo.
echo Verificando .NET SDK...
dotnet --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ❌ .NET SDK no encontrado
    echo Por favor instala: https://dotnet.microsoft.com/download
    pause
    exit /b 1
)
echo ✅ .NET SDK encontrado

REM Restaurar Backend
echo.
echo Restaurando dependencias del Backend...
cd APIGranFortuna\GranFortuna.API
dotnet restore
cd ..\..\

REM Instalar Frontend
echo.
echo Instalando dependencias del Frontend...
cd gran-fortuma-app
npm install
cd ..

echo.
echo ========================================
echo ✅ SETUP COMPLETADO
echo ========================================
echo.
echo Próximos pasos:
echo 1. Ejecuta la base de datos (SSMS)
echo 2. Terminal 1: cd APIGranFortuna\GranFortuna.API ^&^& dotnet run
echo 3. Terminal 2: cd gran-fortuma-app ^&^& npm start
echo 4. Navegador: http://localhost:4200
echo.
pause
```

---

## 🐞 Troubleshooting del Script

### Error: "cannot be loaded because running scripts is disabled"

**Solución:**
```powershell
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
```

### Error: "dotnet command not found"

**Solución:**
- Reinicia PowerShell después de instalar .NET SDK
- O añade .NET a tu PATH manualmente

### Error: "npm command not found"

**Solución:**
- Reinicia PowerShell después de instalar Node.js
- O instala Node.js nuevamente

---

## 📝 Script para Limpiar el Proyecto

Si necesitas limpiar todo y empezar de cero, crea `clean.ps1`:

```powershell
Write-Host "🧹 Limpiando proyecto..." -ForegroundColor Yellow

# Limpiar Backend
Write-Host "   Backend..." -ForegroundColor Cyan
cd APIGranFortuna
dotnet clean
Remove-Item -Recurse -Force bin, obj -ErrorAction SilentlyContinue
cd ..

# Limpiar Frontend
Write-Host "   Frontend..." -ForegroundColor Cyan
cd gran-fortuma-app
Remove-Item -Recurse -Force node_modules, .angular -ErrorAction SilentlyContinue
Remove-Item -Force package-lock.json -ErrorAction SilentlyContinue
cd ..

Write-Host "✅ Limpieza completada" -ForegroundColor Green
```

---

## 🔧 Script para Verificar Puerto Disponible

Si necesitas verificar si los puertos están disponibles:

```powershell
Write-Host "🔍 Verificando puertos..." -ForegroundColor Yellow

$ports = @(4200, 5245)

foreach ($port in $ports) {
    $process = Get-Process -ErrorAction SilentlyContinue | Where-Object { $_.Handle -like "*:$port" }
    
    if ($process) {
        Write-Host "❌ Puerto $port ESTÁ EN USO" -ForegroundColor Red
        Write-Host "   Proceso: $($process.Name)" -ForegroundColor Yellow
    } else {
        Write-Host "✅ Puerto $port DISPONIBLE" -ForegroundColor Green
    }
}
```

---

## ⚙️ Variables de Entorno (Opcional)

Si necesitas variables de entorno, crea un archivo `.env` en las carpetas del backend y frontend.

### En `APIGranFortuna/GranFortuna.API/.env`:
```
DATABASE_SERVER=(local)
DATABASE_NAME=GranFortuna
DATABASE_TRUSTED_CONNECTION=true
JWT_SECRET=EstaEsMiClaveSuperSecretaParaJWTGranFortuna2024!
JWT_EXPIRATION=60
```

### En `gran-fortuma-app/.env`:
```
NG_APP_API_URL=http://localhost:5245
NG_APP_API_TIMEOUT=30000
```

---

## 📋 Checklist de Automatización

- [ ] Guardaste `setup.ps1` en la raíz del proyecto
- [ ] Ejecutaste como Administrador en PowerShell
- [ ] Las dependencias se instalaron correctamente
- [ ] No hay mensajes de error en rojo
- [ ] Viste "✅ SETUP COMPLETADO" al final

✅ Si todo está bien, ¡pasa a ejecutar Backend y Frontend!

**Siguiente paso:** Ejecuta `GUIA_RAPIDA.md`
