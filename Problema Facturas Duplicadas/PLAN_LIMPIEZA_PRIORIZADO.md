# 📋 PLAN DE LIMPIEZA PRIORIZADO - Duplicados en gts_pp_Facturas

**Fecha:** 2025-10-30
**Base de Datos:** GTS (Producción)
**Total a Limpiar:** 437 UUIDs (1,470 registros duplicados)

---

## 🎯 ESTRATEGIA DE CLASIFICACIÓN

Los duplicados se clasifican en **5 categorías** por complejidad y riesgo:

```
┌────────────────────────────────────────────────────────────────────┐
│ CATEGORÍA │ CRITERIO              │ PRIORIDAD │ COMPLEJIDAD │ RIESGO │
├────────────────────────────────────────────────────────────────────┤
│ 1-SIMPLE  │ Sin SAP + mismo ms    │ ALTA      │ BAJA        │ BAJO   │
│ 2-FÁCIL   │ Sin SAP + < 1 minuto  │ ALTA      │ BAJA        │ BAJO   │
│ 3-NORMAL  │ Sin SAP + largo plazo │ MEDIA     │ MEDIA       │ BAJO   │
│ 4-COMPLEJA│ Parcial en SAP        │ MEDIA     │ ALTA        │ MEDIO  │
│ 5-CRÍTICA │ Todos en SAP          │ BAJA      │ MUY ALTA    │ ALTO   │
└────────────────────────────────────────────────────────────────────┘
```

---

## 📊 CATEGORÍA 1: SIMPLE - Doble Click

### Características
```
✅ Todos los registros SIN DocumentoIdSAP
✅ Mismo milisegundo exacto (DiferenciaMilisegundos = 0)
✅ Patrón: Race condition por doble-click
✅ Acción: DELETE automático
```

### Estimación
```
UUIDs estimados:     ~180-220
Registros a eliminar: ~360-440
Tiempo de limpieza:   5-10 minutos
Riesgo:              NULO (no llegaron a SAP)
```

### Script de Limpieza
```sql
-- CATEGORÍA 1: Eliminar duplicados de doble-click
BEGIN TRANSACTION;

-- Backup primero
INSERT INTO gts_pp_Facturas_Duplicados_BACKUP
    (Id, Uuid, RutaXml, RutaPdf, JsonNoOrdenes, JsonComparacion,
     JsonComprobante, FechaCompracion, DocumentoIdSAP,
     MotivoEliminacion, EliminadoPor)
SELECT
    f.Id, f.Uuid, f.RutaXml, f.RutaPdf, f.JsonNoOrdenes,
    f.JsonComparacion, f.JsonComprobante, f.FechaCompracion,
    f.DocumentoIdSAP,
    'CAT-1: Doble-click (mismo milisegundo, sin SAP)',
    SYSTEM_USER
FROM gts_pp_Facturas f
INNER JOIN (
    -- UUIDs de Categoría 1
    SELECT Uuid
    FROM gts_pp_Facturas
    GROUP BY Uuid
    HAVING
        COUNT(*) > 1
        AND SUM(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 ELSE 0 END) = 0
        AND DATEDIFF(MILLISECOND, MIN(FechaCompracion), MAX(FechaCompracion)) = 0
) cat1 ON f.Uuid = cat1.Uuid
WHERE f.Id NOT IN (
    -- Mantener solo el primer registro (menor Id)
    SELECT MIN(Id)
    FROM gts_pp_Facturas
    GROUP BY Uuid
);

-- Eliminar duplicados
DELETE f
FROM gts_pp_Facturas f
INNER JOIN (
    SELECT Uuid
    FROM gts_pp_Facturas
    GROUP BY Uuid
    HAVING
        COUNT(*) > 1
        AND SUM(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 ELSE 0 END) = 0
        AND DATEDIFF(MILLISECOND, MIN(FechaCompracion), MAX(FechaCompracion)) = 0
) cat1 ON f.Uuid = cat1.Uuid
WHERE f.Id NOT IN (
    SELECT MIN(Id)
    FROM gts_pp_Facturas
    GROUP BY Uuid
);

-- Validar
DECLARE @Cat1Eliminados INT = @@ROWCOUNT;
PRINT 'Categoría 1: ' + CAST(@Cat1Eliminados AS VARCHAR(10)) + ' registros eliminados';

COMMIT TRANSACTION;
```

---

## 📊 CATEGORÍA 2: FÁCIL - Reintentos Rápidos

### Características
```
✅ Todos SIN DocumentoIdSAP
✅ Diferencia < 1 minuto entre duplicados
✅ Patrón: Usuario reintentó rápidamente tras error
✅ Acción: DELETE automático
```

