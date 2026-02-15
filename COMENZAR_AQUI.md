# 📚 ÍNDICE DE DOCUMENTACIÓN - GRAN FORTUNA

**Bienvenido al Proyecto Gran Fortuna**

---

## 🎯 ¿Por dónde empiezo?

Elige tu ruta según tu experiencia:

### 🟢 **Soy completamente nuevo en esto**
👉 **Lee primero**: [MANUAL_INSTALACION_COMPLETO.md](MANUAL_INSTALACION_COMPLETO.md)
- Explicación detallada de cada paso
- Instalación de herramientas desde cero
- Troubleshooting completo
- ⏱️ Tiempo estimado: 1-2 horas

### 🟡 **Ya tengo las herramientas instaladas**
👉 **Lee primero**: [GUIA_RAPIDA.md](GUIA_RAPIDA.md)
- Pasos esenciales solamente
- Checklist rápido
- URLs clave
- ⏱️ Tiempo estimado: 5-10 minutos

### 🔵 **Quiero automatizar todo**
👉 **Lee primero**: [SCRIPTS_AUTOMATIZACION.md](SCRIPTS_AUTOMATIZACION.md)
- Scripts PowerShell/Batch
- Automatización de setup
- ⏱️ Tiempo estimado: 5 minutos (ejecución)

### 🔴 **Tengo un caso especial**
👉 **Lee primero**: [CONFIGURACION_AVANZADA.md](CONFIGURACION_AVANZADA.md)
- SQL Server remoto/en red
- Security & JWT
- Datos de prueba
- Deploy a producción
- ⏱️ Consulta según necesites

---

## 📋 Estructura del Documento

```
✅ MANUAL_INSTALACION_COMPLETO.md
   ├─ Requisitos del Sistema
   ├─ Instalación de Herramientas Paso a Paso
   ├─ Configuración de Base de Datos
   ├─ Configuración del Backend (.NET)
   ├─ Configuración del Frontend (Angular)
   ├─ Ejecución de la Aplicación
   ├─ Creación del Primer Usuario
   ├─ Verificación
   └─ Troubleshooting (12 problemas comunes)

✅ GUIA_RAPIDA.md
   ├─ 5 Pasos Esenciales
   ├─ Resumen de Carpetas
   ├─ URLs Principales
   ├─ Quick Fix para Errores
   └─ Checklist Final

✅ SCRIPTS_AUTOMATIZACION.md
   ├─ Script PowerShell Completo
   ├─ Script Batch
   ├─ Cómo Usar los Scripts
   ├─ Troubleshooting de Scripts
   ├─ Scripts Adicionales (Clean, Port Check)
   └─ Variables de Entorno

✅ CONFIGURACION_AVANZADA.md
   ├─ Diferentes Escenarios de BD
   ├─ Seguridad JWT
   ├─ User Secrets
   ├─ CORS Configuration
   ├─ Migraciones Entity Framework
   ├─ Datos de Prueba
   ├─ Performance & Optimization
   └─ Deploy a Producción

📄 DOCUMENTACION.md
   └─ Arquitectura General del Proyecto

📄 README.md
   └─ Información adicional del Frontend
```

---

## 🚀 Quick Start (5 Minutos)

Si simplemente quieres que funcione YA:

```bash
# Terminal 1: Setup Automático
.\setup.ps1

# Terminal 2: Backend
cd APIGranFortuna\GranFortuna.API
dotnet run

# Terminal 3: Frontend
cd gran-fortuma-app
npm start
```

Luego abre: `http://localhost:4200`

---

## 📞 Documentos por Tema

### 🔧 Instalación y Setup
- [MANUAL_INSTALACION_COMPLETO.md](MANUAL_INSTALACION_COMPLETO.md) - Secciones 1-4
- [GUIA_RAPIDA.md](GUIA_RAPIDA.md) - Pasos 1-4
- [SCRIPTS_AUTOMATIZACION.md](SCRIPTS_AUTOMATIZACION.md) - Toda la sección

### 💾 Base de Datos
- [MANUAL_INSTALACION_COMPLETO.md](MANUAL_INSTALACION_COMPLETO.md) - Sección 3
- [CONFIGURACION_AVANZADA.md](CONFIGURACION_AVANZADA.md) - Secciones 1-3

