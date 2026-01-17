# 🧪 GUÍA DE DEPLOYMENT EN QA (PBAQATS)

## 📋 Resumen

**Objetivo:** Probar el fix de `sp_getapplock` en ambiente de pruebas (PBAQATS) antes de desplegar en producción (GTS)

**Fecha:** 2025-10-30
**Base de datos QA:** PBAQATS
**Base de datos PRODUCCIÓN:** GTS (se desplegará DESPUÉS de validar en QA)

---

## ⚠️ IMPORTANTE

- ✅ **SÍ ejecutar** en PBAQATS primero (ambiente de pruebas)
- ❌ **NO ejecutar** en GTS hasta validar en QA
- 📝 Los scripts QA tienen sufijo `_PBAQATS.sql`
- 📝 Los scripts de producción NO tienen sufijo (se usan después)

---

## 🎯 PROCESO DE DEPLOYMENT EN QA

### **PASO 1: Conectar a Base de Datos de QA** 🔌

```
Servidor: [Tu servidor de QA]
Base de datos: PBAQATS
Autenticación: [Tus credenciales de QA]
```

**Verificar conexión:**
```sql
SELECT DB_NAME() as BaseDatos;
-- Debe retornar: PBAQATS
```

---

### **PASO 2: Ejecutar Deployment en QA** 🚀

**Archivo:** `DEPLOYMENT_FIX_APPLOCK_PBAQATS.sql`

1. Abrir SQL Server Management Studio (SSMS)
2. Conectar a servidor de QA
3. Abrir archivo: `DEPLOYMENT_FIX_APPLOCK_PBAQATS.sql`
4. **Verificar** que dice `USE [PBAQATS]` en la línea 11
5. Ejecutar (F5)

**Tiempo estimado:** 10-20 segundos

**Resultado esperado:**
```
✅ Tabla de backup creada/verificada: GTS_PRC_GuardarFactura_BACKUP_QA
✅ Backup guardado en GTS_PRC_GuardarFactura_BACKUP_QA
✅ FIX APPLOCK aplicado exitosamente
✅ SP contiene sp_getapplock (FIX aplicado correctamente)
✅ SP contiene sp_releaseapplock
✅ Deployment exitoso
```

**Si hay errores:**
- ⚠️ NO continuar
- ⚠️ Revisar mensajes de error
- ⚠️ Verificar permisos en base de datos

---

### **PASO 3: Validar Deployment en QA** ✅

**Archivo:** `VALIDACION_FIX_APPLOCK_PBAQATS.sql`

1. Abrir archivo: `VALIDACION_FIX_APPLOCK_PBAQATS.sql`
2. **Verificar** que dice `USE [PBAQATS]` en la línea 9
3. Ejecutar (F5)

**Tiempo estimado:** 30-40 segundos

**Resultado esperado (7 tests):**
```
✅ TEST 1: SP tiene sp_getapplock
✅ TEST 2: INSERT simple funciona
✅ TEST 3: UPDATE (reintento) funciona
✅ TEST 4: RECHAZO (UUID con SAP) funciona
✅ TEST 5: Concurrencia simulada
✅ TEST 6: Limpieza de datos de prueba
✅ TEST 7: Query para monitoreo
```

**Criterio de éxito:** TODOS los tests deben pasar (7/7)

**Si algún test falla:**
- ❌ NO desplegar en producción
- 🔍 Investigar causa del fallo
- 🔧 Corregir y volver a ejecutar

---

### **PASO 4: Prueba Manual en QA (Opcional pero Recomendado)** 🧪

**Objetivo:** Simular el escenario real de doble-click

**Procedimiento:**

1. **Abrir aplicación en QA**
2. **Cargar una factura XML** (cualquier factura válida)
3. **Hacer doble-click rápido en botón "Guardar"**
4. **Verificar que se crea solo 1 registro:**