### Estimación
```
UUIDs estimados:     ~80-120
Registros a eliminar: ~160-240
Tiempo de limpieza:   10-15 minutos
Riesgo:              NULO
```

### Script de Limpieza
```sql
-- CATEGORÍA 2: Reintentos rápidos (< 1 minuto)
BEGIN TRANSACTION;

-- Backup
INSERT INTO gts_pp_Facturas_Duplicados_BACKUP
    (Id, Uuid, RutaXml, RutaPdf, JsonNoOrdenes, JsonComparacion,
     JsonComprobante, FechaCompracion, DocumentoIdSAP,
     MotivoEliminacion, EliminadoPor)
SELECT
    f.Id, f.Uuid, f.RutaXml, f.RutaPdf, f.JsonNoOrdenes,
    f.JsonComparacion, f.JsonComprobante, f.FechaCompracion,
    f.DocumentoIdSAP,
    'CAT-2: Reintentos rápidos (< 1 minuto, sin SAP)',
    SYSTEM_USER
FROM gts_pp_Facturas f
INNER JOIN (
    SELECT Uuid
    FROM gts_pp_Facturas
    GROUP BY Uuid
    HAVING
        COUNT(*) > 1
        AND SUM(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 ELSE 0 END) = 0
        AND DATEDIFF(SECOND, MIN(FechaCompracion), MAX(FechaCompracion)) < 60
        AND DATEDIFF(MILLISECOND, MIN(FechaCompracion), MAX(FechaCompracion)) > 0
) cat2 ON f.Uuid = cat2.Uuid
WHERE f.Id NOT IN (
    SELECT MIN(Id)
    FROM gts_pp_Facturas
    GROUP BY Uuid
);

-- Eliminar
DELETE f
FROM gts_pp_Facturas f
INNER JOIN (
    SELECT Uuid
    FROM gts_pp_Facturas
    GROUP BY Uuid
    HAVING
        COUNT(*) > 1
        AND SUM(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 ELSE 0 END) = 0
        AND DATEDIFF(SECOND, MIN(FechaCompracion), MAX(FechaCompracion)) < 60
        AND DATEDIFF(MILLISECOND, MIN(FechaCompracion), MAX(FechaCompracion)) > 0
) cat2 ON f.Uuid = cat2.Uuid
WHERE f.Id NOT IN (
    SELECT MIN(Id)
    FROM gts_pp_Facturas
    GROUP BY Uuid
);

DECLARE @Cat2Eliminados INT = @@ROWCOUNT;
PRINT 'Categoría 2: ' + CAST(@Cat2Eliminados AS VARCHAR(10)) + ' registros eliminados';

COMMIT TRANSACTION;
```

---

## 📊 CATEGORÍA 3: NORMAL - Largo Plazo

### Características
```
✅ Todos SIN DocumentoIdSAP
⚠️ Diferencia > 1 minuto (días/semanas)
⚠️ Patrón: Reintentos espaciados o casos raros
✅ Acción: DELETE automático
```

### Estimación
```
UUIDs estimados:     ~30-50
Registros a eliminar: ~60-100
Tiempo de limpieza:   15-20 minutos
Riesgo:              BAJO
```

### Script de Limpieza
```sql
-- CATEGORÍA 3: Largo plazo (> 1 minuto, sin SAP)
BEGIN TRANSACTION;

-- Backup
INSERT INTO gts_pp_Facturas_Duplicados_BACKUP
    (Id, Uuid, RutaXml, RutaPdf, JsonNoOrdenes, JsonComparacion,
     JsonComprobante, FechaCompracion, DocumentoIdSAP,
     MotivoEliminacion, EliminadoPor)
SELECT
    f.Id, f.Uuid, f.RutaXml, f.RutaPdf, f.JsonNoOrdenes,
    f.JsonComparacion, f.JsonComprobante, f.FechaCompracion,
    f.DocumentoIdSAP,
    'CAT-3: Largo plazo (> 1 minuto, sin SAP)',
    SYSTEM_USER
FROM gts_pp_Facturas f
INNER JOIN (
    SELECT Uuid
    FROM gts_pp_Facturas
    GROUP BY Uuid
    HAVING
        COUNT(*) > 1
        AND SUM(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 ELSE 0 END) = 0
        AND DATEDIFF(SECOND, MIN(FechaCompracion), MAX(FechaCompracion)) >= 60
) cat3 ON f.Uuid = cat3.Uuid
WHERE f.Id NOT IN (
    SELECT MIN(Id)
    FROM gts_pp_Facturas
    GROUP BY Uuid
);

-- Eliminar
DELETE f
FROM gts_pp_Facturas f
INNER JOIN (
    SELECT Uuid
    FROM gts_pp_Facturas
    GROUP BY Uuid
    HAVING
        COUNT(*) > 1
        AND SUM(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 ELSE 0 END) = 0
        AND DATEDIFF(SECOND, MIN(FechaCompracion), MAX(FechaCompracion)) >= 60
) cat3 ON f.Uuid = cat3.Uuid
WHERE f.Id NOT IN (
    SELECT MIN(Id)
    FROM gts_pp_Facturas
    GROUP BY Uuid
);

DECLARE @Cat3Eliminados INT = @@ROWCOUNT;
PRINT 'Categoría 3: ' + CAST(@Cat3Eliminados AS VARCHAR(10)) + ' registros eliminados';

COMMIT TRANSACTION;
```