### 🔐 Seguridad y Credenciales
- [MANUAL_INSTALACION_COMPLETO.md](MANUAL_INSTALACION_COMPLETO.md) - Usuario Admin
- [CONFIGURACION_AVANZADA.md](CONFIGURACION_AVANZADA.md) - JWT, User Secrets

### ▶️ Ejecutar la Aplicación
- [MANUAL_INSTALACION_COMPLETO.md](MANUAL_INSTALACION_COMPLETO.md) - Sección 6
- [GUIA_RAPIDA.md](GUIA_RAPIDA.md) - Pasos 3-5

### 🐛 Problemas
- [MANUAL_INSTALACION_COMPLETO.md](MANUAL_INSTALACION_COMPLETO.md) - Sección 9 (12 problemas)
- [GUIA_RAPIDA.md](GUIA_RAPIDA.md) - Quick Fix

### 📦 Desarrollo Avanzado
- [CONFIGURACION_AVANZADA.md](CONFIGURACION_AVANZADA.md) - Migraciones, Testing, Performance
- [DOCUMENTACION.md](DOCUMENTACION.md) - Arquitectura

---

## ⏱️ Timeline Típico

| Paso | Tiempo | Documento |
|------|--------|-----------|
| Instalar Node.js | 10 min | Manual 1 |
| Instalar .NET 8 | 10 min | Manual 1 |
| Instalar SQL Server | 15 min | Manual 1 |
| Crear BD | 5 min | Manual/Guía |
| Setup Backend | 10 min | Scripts o Manual |
| Setup Frontend | 5 min | Scripts o Manual |
| Crear usuario | 2 min | Manual/Guía |
| **TOTAL** | **~50 min** | - |

*Con script automático: ~20 minutos*

---

## ✨ Archivos en el Proyecto

```
fortuna-app/
├── 📄 DOCUMENTACION.md                          ← Arquitectura del proyecto
├── 📄 MANUAL_INSTALACION_COMPLETO.md            ← 👈 EMPIEZA AQUÍ
├── 📄 GUIA_RAPIDA.md                            ← Si ya sabes lo básico
├── 📄 SCRIPTS_AUTOMATIZACION.md                 ← Automatización
├── 📄 CONFIGURACION_AVANZADA.md                 ← Casos especiales
├── 📄 README.md                                 ← Info general
│
├── ScritoParaBaseDeDatosGranFortuna.sql         ← Script SQL
│
├── APIGranFortuna/                              ← Backend (.NET)
│   ├── APIGranFortuna.sln                       ← Solución Visual Studio
│   └── GranFortuna.API/
│       ├── appsettings.json                     ← Configuración
│       ├── Program.cs                           ← Entrada
│       └── Controllers/                         ← Endpoints
│
└── gran-fortuma-app/                            ← Frontend (Angular)
    ├── package.json                             ← Dependencias
    ├── angular.json                             ← Config Angular
    └── src/
        └── app/                                 ← Código Angular
```

---

## 🎓 Recomendación de Lectura

### Primer Día:
1. Lee esta página (que estás leyendo ahora) ✓
2. Lee [MANUAL_INSTALACION_COMPLETO.md](MANUAL_INSTALACION_COMPLETO.md) (Secciones 1-4)
3. Instala las herramientas
4. Encender la aplicación

### Segundo Día:
1. Explora la UI de la aplicación
2. Lee [DOCUMENTACION.md](DOCUMENTACION.md) - Arquitectura
3. Busca el código en VS Code
4. Lee [CONFIGURACION_AVANZADA.md](CONFIGURACION_AVANZADA.md) si necesitas customizar

### Día 3+:
1. Modifica código según necesites
2. Consulta documentación oficial:
   - .NET: https://learn.microsoft.com/dotnet/
   - Angular: https://angular.io/
   - SQL Server: https://learn.microsoft.com/sql/

---

## 🆘 Problema? Aquí están las Soluciones

