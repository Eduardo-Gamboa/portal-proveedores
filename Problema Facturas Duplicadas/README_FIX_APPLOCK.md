# 🚀 FIX CRÍTICO: Prevenir Duplicados con sp_getapplock

## 📋 Resumen Ejecutivo

**Fecha:** 2025-10-30
**Problema:** SP UPSERT deployado ayer NO previene duplicados en UUIDs nuevos
**Causa raíz:** `UPDLOCK, HOLDLOCK` solo funciona en filas existentes
**Solución:** `sp_getapplock` - Lock a nivel de aplicación por UUID
**Estado:** ✅ LISTO PARA DEPLOYMENT

---

## 🔴 Problema Crítico Identificado

### **Evidencia:**
```
5 UUIDs con duplicados POST-DEPLOYMENT (2025-10-29 17:15 - 2025-10-30 08:34)
21 registros duplicados totales
TODOS con 0 segundos de diferencia (concurrencia extrema)
TODOS con múltiples IDs (INSERTs duplicados)
```

### **Peor caso:**
```
UUID: aff9e613-12aa-483c-9ea9-b2d581c8a294
- 7 copias creadas EXACTAMENTE al mismo tiempo
- IDs: 8440, 8457, 8460, 8656, 8913, 9272, 9457
- FechaCompracion: 2025-10-30 08:11:51.437 (todas iguales)
```

---

## ✅ Solución: sp_getapplock

### **¿Cómo funciona?**

```sql
-- Lock EXCLUSIVO por UUID
EXEC sp_getapplock @Resource = 'GTS_Factura_' + @UUID

-- Solo UN thread puede ejecutar el código por UUID
-- Otros threads ESPERAN hasta que se libere el lock

-- Permite concurrencia entre UUIDs diferentes
Usuario A (UUID_A) → Lock 'GTS_Factura_UUID_A' → Ejecuta en paralelo
Usuario B (UUID_B) → Lock 'GTS_Factura_UUID_B' → Ejecuta en paralelo
Usuario C (UUID_C) → Lock 'GTS_Factura_UUID_C' → Ejecuta en paralelo
```

### **Beneficios:**
- ✅ Previene duplicados en UUIDs nuevos
- ✅ Permite concurrencia multi-usuario
- ✅ Lock granular (por UUID, no por tabla)
- ✅ Timeout configurable (30 segundos)
- ✅ Mantiene funcionalidad UPSERT existente

---

## 📂 Archivos Creados

| Archivo | Descripción | Orden |
|---------|-------------|-------|
| **EXPLICACION_FIX_APPLOCK.md** | 📖 Documentación técnica completa | Leer primero |
| **DEPLOYMENT_FIX_APPLOCK.sql** | 🚀 Script de deployment a producción | **1° EJECUTAR** |
| **VALIDACION_FIX_APPLOCK.sql** | ✅ Script de validación (6 tests) | **2° EJECUTAR** |
| **GTS_PRC_GuardarFactura_FIX_APPLOCK.sql** | 📄 SP completo (referencia) | Solo consulta |
| **README_FIX_APPLOCK.md** | 📋 Este archivo | Índice |

---

## 🎯 PROCESO DE DEPLOYMENT

### **Pre-requisitos:**
- [ ] Backup completo de base de datos GTS
- [ ] Acceso a SQL Server Management Studio
- [ ] Credenciales de administrador de BD
- [ ] Notificar a usuarios (opcional)

---

### **PASO 1: Ejecutar Deployment** 🚀

```sql
-- Abrir SSMS → Conectar a servidor de producción
-- Abrir archivo: DEPLOYMENT_FIX_APPLOCK.sql
-- Ejecutar (F5)
```

**Qué hace:**
1. ✅ Guarda backup del SP en tabla `GTS_PRC_GuardarFactura_BACKUP`
2. ✅ Aplica fix con sp_getapplock
3. ✅ Verifica que se aplicó correctamente

**Tiempo estimado:** 10-20 segundos

**Resultado esperado:**
```
✅ Backup guardado
✅ FIX APPLOCK aplicado
✅ SP contiene sp_getapplock (FIX aplicado correctamente)
✅ Modificado recientemente
```

---

### **PASO 2: Validar Deployment** ✅

```sql
-- Abrir archivo: VALIDACION_FIX_APPLOCK.sql
-- Ejecutar (F5)
```

**Qué hace:**
1. ✅ **TEST 1:** Verifica que SP tiene sp_getapplock
2. ✅ **TEST 2:** Prueba INSERT simple
3. ✅ **TEST 3:** Prueba UPDATE (reintento)
4. ✅ **TEST 4:** Prueba RECHAZO (UUID con SAP)
5. ✅ **TEST 5:** Limpia datos de prueba
6. ✅ **TEST 6:** Genera query para monitoreo

**Tiempo estimado:** 30 segundos

**Resultado esperado:**
```
✅ TEST 1: SP tiene sp_getapplock
✅ TEST 2: INSERT simple funciona
✅ TEST 3: UPDATE (reintento) funciona
✅ TEST 4: RECHAZO (UUID con SAP) funciona
✅ TEST 5: Limpieza de datos de prueba
✅ TEST 6: Query para verificar duplicados futuros
```

---

### **PASO 3: Monitoreo Post-Deployment** 📊

**Durante las primeras 24-48 horas:**