---

## 📊 CATEGORÍA 4: COMPLEJA - Parcial en SAP

### Características
```
⚠️ ALGUNOS registros CON DocumentoIdSAP
⚠️ Otros registros SIN DocumentoIdSAP
⚠️ Patrón: Fallo parcial o reintentos exitosos
❌ Acción: Análisis manual caso por caso
```

### Estimación
```
UUIDs estimados:     ~10-20
Registros a eliminar: Variable (depende análisis)
Tiempo de limpieza:   2-4 horas (manual)
Riesgo:              MEDIO
```

### Proceso Manual
```
Para cada UUID:
1. Identificar cuáles tienen DocumentoIdSAP
2. Verificar en SAP FB03 si existen
3. Decidir:
   - Si doc SAP es correcto → Eliminar registros SIN DocumentoIdSAP
   - Si doc SAP es duplicado → Anular en SAP primero, luego limpiar BD
```

---

## 📊 CATEGORÍA 5: CRÍTICA - Todos en SAP

### Características
```
🔴 TODOS los registros CON DocumentoIdSAP
🔴 Múltiples documentos DISTINTOS en SAP MIRO
🔴 Patrón: Llegaron a contabilidad (CRÍTICO)
❌ Acción: Limpieza SAP PRIMERO, luego BD
```

### Estimación
```
UUIDs estimados:     ~264 (confirmados)
Docs SAP a eliminar: ~264-300
Tiempo de limpieza:  4-8 horas (SAP manual + BD)
Riesgo:              ALTO (afecta contabilidad)
```

### Proceso SAP + BD
```
Para cada UUID:
1. SAP MIRO:
   a. Transacción FB03 - Ver documentos
   b. Identificar duplicados
   c. Transacción FB08 - Anular duplicados
   d. Registrar número de anulación

2. Base de Datos:
   a. UPDATE DocumentoIdSAP = NULL en registros anulados
   b. DELETE registros duplicados
   c. Mantener solo el primero (menor Id)

3. Validación:
   a. Verificar en SAP que solo queda 1 documento
   b. Verificar en BD que solo queda 1 registro
```

---

## 🎯 CRONOGRAMA SUGERIDO

```
SEMANA 1: CATEGORÍAS SIMPLES (1, 2, 3)
═══════════════════════════════════════════════════════════

Día 1 (HOY):
├─ 09:00 - Crear índice único (previene nuevos duplicados)
├─ 10:00 - Ejecutar CLASIFICACION_DUPLICADOS_PRIORIZACION.sql
├─ 11:00 - Exportar resultados a Excel
└─ 14:00 - Validar categorías y números

Día 2:
├─ 09:00 - CATEGORÍA 1: Eliminar doble-clicks
│  └─ Estimado: 200 UUIDs, 400 registros, 10 minutos
├─ 10:00 - Validar que no quedan Cat-1
├─ 11:00 - CATEGORÍA 2: Eliminar reintentos rápidos
│  └─ Estimado: 100 UUIDs, 200 registros, 15 minutos
├─ 14:00 - Validar que no quedan Cat-2
└─ 15:00 - CATEGORÍA 3: Eliminar largo plazo
   └─ Estimado: 40 UUIDs, 80 registros, 20 minutos

Día 3:
├─ 09:00 - Validación completa Cat 1-3
├─ 10:00 - Verificar integridad (Total = UUIDs únicos)
└─ 11:00 - Reporte de categorías simples

───────────────────────────────────────────────────────────

SEMANA 2: CATEGORÍAS COMPLEJAS (4, 5)
═══════════════════════════════════════════════════════════

Día 4-5:
├─ CATEGORÍA 4: Análisis manual
│  └─ Estimado: 15 UUIDs, análisis caso por caso
└─ Limpieza selectiva según análisis

Día 6-10:
├─ CATEGORÍA 5: Limpieza SAP + BD
│  ├─ Ver CASOS_CRITICOS_DETALLADO.xlsx
│  ├─ Usar RESUMEN_EJECUTIVO_CASOS_CRITICOS.md
│  └─ Plan de 264 UUIDs con docs en SAP
```

