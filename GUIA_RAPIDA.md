# ⚡ GUÍA RÁPIDA - PASOS ESENCIALES

**Para cuando ya tienes las herramientas instaladas y solo necesitas ejecutar la app**

---

## 🚀 Inicia Aquí (5 minutos)

### 1️⃣ Prepara la Base de Datos
```bash
# Abre SQL Server Management Studio (SSMS)
# Ejecuta el script: ScritoParaBaseDeDatosGranFortuna.sql
# Clic derecho > New Query > Pega el contenido > F5
```

### 2️⃣ Crea tu Primer Usuario

En SSMS, ejecuta esto:
```sql
INSERT INTO Usuarios (Nombre, Email, PasswordHash, Rol, Activo) 
VALUES ('Mi Nombre', 'miemail@ejemplo.com', 'micontraseña', 'Administrador', 1);
```

### 3️⃣ Inicia el Backend

En Terminal 1:
```bash
cd APIGranFortuna/GranFortuna.API
dotnet run
```

**Espera hasta ver**: `Now listening on: http://localhost:5245`

### 4️⃣ Inicia el Frontend

En Terminal 2:
```bash
cd gran-fortuma-app
npm install  # Solo la primera vez
npm start
```

**Espera hasta ver**: `Application running on: http://localhost:4200/`

### 5️⃣ Abre en el Navegador

```
http://localhost:4200
```

**Login con:**
- Email: `miemail@ejemplo.com`
- Contraseña: `micontraseña`

---

## 📋 Resumen de Carpetas Importantes

```
fortuna-app/
├── APIGranFortuna/              ← BACKEND (.NET)
│   └── GranFortuna.API/
│       ├── appsettings.json     ← Configuración base de datos
│       └── Program.cs
│
├── gran-fortuma-app/            ← FRONTEND (Angular)  
│   ├── package.json
│   └── src/
│
└── ScritoParaBaseDeDatosGranFortuna.sql  ← Script BD
```

---

## 🔗 URLs Principales

| Aplicación | URL | Puerto |
|------------|-----|--------|
| Frontend | http://localhost:4200 | 4200 |
| Backend API | http://localhost:5245 | 5245 |
| API Docs | http://localhost:5245/swagger | 5245 |
| BD Server | (local)\SQLEXPRESS | - |

---

## ❌ Si algo falla

| Error | Comando de Prueba |
|-------|-------------------|
| Node no funciona | `node --version` |
| .NET no funciona | `dotnet --version` |
| npm install falla | `npm cache clean --force && npm install` |
| Puerto ocupado | `Ctrl+C` en la terminal → Intenta de nuevo |
| Cambios no se ven | Recarga: `Ctrl+Shift+R` en navegador |

---

## 🎯 Checklist Final

- [ ] SQL Server corriendo
- [ ] BD `GranFortuna` creada  
- [ ] Usuario creado (INSERT en Usuarios)
- [ ] Terminal 1: Backend corriendo en 5245
- [ ] Terminal 2: Frontend corriendo en 4200
- [ ] Navegador: http://localhost:4200 carga
- [ ] Login funciona

✅ **Si todo está ✓, ¡estás listo para usar la app!**

---

## 📞 Próximos Pasos

- Lee el archivo MANUAL_INSTALACION_COMPLETO.md para más detalles
- Explora la aplicación en http://localhost:4200
- Abre el código en VS Code para hacer cambios
- Consulta DOCUMENTACION.md para entender la arquitectura

**¡Happy Coding! 🚀**
