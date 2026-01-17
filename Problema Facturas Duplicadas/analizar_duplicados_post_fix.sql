-- ============================================================================
-- ANÁLISIS DE DUPLICADOS POST-FIX sp_getapplock
-- Fecha: 2025-10-30
-- UUIDs reportados: aff9e613-12aa-483c-9ea9-b2d581c8a294, 74d782c3-f2d1-4f20-835c-40f4c3c814b1
-- ============================================================================

-- Query 1: Detalles completos del UUID 1
SELECT
    Id,
    Uuid,
    DocumentoIdSAP,
    FechaCompracion,
    RutaXml,
    JsonNoOrdenes,
    DATEDIFF(MILLISECOND, LAG(FechaCompracion) OVER (PARTITION BY Uuid ORDER BY FechaCompracion), FechaCompracion) as DiferenciaMs
FROM gts_pp_Facturas
WHERE Uuid = 'aff9e613-12aa-483c-9ea9-b2d581c8a294'
ORDER BY FechaCompracion;

-- Query 2: Detalles completos del UUID 2
SELECT
    Id,
    Uuid,
    DocumentoIdSAP,
    FechaCompracion,
    RutaXml,
    JsonNoOrdenes,
    DATEDIFF(MILLISECOND, LAG(FechaCompracion) OVER (PARTITION BY Uuid ORDER BY FechaCompracion), FechaCompracion) as DiferenciaMs
FROM gts_pp_Facturas
WHERE Uuid = '74d782c3-f2d1-4f20-835c-40f4c3c814b1'
ORDER BY FechaCompracion;

-- Query 3: ¿Cuántos tienen DocumentoIdSAP? (CRÍTICO)
SELECT
    Uuid,
    COUNT(*) as TotalRegistros,
    COUNT(DISTINCT DocumentoIdSAP) as DocsDistintosEnSAP,
    STRING_AGG(CAST(DocumentoIdSAP AS VARCHAR(50)), ', ') as ListaDocsSAP
FROM gts_pp_Facturas
WHERE Uuid IN ('aff9e613-12aa-483c-9ea9-b2d581c8a294', '74d782c3-f2d1-4f20-835c-40f4c3c814b1')
GROUP BY Uuid;

-- Query 4: Verificar si todos los registros son de HOY (post-deployment)
SELECT
    Uuid,
    MIN(FechaCompracion) as PrimeraFecha,
    MAX(FechaCompracion) as UltimaFecha,
    DATEDIFF(SECOND, MIN(FechaCompracion), MAX(FechaCompracion)) as DiferenciaSegundos,
    COUNT(*) as TotalRegistros
FROM gts_pp_Facturas
WHERE Uuid IN ('aff9e613-12aa-483c-9ea9-b2d581c8a294', '74d782c3-f2d1-4f20-835c-40f4c3c814b1')
GROUP BY Uuid;

-- Query 5: Ver TODOS los duplicados generados HOY (post-deployment)
WITH DuplicadosHoy AS (
    SELECT
        Uuid,
        COUNT(*) as Total,
        MAX(FechaCompracion) as UltimaFecha,
        MIN(FechaCompracion) as PrimeraFecha
    FROM gts_pp_Facturas
    WHERE FechaCompracion >= '2025-10-30 00:00:00'
    GROUP BY Uuid
    HAVING COUNT(*) > 1
)
SELECT
    Uuid,
    Total,
    PrimeraFecha,
    UltimaFecha,
    DATEDIFF(SECOND, PrimeraFecha, UltimaFecha) as DiferenciaSegundos
FROM DuplicadosHoy
ORDER BY Total DESC, UltimaFecha DESC;

-- Query 6: Verificar que el SP correcto está desplegado
SELECT
    OBJECT_NAME(object_id) as StoredProcedure,
    modify_date as UltimaModificacion,
    create_date as FechaCreacion
FROM sys.objects
WHERE name LIKE '%GTS_PRC_CompararFacturaSAP%'
    AND type = 'P';

-- Query 7: Ver el código actual del SP
EXEC sp_helptext 'GTS_PRC_CompararFacturaSAP';