### "No funciona nada"
👉 [MANUAL_INSTALACION_COMPLETO.md - Sección 9](MANUAL_INSTALACION_COMPLETO.md#solución-de-problemas-troubleshooting)

### "¿Por dónde empiezo?"
👉 Esta página (la estás leyendo)

### "Quiero correr todo rápido"
👉 [GUIA_RAPIDA.md](GUIA_RAPIDA.md)

### "Tengo SQL Server remoto"
👉 [CONFIGURACION_AVANZADA.md - Sección 1.3](CONFIGURACION_AVANZADA.md#escenario-3-sql-server-en-red)

### "¿Cómo cambio la contraseña JWT?"
👉 [CONFIGURACION_AVANZADA.md - Sección 2](CONFIGURACION_AVANZADA.md#-seguridad---jwt-configuration)

### "Quiero agregar datos a la BD"
👉 [CONFIGURACION_AVANZADA.md - Sección 7](CONFIGURACION_AVANZADA.md#-datos-de-prueba)

---

## 📱 Recursos Externos

### Herramientas a Descargar:
- **Node.js**: https://nodejs.org/ (LTS recomendado)
- **.NET SDK**: https://dotnet.microsoft.com/download
- **SQL Server Express**: https://www.microsoft.com/sql-server/sql-server-downloads
- **SQL Server Management Studio**: https://learn.microsoft.com/sql/ssms/
- **Visual Studio Code**: https://code.visualstudio.com/

### Documentación:
- **.NET 8**: https://learn.microsoft.com/dotnet/
- **Entity Framework Core**: https://learn.microsoft.com/ef/core/
- **Angular 18**: https://angular.io/docs
- **TypeScript**: https://www.typescriptlang.org/docs/
- **SQL Server**: https://learn.microsoft.com/sql/

### Comunidades:
- Stack Overflow: https://stackoverflow.com/
- Reddit: r/dotnet, r/Angular
- GitHub Discussions: [Tu repositorio]

---

## ✅ Pre-Requisitos Checklist

Antes de empezar, asegúrate de tener:

- [ ] Windows/Mac/Linux (cualquiera sirve)
- [ ] 8 GB RAM mínimo
- [ ] 10 GB espacio en disco libre
- [ ] Conexión a Internet
- [ ] Un editor (VS Code recomendado)
- [ ] Ganas de aprender 😊

---

## 🎯 Próximos Pasos

### Opción 1: Soy novato
```
1. Lee: MANUAL_INSTALACION_COMPLETO.md
2. Instala herramientas
3. Ejecuta la app
4. Explora el código
```

### Opción 2: Tengo experiencia
```
1. Lee: GUIA_RAPIDA.md
2. Ejecuta: .\setup.ps1
3. Inicia Backend y Frontend
4. Explora el código
```

### Opción 3: Quiero entender la Arquitectura
```
1. Lee: DOCUMENTACION.md
2. Luego: MANUAL_INSTALACION_COMPLETO.md
3. Investiga: Carpetas GranFortuna.* en el código
```

---

## 💡 Tips & Tricks

✨ **Guardar cambios automáticamente en Angular**:
```bash
ng serve --poll=2000
```

✨ **Ejecutar SQL Queries directamente**:
```bash
sqlcmd -S (local)\SQLEXPRESS -Q "SELECT * FROM GranFortuna.dbo.Usuarios"
```

✨ **Ver qué puertos están en uso**:
```bash
# Windows
netstat -ano | findstr :5245

# Mac/Linux
lsof -i :5245
```

✨ **Resetear la BD**:
```bash
# En SSMS
USE master;
ALTER DATABASE GranFortuna SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
DROP DATABASE GranFortuna;
-- Luego ejecuta el script SQL nuevamente
```

---

## 🎉 ¡Listo para Empezar!

**Recomendación Final**: 
- Si es tu primer día con el proyecto, lee [MANUAL_INSTALACION_COMPLETO.md](MANUAL_INSTALACION_COMPLETO.md)
- Si ya tienes experiencia, usa [GUIA_RAPIDA.md](GUIA_RAPIDA.md)

**¡Que disfrutes el desarrollo! 🚀**

---

*Última actualización: Febrero 2026*  
*Versión: 1.0*

<hr/>

**Preguntas?** Consulta la sección de Troubleshooting del Manual.  
**¿Documento incompleto?** Añade tu pregunta para la siguiente versión.