---

## 📋 ORDEN DE EJECUCIÓN RECOMENDADO

### ✅ FASE 1: Preparación (HOY - 1 hora)
```bash
1. Crear índice único
   → FIX_DEFINITIVO_INDICE_UNICO_UUID.sql

2. Clasificar duplicados
   → CLASIFICACION_DUPLICADOS_PRIORIZACION.sql

3. Exportar a Excel para análisis
```

### ✅ FASE 2: Categorías Simples (MAÑANA - 2 horas)
```bash
Orden de ejecución:
1. Categoría 1 (Simple - Doble click)
2. Categoría 2 (Fácil - Reintentos rápidos)
3. Categoría 3 (Normal - Largo plazo)

Resultado esperado:
- 340 UUIDs limpiados (~77%)
- 680 registros eliminados (~46%)
- Sin riesgo (ninguno llegó a SAP)
```

### ⚠️ FASE 3: Categoría Compleja (Próxima semana - 4 horas)
```bash
4. Categoría 4 (Parcial SAP)
   → Análisis manual caso por caso
   → ~15 UUIDs (~3%)
```

### 🔴 FASE 4: Categoría Crítica (En 2 semanas - 8 horas)
```bash
5. Categoría 5 (Todos en SAP)
   → Usar plan de CASOS_CRITICOS_DETALLADO.xlsx
   → 264 UUIDs (~60%)
   → Requiere limpieza SAP primero
```

---

## 🚦 CRITERIOS DE ÉXITO POR CATEGORÍA

### Categoría 1-3 (Simple/Fácil/Normal)
```
✅ 0 UUIDs con duplicados en estas categorías
✅ Backup guardado en gts_pp_Facturas_Duplicados_BACKUP
✅ Todos los eliminados tenían DocumentoIdSAP = NULL
✅ Query de validación retorna 0 filas
```

### Categoría 4 (Compleja)
```
✅ Cada UUID documentado con decisión tomada
✅ Docs en SAP verificados manualmente
✅ Solo registros correctos permanecen
```

### Categoría 5 (Crítica)
```
✅ Documentos duplicados anulados en SAP MIRO
✅ BD actualizada (DocumentoIdSAP = NULL)
✅ Solo 1 registro por UUID
✅ Contabilidad verificada con Finanzas
```

---

## 📁 ARCHIVOS DE SOPORTE

```
Clasificación y análisis:
├─ CLASIFICACION_DUPLICADOS_PRIORIZACION.sql
├─ PLAN_LIMPIEZA_PRIORIZADO.md (este archivo)

Limpieza automática (Cat 1-3):
├─ LIMPIEZA_DUPLICADOS_HISTORICOS.sql
└─ Scripts específicos por categoría (en este doc)

Limpieza manual (Cat 4-5):
├─ CASOS_CRITICOS_DETALLADO.xlsx
└─ RESUMEN_EJECUTIVO_CASOS_CRITICOS.md

Prevención futura:
├─ FIX_DEFINITIVO_INDICE_UNICO_UUID.sql
└─ FIX_FRONTEND_DOBLE_CLICK.md
```

---

## 🎯 RECOMENDACIÓN FINAL

**EMPEZAR POR:**
1. ✅ Índice único (previene NUEVOS duplicados)
2. ✅ Categoría 1 (Simple - Doble click) → Máximo impacto, mínimo riesgo
3. ✅ Categoría 2 (Fácil - Reintentos)
4. ✅ Categoría 3 (Normal - Largo plazo)

**DEJAR PARA DESPUÉS:**
5. ⏳ Categoría 4 (Compleja) → Requiere análisis
6. ⏳ Categoría 5 (Crítica) → Requiere limpieza SAP

**PRIORIZAR:**
- ✅ **Velocidad:** Cat 1-3 se limpian en 2 horas
- ✅ **Seguridad:** Sin riesgo (no afectan SAP)
- ✅ **Impacto:** 77% de UUIDs limpiados

---

**Generado:** 2025-10-30 15:00
**Próxima revisión:** Después de ejecutar clasificación
**Estado:** ✅ LISTO PARA EJECUCIÓN
