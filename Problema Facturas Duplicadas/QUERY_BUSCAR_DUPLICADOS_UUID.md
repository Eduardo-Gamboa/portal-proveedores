# 🔍 QUERIES PARA BUSCAR DUPLICADOS POR UUID

**Fecha:** 2025-10-30
**Base de Datos:** GTS / PBAQATS
**Uso:** Investigar duplicados de un UUID específico

---

## 📋 QUERY BÁSICO - Ver Todos los Registros

```sql
-- Cambiar el UUID por el que quieres buscar
SELECT
    Id,
    Uuid,
    DocumentoIdSAP,
    FechaCompracion,
    RutaXml,
    RutaPdf,
    JsonNoOrdenes
FROM gts_pp_Facturas
WHERE Uuid = 'TU-UUID-AQUI'
ORDER BY FechaCompracion, Id;
```

**Uso:**
- Reemplaza `'TU-UUID-AQUI'` con el UUID que quieres investigar
- Retorna todos los registros para ese UUID
- Ordenados por fecha y ID

---

## 📊 QUERY RESUMEN - Ver Estadísticas

```sql
SELECT
    Uuid,
    COUNT(*) as TotalRegistros,
    COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 END) as ConDocumentoSAP,
    COUNT(CASE WHEN DocumentoIdSAP IS NULL OR DocumentoIdSAP = '' THEN 1 END) as SinDocumentoSAP,
    MIN(FechaCompracion) as PrimeraFecha,
    MAX(FechaCompracion) as UltimaFecha,
    DATEDIFF(SECOND, MIN(FechaCompracion), MAX(FechaCompracion)) as DiferenciaSegundos,
    DATEDIFF(MILLISECOND, MIN(FechaCompracion), MAX(FechaCompracion)) as DiferenciaMilisegundos,
    -- Clasificar patrón temporal
    CASE
        WHEN DATEDIFF(MILLISECOND, MIN(FechaCompracion), MAX(FechaCompracion)) = 0
        THEN 'MISMO_MILISEGUNDO (Doble-click)'
        WHEN DATEDIFF(SECOND, MIN(FechaCompracion), MAX(FechaCompracion)) < 60
        THEN 'MENOS_1_MINUTO (Reintentos rápidos)'
        WHEN DATEDIFF(SECOND, MIN(FechaCompracion), MAX(FechaCompracion)) < 3600
        THEN 'MENOS_1_HORA (Reintentos espaciados)'
        ELSE 'MAS_1_HORA (Largo plazo)'
    END as PatronTemporal
FROM gts_pp_Facturas
WHERE Uuid = 'TU-UUID-AQUI'
GROUP BY Uuid;
```

**Retorna:**
- Total de registros duplicados
- Cuántos llegaron a SAP
- Rango de fechas
- Diferencia en segundos y milisegundos
- Clasificación del patrón (doble-click, reintentos, etc.)

---

## 🎯 QUERY COMPLETO - Detalle con Acción de Limpieza

```sql
SELECT
    Id,
    Uuid,
    DocumentoIdSAP,
    FechaCompracion,
    RutaXml,
    RutaPdf,
    -- Indicar cuál se mantendría en limpieza (el primero)
    CASE
        WHEN Id = (SELECT MIN(Id) FROM gts_pp_Facturas WHERE Uuid = 'TU-UUID-AQUI')
        THEN '✅ MANTENER (Primer registro)'
        ELSE '❌ ELIMINAR (Duplicado)'
    END as AccionLimpieza,
    -- Nivel de riesgo para limpieza
    CASE
        WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> ''
        THEN '🔴 CRÍTICO - Llegó a SAP (requiere limpieza manual)'
        ELSE '🟢 SEGURO - Solo BD local (limpieza automática)'
    END as NivelRiesgo,
    -- Orden secuencial
    ROW_NUMBER() OVER (ORDER BY FechaCompracion, Id) as NumeroSecuencial
FROM gts_pp_Facturas
WHERE Uuid = 'TU-UUID-AQUI'
ORDER BY FechaCompracion, Id;
```

**Retorna:**
- Todos los registros con indicación de cuál mantener
- Nivel de riesgo (crítico si llegó a SAP)
- Número secuencial para referencia

---

## 🔧 QUERY PARAMETRIZADO - Reutilizable

