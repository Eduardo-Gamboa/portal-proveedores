-- ============================================================================
-- QUERY MONITOREO: Detectar Nuevos Duplicados Después de Fix Frontend
-- ============================================================================
-- Uso: Ejecutar cada 4-6 horas durante 48 horas en PBAQATS (Test)
-- Objetivo: Confirmar que HandleSaveClick previene nuevos duplicados
-- Fecha deployment fix: 2025-10-30
-- ============================================================================

-- PASO 1: Nuevos duplicados creados HOY
SELECT
    Uuid,
    COUNT(*) as TotalRegistros,
    MIN(FechaCompracion) as PrimerIntento,
    MAX(FechaCompracion) as UltimoIntento,
    DATEDIFF(SECOND, MIN(FechaCompracion), MAX(FechaCompracion)) as SegundosEntre,
    SUM(CASE WHEN DocumentoIdSAP IS NOT NULL THEN 1 ELSE 0 END) as ConSAP,
    MAX(Id) as UltimoId
FROM gts_pp_Facturas
WHERE CAST(FechaCompracion AS DATE) = CAST(GETDATE() AS DATE)
GROUP BY Uuid
HAVING COUNT(*) > 1
ORDER BY MAX(FechaCompracion) DESC;

-- PASO 2: Detalle de duplicados creados HOY (si hay)
SELECT
    f.Id,
    f.Uuid,
    f.DocumentoIdSAP,
    f.FechaCompracion,
    f.Estado,
    f.JsonNoOrdenes,
    CASE
        WHEN f.DocumentoIdSAP IS NOT NULL THEN '✅ Enviado a SAP'
        ELSE '⏳ En proceso'
    END as Resultado
FROM gts_pp_Facturas f
WHERE f.Uuid IN (
    SELECT Uuid
    FROM gts_pp_Facturas
    WHERE CAST(FechaCompracion AS DATE) = CAST(GETDATE() AS DATE)
    GROUP BY Uuid
    HAVING COUNT(*) > 1
)
ORDER BY f.Uuid, f.FechaCompracion;

-- PASO 3: Resumen últimas 24 horas
SELECT
    CAST(FechaCompracion AS DATE) as Fecha,
    COUNT(DISTINCT Uuid) as TotalFacturas,
    SUM(CASE WHEN Uuid IN (
        SELECT Uuid FROM gts_pp_Facturas
        GROUP BY Uuid HAVING COUNT(*) > 1
    ) THEN 1 ELSE 0 END) as FacturasConDuplicados,
    COUNT(*) - COUNT(DISTINCT Uuid) as DuplicadosCreados
FROM gts_pp_Facturas
WHERE FechaCompracion >= DATEADD(HOUR, -24, GETDATE())
GROUP BY CAST(FechaCompracion AS DATE);

-- PASO 4: Verificar integridad del fix (debe retornar 0 filas)
-- Si retorna filas, significa que se creó duplicado en < 1 segundo (problema de race condition)
SELECT
    Uuid,
    COUNT(*) as Registros,
    MIN(FechaCompracion) as Primera,
    MAX(FechaCompracion) as Ultima,
    DATEDIFF(MILLISECOND, MIN(FechaCompracion), MAX(FechaCompracion)) as Milisegundos
FROM gts_pp_Facturas
WHERE CAST(FechaCompracion AS DATE) = CAST(GETDATE() AS DATE)
GROUP BY Uuid
HAVING COUNT(*) > 1
  AND DATEDIFF(MILLISECOND, MIN(FechaCompracion), MAX(FechaCompracion)) < 1000;

-- ============================================================================
-- INTERPRETACIÓN DE RESULTADOS:
-- ============================================================================
-- PASO 1: Debe retornar 0 filas si el fix funciona correctamente
-- PASO 2: Solo se ejecuta si PASO 1 encuentra duplicados
-- PASO 3: "DuplicadosCreados" debe ser 0 para las últimas 24 horas
-- PASO 4: Debe retornar 0 filas (duplicados en < 1 segundo = race condition)
--
-- ✅ ÉXITO: Todos los queries retornan 0 filas
-- ⚠️ PROBLEMA: Si algún query retorna filas, el fix no está funcionando
-- ============================================================================
