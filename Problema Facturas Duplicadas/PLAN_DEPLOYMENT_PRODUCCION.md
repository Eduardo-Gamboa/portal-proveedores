# 🚀 Plan de Deployment a Producción - Fix Duplicados Facturas

**Fecha creación**: 2025-10-30
**Estado actual**: Fix desplegado en PBAQATS (Test) ✅
**Objetivo**: Desplegar HandleSaveClick a GTS (Producción)

---

## ✅ Pre-requisitos Completados

- [x] Fix frontend implementado (HandleSakeClick)
- [x] Código compilado sin errores
- [x] Desplegado en ambiente de test (PBAQATS)
- [x] sp_getapplock ya funcionando en producción (desde 2025-10-30)
- [x] Documentación completa creada

---

## 📋 Checklist de Deployment

### Fase 1: Validación en Test (48 horas)
- [ ] **Hora 0**: Ejecutar QUERY_MONITOREO_NUEVOS_DUPLICADOS.sql
- [ ] **Hora 6**: Re-ejecutar query de monitoreo
- [ ] **Hora 12**: Re-ejecutar query de monitoreo
- [ ] **Hora 24**: Re-ejecutar query de monitoreo
- [ ] **Hora 48**: Re-ejecutar query de monitoreo final
- [ ] **Validación**: Confirmar 0 nuevos duplicados en test

**Resultado esperado**: 0 duplicados nuevos en 48 horas

---

### Fase 2: Deployment a Producción
**Prerequisito**: Fase 1 completada exitosamente

#### 2.1 Pre-deployment
- [ ] Crear backup de base de datos GTS
- [ ] Confirmar que sp_getapplock está activo en GTS
- [ ] Preparar rollback plan
- [ ] Notificar a usuarios de mantenimiento (si aplica)

#### 2.2 Deployment
- [ ] Detener aplicación en servidor de producción
- [ ] Desplegar nueva versión con HandleSaveClick
- [ ] Verificar que archivos .razor y .razor.cs se copiaron
- [ ] Reiniciar aplicación
- [ ] Verificar que aplicación levanta sin errores

#### 2.3 Post-deployment Inmediato
- [ ] Hacer prueba manual: Crear factura en producción
- [ ] Intentar doble-click rápido en botón Guardar
- [ ] Verificar en BD que solo se creó 1 registro
- [ ] Revisar logs de aplicación por errores

#### 2.4 Monitoreo Post-deployment (24 horas)
- [ ] **Hora 0**: Ejecutar query monitoreo en GTS
- [ ] **Hora 4**: Re-ejecutar query de monitoreo
- [ ] **Hora 8**: Re-ejecutar query de monitoreo
- [ ] **Hora 24**: Re-ejecutar query de monitoreo final
- [ ] **Validación**: Confirmar reducción drástica de duplicados

---

### Fase 3: Limpieza Histórica (Opcional)
**Prerequisito**: Fase 2 completada + 0 duplicados nuevos por 1 semana

#### 3.1 Análisis de Constraints
```sql
-- Ejecutar en GTS para analizar FK constraints
SELECT
    fk.name AS FK_Name,
    OBJECT_NAME(fk.parent_object_id) AS Table_Name,
    COL_NAME(fc.parent_object_id, fc.parent_column_id) AS Column_Name,
    OBJECT_NAME(fk.referenced_object_id) AS Referenced_Table,
    COL_NAME(fc.referenced_object_id, fc.referenced_column_id) AS Referenced_Column
FROM sys.foreign_keys AS fk
INNER JOIN sys.foreign_key_columns AS fc
    ON fk.object_id = fc.constraint_object_id
WHERE fk.parent_object_id = OBJECT_ID('gts_pp_Facturas')
   OR fk.referenced_object_id = OBJECT_ID('gts_pp_Facturas');
```

#### 3.2 Estrategias de Limpieza
- [ ] **Opción A**: Limpieza manual (más seguro, más lento)
- [ ] **Opción B**: Script con CASCADE (requiere backup)
- [ ] **Opción C**: Diferir limpieza indefinidamente (solo prevenir nuevos)

**Decisión**: Usuario prefiere Opción C por ahora ("lo que no quiero es que se creen mas duplicados pero la limpieza tardara")

---

## 🎯 Criterios de Éxito

### ✅ Éxito Total
- 0 duplicados nuevos en test (48 horas)
- 0 duplicados nuevos en producción (7 días)
- Aplicación funciona sin errores
- Usuarios pueden crear facturas normalmente

### ⚠️ Éxito Parcial
- Reducción significativa de duplicados (>90%)
- Algunos duplicados siguen ocurriendo en casos extremos
- **Acción**: Investigar casos específicos

### ❌ Falla
- Duplicados continúan al mismo ritmo
- Aplicación genera errores después del deployment
- **Acción**: Rollback inmediato

---

## 🔙 Rollback Plan

Si el deployment falla:

1. **Detener aplicación** en servidor de producción
2. **Restaurar versión anterior** (sin HandleSakeClick)
3. **Reiniciar aplicación**
4. **Verificar funcionamiento** básico
5. **Notificar al equipo** del rollback
6. **Analizar logs** para identificar causa del fallo

**Archivos a revertir**:
- `SupplierPortal/Components/Pages/OrderDetailsInvoice.razor`
- `SupplierPortal/Components/Pages/OrderDetailsInvoice.razor.cs`

---

## 📊 Métricas a Monitorear

### Antes del Fix (Baseline)
- Duplicados históricos: **437 UUIDs** con 1,470 registros duplicados
- Patrón típico: 1-3 reintentos por factura
- Caso extremo: 26 registros para 1 UUID

### Después del Fix (Objetivo)
- Nuevos duplicados: **0 por semana**
- Reintentos: Solo por errores legítimos (validación, SAP down)
- Caso extremo: Máximo 2 registros por UUID (1 intento + 1 reintento manual)

---

## 📞 Contactos y Responsables

**Desarrollador**: [Tu nombre]
**Gerente de Desarrollo**: [Nombre]
**DBA**: [Nombre - si aplica]
**Soporte**: [Nombre - si aplica]

---

## 📝 Log de Deployment

| Fecha | Hora | Fase | Acción | Resultado | Responsable |
|-------|------|------|--------|-----------|-------------|
| 2025-10-30 | | Test Deploy | Desplegado en PBAQATS | ✅ Exitoso | |
| | | | | | |
| | | | | | |

---

## 🔗 Referencias

- **Documento Maestro**: `RESUMEN_COMPLETO_FIXES_IMPLEMENTADOS.md`
- **Query Monitoreo**: `QUERY_MONITOREO_NUEVOS_DUPLICADOS.sql`
- **Código Frontend**: `OrderDetailsInvoice.razor.cs` línea 346-371
- **Lógica Limpieza**: `LIMPIEZA_DUPLICADOS_HISTORICOS_CORREGIDO.sql`
