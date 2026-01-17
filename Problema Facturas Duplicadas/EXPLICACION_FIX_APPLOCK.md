# 🔧 FIX CRÍTICO: sp_getapplock para Prevenir Duplicados

## 📋 Resumen Ejecutivo

**Fecha:** 2025-10-30
**Problema:** SP UPSERT deployado ayer (2025-10-29) NO previene duplicados en UUIDs nuevos
**Causa raíz:** `UPDLOCK, HOLDLOCK` solo funciona en filas existentes
**Solución:** Agregar `sp_getapplock` a nivel de aplicación por UUID

---

## ❌ Problema Identificado

### **Evidencia del Problema:**

```sql
-- Análisis post-deployment (2025-10-30):
UUID: aff9e613-12aa-483c-9ea9-b2d581c8a294
- 7 registros duplicados
- Todos creados al MISMO TIEMPO: 2025-10-30 08:11:51.437
- IDs diferentes: 8440, 8457, 8460, 8656, 8913, 9272, 9457
- SegundosDesdeAnterior: 0 (concurrencia extrema)
```

### **¿Por qué falló el UPSERT anterior?**

```sql
-- Código actual (NO FUNCIONA para UUIDs nuevos):
SELECT @FacturaId = Id
FROM [dbo].[gts_pp_Facturas] WITH (UPDLOCK, HOLDLOCK)
WHERE [Uuid] = @UUID;

IF @FacturaId IS NULL
    INSERT INTO ... -- PROBLEMA AQUÍ
```

**Explicación:**

1. **Thread 1** ejecuta SELECT → UUID no existe → `@FacturaId = NULL`
2. **Thread 2** ejecuta SELECT → UUID no existe → `@FacturaId = NULL`
3. **Thread 3** ejecuta SELECT → UUID no existe → `@FacturaId = NULL`
4. **TODOS** ejecutan INSERT simultáneamente → **7 duplicados**

**¿Por qué `UPDLOCK, HOLDLOCK` no ayuda?**

- `UPDLOCK, HOLDLOCK` solo bloquea **filas que EXISTEN**
- Para UUIDs nuevos, no hay fila que bloquear
- Es como poner un candado en una puerta que no existe

---

## ✅ Solución: sp_getapplock

### **¿Qué es sp_getapplock?**

Un **lock lógico a nivel de aplicación** que funciona con un **nombre de recurso** (no requiere que exista una fila en la tabla).

### **¿Cómo funciona?**

```sql
-- PASO 1: Obtener lock EXCLUSIVO por UUID
DECLARE @LockResourceName NVARCHAR(255) = 'GTS_Factura_' + @UUID;

EXEC sp_getapplock
    @Resource = @LockResourceName,  -- Lock específico para este UUID
    @LockMode = 'Exclusive',         -- Solo un thread a la vez
    @LockOwner = 'Transaction',      -- Se libera al hacer COMMIT/ROLLBACK
    @LockTimeout = 30000;            -- Espera máximo 30 segundos

-- PASO 2: Verificar si existe (ahora con seguridad)
SELECT @FacturaId = Id FROM ... WHERE Uuid = @UUID;

-- PASO 3: INSERT o UPDATE (solo un thread lo hará)
IF @FacturaId IS NULL
    INSERT ...
ELSE
    UPDATE ...

-- PASO 4: Liberar lock
EXEC sp_releaseapplock @Resource = @LockResourceName;

COMMIT TRANSACTION;
```

---

## 🎯 Comportamiento con Concurrencia

### **Escenario 1: Mismo UUID - 7 clicks simultáneos**

```
Thread 1: sp_getapplock('GTS_Factura_UUID_A') → ✅ OBTIENE LOCK
Thread 2: sp_getapplock('GTS_Factura_UUID_A') → ⏳ ESPERA
Thread 3: sp_getapplock('GTS_Factura_UUID_A') → ⏳ ESPERA
Thread 4: sp_getapplock('GTS_Factura_UUID_A') → ⏳ ESPERA
Thread 5: sp_getapplock('GTS_Factura_UUID_A') → ⏳ ESPERA
Thread 6: sp_getapplock('GTS_Factura_UUID_A') → ⏳ ESPERA
Thread 7: sp_getapplock('GTS_Factura_UUID_A') → ⏳ ESPERA

Ejecución:
1. Thread 1: INSERT nuevo registro → Id=100 → COMMIT → libera lock
2. Thread 2: SELECT encuentra Id=100 → UPDATE (reintento) → COMMIT
3. Thread 3: SELECT encuentra Id=100 → UPDATE (reintento) → COMMIT
4. Thread 4: SELECT encuentra Id=100 → UPDATE (reintento) → COMMIT
5. Thread 5: SELECT encuentra Id=100 → UPDATE (reintento) → COMMIT
6. Thread 6: SELECT encuentra Id=100 → UPDATE (reintento) → COMMIT
7. Thread 7: SELECT encuentra Id=100 → UPDATE (reintento) → COMMIT

RESULTADO: ✅ 1 registro único (Id=100)
```

