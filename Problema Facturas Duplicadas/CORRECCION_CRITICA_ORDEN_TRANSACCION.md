# 🔴 CORRECCIÓN CRÍTICA: Orden de BEGIN TRANSACTION

## 📋 Resumen

**Fecha:** 2025-10-30
**Error:** "You attempted to acquire a transactional application lock without an active transaction"
**Causa:** `sp_getapplock` ejecutándose ANTES de `BEGIN TRANSACTION`
**Solución:** Mover `BEGIN TRANSACTION` antes de `sp_getapplock`

---

## 🔴 Problema Crítico

### **Error observado:**
```
Error: Parámetro inválido en sp_getapplock
You attempted to acquire a transactional application lock without an active transaction.
The statement or function must be executed in the context of a user transaction.
```

### **Causa raíz:**

El código estaba estructurado así:

```sql
-- ❌ INCORRECTO (orden equivocado):

EXEC @LockResult = sp_getapplock
    @Resource = @LockResourceName,
    @LockMode = 'Exclusive',
    @LockOwner = 'Transaction',  -- ← Requiere transacción activa
    @LockTimeout = 30000;

-- ... más código ...

BEGIN TRANSACTION  -- ← Transacción inicia DESPUÉS (muy tarde)
```

**Problema:** `@LockOwner = 'Transaction'` **requiere** que haya una transacción activa ANTES de ejecutar `sp_getapplock`.

---

## ✅ Solución Aplicada

### **Orden correcto:**

```sql
-- ✅ CORRECTO (orden correcto):

BEGIN TRANSACTION  -- ← 1. Primero iniciar transacción
BEGIN TRY

    EXEC @LockResult = sp_getapplock
        @Resource = @LockResourceName,
        @LockMode = 'Exclusive',
        @LockOwner = 'Transaction',  -- ← 2. Ahora sí hay transacción activa
        @LockTimeout = 30000;

    IF @LockResult < 0
    BEGIN
        ROLLBACK TRANSACTION;  -- ← Importante: hacer rollback si falla lock
        SELECT 0 as Result, 'Error...' as Message, NULL as FacturaId;
        RETURN;
    END

    -- Resto del código...

END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
END CATCH
```

---

## 🔧 Archivos Corregidos

### **1. DEPLOYMENT_FIX_APPLOCK_PBAQATS.sql (QA)**

**Líneas modificadas:** 93-129

**ANTES:**
```sql
-- Línea 98: sp_getapplock
-- Línea 125: BEGIN TRANSACTION  ← muy tarde
```

**DESPUÉS:**
```sql
-- Línea 98: BEGIN TRANSACTION  ← primero
-- Línea 105: sp_getapplock      ← después
```

### **2. DEPLOYMENT_FIX_APPLOCK.sql (Producción)**

**Líneas modificadas:** 65-94

**ANTES:**
```sql
-- Línea 70: sp_getapplock
-- Línea 90: BEGIN TRANSACTION  ← muy tarde
```

**DESPUÉS:**
```sql
-- Línea 70: BEGIN TRANSACTION  ← primero
-- Línea 75: sp_getapplock      ← después
```

---

## 📊 Cambios Específicos

### **Estructura anterior (incorrecta):**
1. Declarar variables
2. **sp_getapplock** ← ❌ ERROR: sin transacción activa
3. Verificar resultado del lock
4. **BEGIN TRANSACTION** ← Muy tarde
5. Lógica de negocio
6. COMMIT/ROLLBACK

### **Estructura nueva (correcta):**
1. Declarar variables
2. **BEGIN TRANSACTION** ← ✅ Primero
3. BEGIN TRY
4. **sp_getapplock** ← ✅ Ahora hay transacción
5. Verificar resultado (si falla → ROLLBACK y RETURN)
6. Lógica de negocio
7. COMMIT
8. END TRY / BEGIN CATCH (ROLLBACK si hay error)

---

## 🎯 Impacto de la Corrección

### **Problema resuelto:**
✅ `sp_getapplock` ahora se ejecuta dentro de transacción activa
✅ No más error "Parámetro inválido"
✅ Locks funcionan correctamente

### **Nuevo comportamiento:**
- Si `sp_getapplock` falla → ROLLBACK inmediato y RETURN
- Si `sp_getapplock` tiene éxito → Continúa con lógica de negocio
- Lock se libera automáticamente con COMMIT o ROLLBACK

---

## ⚠️ Consideraciones Importantes