```sql
-- Declarar variable
DECLARE @UUID NVARCHAR(50) = 'TU-UUID-AQUI';

-- Resumen ejecutivo
PRINT '========================================';
PRINT 'ANÁLISIS DE DUPLICADOS PARA UUID:';
PRINT @UUID;
PRINT '========================================';
PRINT '';

-- Estadísticas
SELECT
    'RESUMEN' as Sección,
    Uuid,
    COUNT(*) as TotalRegistros,
    COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 END) as ConSAP,
    COUNT(CASE WHEN DocumentoIdSAP IS NULL OR DocumentoIdSAP = '' THEN 1 END) as SinSAP,
    MIN(FechaCompracion) as PrimeraFecha,
    MAX(FechaCompracion) as UltimaFecha,
    DATEDIFF(MILLISECOND, MIN(FechaCompracion), MAX(FechaCompracion)) as DiferenciaMs
FROM gts_pp_Facturas
WHERE Uuid = @UUID
GROUP BY Uuid;

PRINT '';
PRINT 'DETALLE DE REGISTROS:';
PRINT '----------------------------------------';

-- Detalle
SELECT
    Id,
    DocumentoIdSAP,
    FechaCompracion,
    SUBSTRING(RutaXml, CHARINDEX('uploads\', RutaXml) + 8, 50) as ArchivoXML,
    CASE
        WHEN Id = (SELECT MIN(Id) FROM gts_pp_Facturas WHERE Uuid = @UUID)
        THEN '✅ MANTENER'
        ELSE '❌ ELIMINAR'
    END as Accion,
    CASE
        WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> ''
        THEN 'CRÍTICO'
        ELSE 'SEGURO'
    END as Riesgo
FROM gts_pp_Facturas
WHERE Uuid = @UUID
ORDER BY FechaCompracion, Id;
```

**Uso:**
1. Cambia `'TU-UUID-AQUI'` por el UUID a investigar
2. Ejecuta todo el bloque
3. Retorna resumen + detalle en formato legible

---

## 💡 EJEMPLOS DE USO

### Ejemplo 1: Buscar UUID de aff9e613 (7 duplicados en producción)

```sql
DECLARE @UUID NVARCHAR(50) = 'aff9e613-12aa-483c-9ea9-b2d581c8a294';

SELECT
    Id,
    DocumentoIdSAP,
    FechaCompracion,
    CASE
        WHEN Id = (SELECT MIN(Id) FROM gts_pp_Facturas WHERE Uuid = @UUID)
        THEN 'MANTENER'
        ELSE 'ELIMINAR'
    END as Accion
FROM gts_pp_Facturas
WHERE Uuid = @UUID
ORDER BY Id;
```

### Ejemplo 2: Buscar UUID de 74d782c3 (3 duplicados en producción)

```sql
DECLARE @UUID NVARCHAR(50) = '74d782c3-f2d1-4f20-835c-40f4c3c814b1';

SELECT
    COUNT(*) as TotalRegistros,
    DATEDIFF(MILLISECOND, MIN(FechaCompracion), MAX(FechaCompracion)) as DiferenciaMs
FROM gts_pp_Facturas
WHERE Uuid = @UUID;
```

---

## 🔍 QUERY INVERSO - Buscar UUID por Otros Criterios

### Por DocumentoIdSAP

#### Búsqueda Básica
```sql
-- Buscar registros por DocumentoIdSAP
SELECT
    Id,
    Uuid,
    DocumentoIdSAP,
    FechaCompracion,
    RutaXml,
    RutaPdf
FROM gts_pp_Facturas
WHERE DocumentoIdSAP = '5105601851'
ORDER BY FechaCompracion, Id;
```

#### Verificar si tiene Duplicados
```sql
-- Ver si este DocumentoIdSAP tiene duplicados en la BD local
SELECT
    DocumentoIdSAP,
    COUNT(DISTINCT Uuid) as UUIDs_Diferentes,
    COUNT(*) as TotalRegistros,
    CASE
        WHEN COUNT(DISTINCT Uuid) > 1
        THEN '⚠️ CRÍTICO: Múltiples UUIDs para mismo DocumentoIdSAP'
        WHEN COUNT(*) > 1
        THEN '⚠️ PROBLEMA: Duplicados con mismo UUID'
        ELSE '✅ OK: Un solo registro'
    END as Estado
FROM gts_pp_Facturas
WHERE DocumentoIdSAP = '5105601851'
GROUP BY DocumentoIdSAP;
```

#### Ver Todos los Registros del UUID
```sql
-- Si el DocumentoIdSAP tiene duplicados, ver TODOS los registros del UUID
WITH DocSAP AS (
    SELECT DISTINCT Uuid
    FROM gts_pp_Facturas
    WHERE DocumentoIdSAP = '5105601851'
)
SELECT
    f.Id,
    f.Uuid,
    f.DocumentoIdSAP,
    f.FechaCompracion,
    CASE
        WHEN f.DocumentoIdSAP = '5105601851'
        THEN '📌 Este es el que buscabas'
        WHEN f.DocumentoIdSAP IS NOT NULL AND f.DocumentoIdSAP <> ''
        THEN '⚠️ Otro DocumentoIdSAP diferente'
        ELSE '⚠️ Sin DocumentoIdSAP (no llegó a SAP)'
    END as Tipo,
    CASE
        WHEN f.Id = (SELECT MIN(Id) FROM gts_pp_Facturas WHERE Uuid = f.Uuid)
        THEN '✅ MANTENER (Primero)'
        ELSE '❌ ELIMINAR (Duplicado)'
    END as AccionLimpieza
FROM gts_pp_Facturas f
INNER JOIN DocSAP d ON f.Uuid = d.Uuid
ORDER BY f.Uuid, f.FechaCompracion, f.Id;
```