### **Escenario 2: UUIDs diferentes - Usuarios concurrentes**

```
Usuario A: sp_getapplock('GTS_Factura_UUID_A') → ✅ OBTIENE LOCK
Usuario B: sp_getapplock('GTS_Factura_UUID_B') → ✅ OBTIENE LOCK
Usuario C: sp_getapplock('GTS_Factura_UUID_C') → ✅ OBTIENE LOCK

Ejecución:
- Usuario A: INSERT UUID_A → COMMIT (en paralelo)
- Usuario B: INSERT UUID_B → COMMIT (en paralelo)
- Usuario C: INSERT UUID_C → COMMIT (en paralelo)

RESULTADO: ✅ 3 registros únicos (no se bloquean entre sí)
```

---

## 🔒 Características del Lock

### **Granularidad:**
- **Lock por UUID** (no por tabla completa)
- Formato del recurso: `'GTS_Factura_' + UUID`
- Cada UUID tiene su propio lock independiente

### **Timeout:**
- **30 segundos** máximo de espera
- Si se supera → retorna error al usuario
- Previene bloqueos eternos

### **Ámbito:**
- `@LockOwner = 'Transaction'`
- Se libera automáticamente con `COMMIT` o `ROLLBACK`
- También se libera manualmente con `sp_releaseapplock`

### **Modo:**
- `@LockMode = 'Exclusive'`
- Solo un thread puede tener el lock a la vez
- Otros threads esperan en cola

---

## 📊 Comparación: Antes vs Después

| Aspecto | Versión Original | Versión UPSERT (ayer) | Versión APPLOCK (nueva) |
|---------|------------------|----------------------|-------------------------|
| **UUID nuevo + concurrencia** | ❌ Duplica | ❌ Duplica | ✅ Previene |
| **Reintentos UUID existente** | ❌ Duplica | ✅ UPDATE | ✅ UPDATE |
| **UUID ya en SAP** | ❌ Duplica | ✅ Rechaza | ✅ Rechaza |
| **Concurrencia multi-usuario** | ✅ Permite | ✅ Permite | ✅ Permite |
| **Performance** | ~10ms | ~40ms | ~50ms |

---

## ⚡ Impacto en Performance

### **Overhead del applock:**
- `sp_getapplock`: ~5-10ms adicionales
- Total por transacción: ~50ms (aceptable)

### **Casos de uso:**
- **Sin concurrencia:** +5ms (lock inmediato)
- **Con concurrencia:** +5ms + tiempo de espera (max 30s)
- **Timeout:** Usuario recibe error claro

---

## 🧪 Validación Recomendada

### **Prueba 1: Double-click mismo UUID**
```sql
-- Ejecutar 2 veces simultáneamente:
EXEC [dbo].[GTS_PRC_GuardarFactura]
    @UUID = 'TEST-APPLOCK-001',
    @RutaXml = 'test.xml',
    ...

-- Verificar:
SELECT COUNT(*) FROM gts_pp_Facturas WHERE Uuid = 'TEST-APPLOCK-001';
-- Esperado: 1 registro
```

### **Prueba 2: Múltiples usuarios concurrentes**
```sql
-- Usuario A:
EXEC ... @UUID = 'TEST-APPLOCK-A', ...

-- Usuario B (simultáneo):
EXEC ... @UUID = 'TEST-APPLOCK-B', ...

-- Verificar:
SELECT COUNT(*) FROM gts_pp_Facturas WHERE Uuid LIKE 'TEST-APPLOCK-%';
-- Esperado: 2 registros (A y B, sin duplicados)
```

---

## ⚠️ Consideraciones de Deployment

### **Antes de ejecutar:**
1. ✅ Backup completo de la tabla `gts_pp_Facturas`
2. ✅ Notificar a usuarios (opcional)
3. ✅ Ejecutar en horario de bajo tráfico

### **Después de ejecutar:**
1. ✅ Ejecutar script de validación
2. ✅ Monitorear duplicados durante 24-48 horas
3. ✅ Verificar que no hay timeouts en logs

---

## 🎯 Próximos Pasos

### **Inmediato:**
1. Ejecutar `GTS_PRC_GuardarFactura_FIX_APPLOCK.sql` en producción
2. Validar con pruebas de concurrencia
3. Monitorear duplicados post-deployment

### **Corto plazo (esta semana):**
1. Verificar que NO se generen nuevos duplicados
2. Revisar logs para detectar timeouts
3. Ajustar timeout si es necesario (30s → 60s?)

### **Mediano plazo:**
1. Limpiar duplicados antiguos (1,559 registros)
2. Considerar índice UNIQUE en columna `Uuid`

---

## 📞 Soporte

**Si hay problemas:**
1. Revisar logs de SQL Server para errores de lock
2. Verificar si hay timeouts frecuentes
3. Ejecutar `VERIFICAR_DUPLICADOS_POST_DEPLOYMENT.sql`
4. Contactar al DBA o equipo de desarrollo

---

**Última actualización:** 2025-10-30
**Autor:** Cristhian
**Estado:** ✅ LISTO PARA DEPLOYMENT