```sql
-- Ejecutar después de la prueba manual
SELECT Uuid, COUNT(*) as Total
FROM [PBAQATS].[dbo].[gts_pp_Facturas]
WHERE FechaCompracion > DATEADD(MINUTE, -5, GETDATE())
GROUP BY Uuid
HAVING COUNT(*) > 1;

-- Esperado: (0 rows)
```

**Si retorna filas:**
- ⚠️ Hay duplicados en QA
- ⚠️ El fix NO está funcionando
- ⚠️ NO desplegar en producción

**Si retorna 0 filas:**
- ✅ El fix funciona correctamente
- ✅ Listo para producción

---

## 📊 Checklist de Validación QA

### **Pre-Deployment**
- [ ] Conectado a base de datos PBAQATS (NO GTS)
- [ ] Backup de base de datos QA (opcional pero recomendado)
- [ ] Scripts `_PBAQATS.sql` descargados y revisados

### **Deployment**
- [ ] ✅ Ejecutar `DEPLOYMENT_FIX_APPLOCK_PBAQATS.sql`
- [ ] ✅ Verificar mensajes de éxito
- [ ] ✅ Backup del SP guardado en `GTS_PRC_GuardarFactura_BACKUP_QA`

### **Validación Automática**
- [ ] ✅ Ejecutar `VALIDACION_FIX_APPLOCK_PBAQATS.sql`
- [ ] ✅ TEST 1: SP tiene sp_getapplock (Pasó)
- [ ] ✅ TEST 2: INSERT simple (Pasó)
- [ ] ✅ TEST 3: UPDATE reintento (Pasó)
- [ ] ✅ TEST 4: RECHAZO UUID con SAP (Pasó)
- [ ] ✅ TEST 5: Concurrencia simulada (Pasó)
- [ ] ✅ TEST 6: Limpieza (Pasó)
- [ ] ✅ TEST 7: Query monitoreo (Pasó)

### **Validación Manual (Opcional)**
- [ ] Prueba de doble-click en aplicación QA
- [ ] Verificación de duplicados: 0 encontrados
- [ ] Funcionalidad normal: Facturas se guardan correctamente

---

## ✅ CRITERIOS PARA APROBAR DEPLOYMENT A PRODUCCIÓN

**Todos los siguientes deben cumplirse:**

1. ✅ **Deployment exitoso en QA**
   - Todos los mensajes de éxito
   - SP modificado correctamente

2. ✅ **Validación automática exitosa**
   - 7/7 tests pasaron
   - Sin errores ni advertencias

3. ✅ **Validación manual exitosa** (si se ejecutó)
   - Sin duplicados generados
   - Funcionalidad normal preservada

4. ✅ **Sin efectos secundarios**
   - No hay errores en logs
   - No hay timeouts reportados
   - Performance aceptable

**Si TODOS se cumplen:**
- ✅ **LISTO PARA PRODUCCIÓN**
- ✅ Proceder con `DEPLOYMENT_FIX_APPLOCK.sql` en GTS

**Si ALGUNO falla:**
- ❌ **NO DESPLEGAR EN PRODUCCIÓN**
- 🔍 Investigar causa raíz
- 🔧 Corregir y volver a validar en QA

---

## 🚀 DESPUÉS DE VALIDAR EN QA

### **Si todo es exitoso:**

1. **Desplegar en producción (GTS):**
   - Usar archivo: `DEPLOYMENT_FIX_APPLOCK.sql` (SIN sufijo `_PBAQATS`)
   - Ejecutar en base de datos **GTS** (NO PBAQATS)
   - Validar con: `VALIDACION_FIX_APPLOCK.sql`

2. **Monitorear producción:**
   - Primeras 4 horas: Cada 1 hora
   - Primeras 24 horas: Cada 4-6 horas
   - Primeras 48 horas: Cada 8-12 horas