#### Comando para Producción (GTS)
```bash
# Búsqueda rápida
sqlcmd -S localhost -U sa -P "SQLAdmin01" -d GTS -Q "SELECT Id, Uuid, DocumentoIdSAP, FechaCompracion FROM gts_pp_Facturas WHERE DocumentoIdSAP = '5105601851' ORDER BY FechaCompracion, Id" -W -s "|"

# Verificar duplicados
sqlcmd -S localhost -U sa -P "SQLAdmin01" -d GTS -Q "SELECT DocumentoIdSAP, COUNT(DISTINCT Uuid) as UUIDs_Diferentes, COUNT(*) as TotalRegistros FROM gts_pp_Facturas WHERE DocumentoIdSAP = '5105601851' GROUP BY DocumentoIdSAP" -W -s "|"
```

### Por Fecha

```sql
-- Buscar duplicados creados en fecha específica
SELECT
    Uuid,
    COUNT(*) as TotalDuplicados,
    MIN(FechaCompracion) as PrimeraFecha
FROM gts_pp_Facturas
WHERE CAST(FechaCompracion AS DATE) = '2025-10-30'
GROUP BY Uuid
HAVING COUNT(*) > 1
ORDER BY COUNT(*) DESC;
```

### Por Ruta XML

```sql
-- Buscar UUID si conoces parte del nombre del archivo
SELECT Uuid, Id, RutaXml, FechaCompracion
FROM gts_pp_Facturas
WHERE RutaXml LIKE '%nombre-archivo%'
ORDER BY FechaCompracion;
```

---

## 📊 QUERY PARA OBTENER LISTA DE TODOS LOS UUIDs DUPLICADOS

```sql
-- Ver TODOS los UUIDs que tienen duplicados
SELECT
    Uuid,
    COUNT(*) as TotalRegistros,
    COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 END) as ConSAP,
    MIN(FechaCompracion) as PrimeraFecha,
    MAX(FechaCompracion) as UltimaFecha,
    DATEDIFF(MILLISECOND, MIN(FechaCompracion), MAX(FechaCompracion)) as DiferenciaMs,
    CASE
        WHEN DATEDIFF(MILLISECOND, MIN(FechaCompracion), MAX(FechaCompracion)) = 0
        THEN 'Cat-1: Doble-click'
        WHEN DATEDIFF(SECOND, MIN(FechaCompracion), MAX(FechaCompracion)) < 60
        THEN 'Cat-2: Reintentos rápidos'
        WHEN COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 END) = COUNT(*)
        THEN 'Cat-5: CRÍTICO - Todos en SAP'
        ELSE 'Cat-3/4: Otros'
    END as Categoria
FROM gts_pp_Facturas
GROUP BY Uuid
HAVING COUNT(*) > 1
ORDER BY COUNT(*) DESC, Uuid;
```

---

## ⚠️ NOTAS IMPORTANTES

### Conexión a Base de Datos Correcta

**Para ejecutar en producción (GTS):**
```bash
sqlcmd -S localhost -U sa -P "SQLAdmin01" -d GTS -Q "tu-query-aqui"
```

**Para ejecutar en pruebas (PBAQATS):**
```bash
sqlcmd -S localhost -U sa -P "SQLAdmin01" -d PBAQATS -Q "tu-query-aqui"
```

### Interpretar Resultados

- **TotalRegistros = 1**: No hay duplicados (OK)
- **TotalRegistros > 1**: Hay duplicados
- **DiferenciaMs = 0**: Doble-click (mismo milisegundo)
- **ConSAP > 0**: Algunos registros llegaron a SAP (requiere limpieza manual)
- **ConSAP = 0**: Ninguno llegó a SAP (limpieza automática segura)

### Acción de Limpieza

**Criterio:** Mantener solo el registro con **MIN(Id)** (el primero)

```sql
-- El que se MANTIENE
SELECT MIN(Id) FROM gts_pp_Facturas WHERE Uuid = 'TU-UUID';

-- Los que se ELIMINAN
SELECT Id FROM gts_pp_Facturas
WHERE Uuid = 'TU-UUID'
  AND Id NOT IN (SELECT MIN(Id) FROM gts_pp_Facturas WHERE Uuid = 'TU-UUID');
```

---

## 📁 ARCHIVOS RELACIONADOS

- `CLASIFICACION_DUPLICADOS_PRIORIZACION.sql` - Clasificación completa de 437 UUIDs
- `PLAN_LIMPIEZA_PRIORIZADO.md` - Plan de limpieza por categorías
- `FIX_DEFINITIVO_INDICE_UNICO_UUID.sql` - Creación de índice único
- `LIMPIEZA_DUPLICADOS_HISTORICOS.sql` - Script de limpieza automática
- `RESUMEN_FIX_DEFINITIVO.md` - Documentación completa del fix

---

**Generado:** 2025-10-30
**Actualizado:** 2025-10-30
**Uso:** Investigación y análisis de duplicados en gts_pp_Facturas