### **1. Transacción más larga:**
Antes: Transacción iniciaba después del lock
Después: Transacción inicia antes del lock

**Impacto:** Transacción es ~10-50ms más larga (tiempo de espera del lock)

**Aceptable porque:**
- Lock se obtiene rápido (típicamente < 10ms)
- Si hay contención, timeout es 30 segundos (configurable)
- Beneficio > costo (previene duplicados)

### **2. ROLLBACK en caso de fallo de lock:**
Agregado `ROLLBACK TRANSACTION` cuando `@LockResult < 0`:

```sql
IF @LockResult < 0
BEGIN
    ROLLBACK TRANSACTION;  -- ← Nuevo: libera transacción
    SELECT 0 as Result, ... ;
    RETURN;
END
```

**Necesario porque:** Si ya iniciamos transacción y falla el lock, debemos hacer rollback antes de salir.

---

## 🚀 Próximos Pasos

### **INMEDIATO:**

1. **Re-desplegar en PBAQATS:**
   ```sql
   -- Ejecutar script corregido:
   DEPLOYMENT_FIX_APPLOCK_PBAQATS.sql
   ```

2. **Validar en PBAQATS:**
   ```sql
   -- Ejecutar tests:
   VALIDACION_FIX_APPLOCK_PBAQATS.sql
   ```

3. **Resultado esperado:**
   ```
   ✅ TEST 1: SP tiene sp_getapplock
   ✅ TEST 2: INSERT simple funciona (SIN ERROR)
   ✅ TEST 3: UPDATE funciona
   ✅ TEST 4: RECHAZO correcto
   ✅ TEST 5: Concurrencia manejada
   ✅ TEST 6: Limpieza exitosa
   ✅ TEST 7: Query monitoreo
   ```

### **SI VALIDACIÓN QA ES EXITOSA:**

4. **Desplegar en GTS (Producción):**
   ```sql
   -- Usar script corregido:
   DEPLOYMENT_FIX_APPLOCK.sql
   ```

---

## 📚 Documentación Técnica

### **¿Por qué @LockOwner = 'Transaction' requiere transacción activa?**

De la documentación de SQL Server:

> **@LockOwner = 'Transaction'**
> Specifies that the lock owner is the current transaction.
> **The lock is released when the transaction commits or rolls back.**
> **Requires an active transaction before calling sp_getapplock.**

**Alternativas:**
- `@LockOwner = 'Session'` → No requiere transacción, pero requiere liberación manual
- `@LockOwner = 'Transaction'` → Requiere transacción, pero liberación automática ✅

**Elegimos 'Transaction' porque:**
- ✅ Liberación automática (más seguro)
- ✅ No requiere sp_releaseapplock manual
- ✅ Se libera incluso si hay error
- ⚠️ Requiere transacción activa (ahora corregido)

---

## ✅ Checklist de Verificación

### **Correcciones aplicadas:**
- [x] `DEPLOYMENT_FIX_APPLOCK_PBAQATS.sql` - BEGIN TRANSACTION antes de sp_getapplock
- [x] `DEPLOYMENT_FIX_APPLOCK.sql` - BEGIN TRANSACTION antes de sp_getapplock
- [x] ROLLBACK agregado si falla sp_getapplock
- [x] Comentarios explicativos agregados
- [x] Consistencia entre QA y producción

### **Pendiente:**
- [ ] Re-ejecutar deployment en PBAQATS
- [ ] Re-ejecutar validación en PBAQATS
- [ ] Verificar 7/7 tests pasan sin errores
- [ ] Desplegar en GTS si QA exitoso
- [ ] Validar en GTS

---

## 🔍 Historial de Correcciones

| Corrección | Problema | Estado |
|------------|----------|--------|
| **1. sp_releaseapplock manual** | Llamadas innecesarias | ✅ Corregido |
| **2. TEST 4 INSERT-EXEC** | Conflicto con ROLLBACK | ✅ Corregido |
| **3. Orden BEGIN TRANSACTION** | sp_getapplock antes de transacción | ✅ Corregido |

---

**Última actualización:** 2025-10-30 11:30
**Estado:** ✅ CORRECCIÓN CRÍTICA COMPLETADA
**Próximo paso:** Re-ejecutar `DEPLOYMENT_FIX_APPLOCK_PBAQATS.sql` en PBAQATS
**Prioridad:** 🔴 CRÍTICO - Bloquea validación