```sql
-- Ejecutar cada 6-8 horas para verificar que NO se generen duplicados:

SELECT Uuid, COUNT(*) as Total, MAX(FechaCompracion) as Ultima
FROM [dbo].[gts_pp_Facturas]
WHERE FechaCompracion > '2025-10-30 [HORA_DEL_DEPLOYMENT]'
GROUP BY Uuid
HAVING COUNT(*) > 1
ORDER BY Total DESC;

-- Resultado esperado: (0 rows)
```

**Si retorna filas:**
- ⚠️ Aún hay duplicados → Revisar logs de SQL Server
- ⚠️ Verificar si hay errores de timeout

---

## 📊 Comparación: Antes vs Después

| Escenario | Versión Original | Versión UPSERT | Versión APPLOCK |
|-----------|------------------|----------------|-----------------|
| **UUID nuevo + double-click** | ❌ 7 duplicados | ❌ 7 duplicados | ✅ 1 registro |
| **Reintentos UUID existente** | ❌ Duplica | ✅ UPDATE | ✅ UPDATE |
| **UUID ya en SAP** | ❌ Duplica | ✅ Rechaza | ✅ Rechaza |
| **Multi-usuario concurrente** | ✅ Permite | ✅ Permite | ✅ Permite |
| **Performance** | ~10ms | ~40ms | ~50ms |

---

## ⚡ Impacto en Performance

- **Lock overhead:** +10ms por transacción
- **Total esperado:** ~50ms (aceptable)
- **Timeout máximo:** 30 segundos (configurable)

**Casos de uso:**
- Sin concurrencia: +10ms (lock inmediato)
- Con concurrencia: +10ms + tiempo de espera
- Timeout: Usuario recibe error claro

---

## 🔧 Troubleshooting

### **Problema 1: Usuarios reportan timeouts**

```sql
-- Verificar si hay locks bloqueados
SELECT * FROM sys.dm_tran_locks
WHERE resource_description LIKE '%GTS_Factura_%';

-- Aumentar timeout a 60 segundos
-- Editar línea 33 del SP:
@LockTimeout = 60000  -- De 30s a 60s
```

### **Problema 2: Aún se generan duplicados**

```sql
-- Verificar que el SP tiene sp_getapplock
SELECT OBJECT_DEFINITION(OBJECT_ID('[dbo].[GTS_PRC_GuardarFactura]'))

-- Buscar: 'sp_getapplock'
-- Debe aparecer en el código
```

### **Problema 3: Performance degradado**

```sql
-- Verificar tiempo promedio de ejecución
SELECT AVG(DATEDIFF(MILLISECOND, FechaCompracion, GETDATE())) as AvgMs
FROM [dbo].[gts_pp_Facturas]
WHERE FechaCompracion > DATEADD(HOUR, -1, GETDATE());

-- Esperado: < 100ms
```

---

## 📞 Soporte

**Si hay problemas durante deployment:**

1. **Verificar logs de SQL Server** para errores
2. **Ejecutar rollback** (restaurar desde backup):
   ```sql
   -- Restaurar última versión del backup
   DECLARE @SPDefinition NVARCHAR(MAX);
   SELECT TOP 1 @SPDefinition = SPDefinition
   FROM [dbo].[GTS_PRC_GuardarFactura_BACKUP]
   ORDER BY BackupDate DESC;

   EXEC sp_executesql @SPDefinition;
   ```
3. **Contactar al DBA** o equipo de desarrollo

---

## ✅ Checklist de Deployment

### **Pre-Deployment**
- [ ] Backup completo de BD GTS
- [ ] Scripts revisados
- [ ] Acceso a producción verificado
- [ ] Usuarios notificados (opcional)

### **Deployment**
- [ ] ✅ Ejecutar `DEPLOYMENT_FIX_APPLOCK.sql`
- [ ] ✅ Verificar mensajes de éxito
- [ ] ✅ Ejecutar `VALIDACION_FIX_APPLOCK.sql`
- [ ] ✅ Todos los tests pasaron (6/6)

### **Post-Deployment**
- [ ] Monitorear duplicados durante 24-48 horas
- [ ] Verificar que no hay timeouts en logs
- [ ] Ejecutar query de verificación cada 6-8 horas
- [ ] Documentar resultados

---

## 🎯 Próximos Pasos

### **Inmediato (hoy):**
1. Ejecutar deployment en producción
2. Validar con tests
3. Monitoreo inicial (primeras 4 horas)

### **Corto plazo (esta semana):**
1. Verificar que NO se generen nuevos duplicados
2. Revisar performance y timeouts
3. Ajustar timeout si es necesario

### **Mediano plazo (próxima semana):**
1. Limpiar duplicados antiguos (1,559 registros)
2. Considerar índice UNIQUE en columna `Uuid`
3. Documentar lecciones aprendidas

---

## 📚 Documentación Adicional

- **Técnica completa:** `EXPLICACION_FIX_APPLOCK.md`
- **Análisis de duplicados:** `REPORTE_ANALISIS_DUPLICADOS.txt`
- **Análisis post-deployment anterior:** `VERIFICAR_DUPLICADOS_POST_DEPLOYMENT.sql`

---

**Última actualización:** 2025-10-30
**Autor:** Cristhian
**Estado:** ✅ LISTO PARA DEPLOYMENT
**Prioridad:** 🔴 CRÍTICO

---

## 🚦 SEMÁFORO DE ESTADO

🔴 **ANTES (Versión UPSERT):** Duplicados en concurrencia
🟢 **DESPUÉS (Versión APPLOCK):** Sin duplicados esperados