3. **Query de monitoreo:**
```sql
-- Ejecutar en GTS después del deployment
SELECT Uuid, COUNT(*) as Total, MAX(FechaCompracion) as Ultima
FROM [GTS].[dbo].[gts_pp_Facturas]
WHERE FechaCompracion > '[FECHA_DEPLOYMENT_GTS]'
GROUP BY Uuid
HAVING COUNT(*) > 1
ORDER BY Total DESC;

-- Esperado: (0 rows)
```

---

## 🔧 Rollback en QA (si es necesario)

**Si algo sale mal en QA:**

```sql
USE [PBAQATS]
GO

-- Ver backups disponibles
SELECT BackupId, BackupDate, BackupReason
FROM [dbo].[GTS_PRC_GuardarFactura_BACKUP_QA]
ORDER BY BackupDate DESC;

-- Restaurar último backup
DECLARE @SPDefinition NVARCHAR(MAX);
SELECT TOP 1 @SPDefinition = SPDefinition
FROM [dbo].[GTS_PRC_GuardarFactura_BACKUP_QA]
ORDER BY BackupDate DESC;

EXEC sp_executesql @SPDefinition;
GO

-- Verificar restauración
SELECT OBJECT_DEFINITION(OBJECT_ID('[dbo].[GTS_PRC_GuardarFactura]'));
```

---

## 📞 Soporte

**Si hay problemas durante QA:**

1. **Revisar mensajes de error** en la salida del script
2. **Verificar logs de SQL Server** en QA
3. **Ejecutar rollback** si es necesario (ver sección anterior)
4. **Documentar el problema** para análisis
5. **NO desplegar en producción** hasta resolver

---

## 📚 Archivos de Referencia

### **Scripts de QA (PBAQATS):**
- `DEPLOYMENT_FIX_APPLOCK_PBAQATS.sql` - Deployment en QA
- `VALIDACION_FIX_APPLOCK_PBAQATS.sql` - Validación en QA
- `README_QA_DEPLOYMENT.md` - Esta guía

### **Scripts de Producción (GTS) - Usar DESPUÉS:**
- `DEPLOYMENT_FIX_APPLOCK.sql` - Deployment en producción
- `VALIDACION_FIX_APPLOCK.sql` - Validación en producción
- `README_FIX_APPLOCK.md` - Guía completa de producción

### **Documentación Técnica:**
- `EXPLICACION_FIX_APPLOCK.md` - Explicación técnica completa
- `VALIDAR_HIPOTESIS_7_DUPLICADOS.sql` - Análisis del problema
- `ANALISIS_DUPLICADOS_ORDENES.sql` - Análisis de órdenes

---

## 🎯 Resumen del Flujo

```
1. QA (PBAQATS) - PRIMERO
   ├── DEPLOYMENT_FIX_APPLOCK_PBAQATS.sql
   ├── VALIDACION_FIX_APPLOCK_PBAQATS.sql
   └── Validación manual (opcional)
       └── ✅ TODOS LOS TESTS PASARON
           │
           ↓
2. PRODUCCIÓN (GTS) - DESPUÉS
   ├── DEPLOYMENT_FIX_APPLOCK.sql
   ├── VALIDACION_FIX_APPLOCK.sql
   └── Monitoreo 24-48 horas
       └── ✅ SIN DUPLICADOS NUEVOS
           │
           ↓
3. ÉXITO 🎉
   └── Fix deployado y validado
```

---

**Última actualización:** 2025-10-30
**Autor:** Cristhian
**Estado:** 🧪 LISTO PARA PRUEBAS EN QA
**Prioridad:** 🔴 CRÍTICO

---

## 🚦 ESTADO ACTUAL

🟡 **PENDIENTE:** Deployment en QA (PBAQATS)
⚪ **PENDIENTE:** Validación en QA
⚪ **PENDIENTE:** Deployment en producción (GTS)

**Próximo paso:** Ejecutar `DEPLOYMENT_FIX_APPLOCK_PBAQATS.sql` en base de datos PBAQATS
