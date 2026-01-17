-- =============================================
-- ANÁLISIS DE DUPLICADOS EN PRODUCCIÓN
-- =============================================
-- Base de datos: GTS (PRODUCCIÓN)
-- Fecha: 2025-10-29
-- Objetivo: Identificar y analizar facturas duplicadas por UUID
-- =============================================

USE [GTS]
GO

SET NOCOUNT ON;

PRINT '╔════════════════════════════════════════════════════════╗';
PRINT '║     ANÁLISIS DE DUPLICADOS - gts_pp_Facturas           ║';
PRINT '╚════════════════════════════════════════════════════════╝';
PRINT '';

-- =============================================
-- PARTE 1: RESUMEN EJECUTIVO DE DUPLICADOS
-- =============================================
PRINT '========================================';
PRINT 'RESUMEN EJECUTIVO';
PRINT '========================================';
PRINT '';

SELECT
    COUNT(DISTINCT UUID) as TotalUUIDsDuplicados,
    SUM(CantidadDuplicados - 1) as TotalRegistrosDuplicados,
    MAX(CantidadDuplicados) as MaxDuplicadosPorUUID,
    MIN(CantidadDuplicados) as MinDuplicadosPorUUID
FROM (
    SELECT UUID, COUNT(*) as CantidadDuplicados
    FROM [dbo].[gts_pp_Facturas]
    GROUP BY UUID
    HAVING COUNT(*) > 1
) AS Duplicados;

PRINT '';
PRINT '========================================';
PRINT 'TOP 10 UUIDs MÁS DUPLICADOS';
PRINT '========================================';
PRINT '';

SELECT TOP 10
    UUID,
    COUNT(*) as TotalDuplicados,
    MIN(FechaCompracion) as PrimeraOcurrencia,
    MAX(FechaCompracion) as UltimaOcurrencia,
    DATEDIFF(SECOND, MIN(FechaCompracion), MAX(FechaCompracion)) as DiferenciaSegundos,
    SUM(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 ELSE 0 END) as ConDocumentoSAP,
    SUM(CASE WHEN DocumentoIdSAP IS NULL OR DocumentoIdSAP = '' THEN 1 ELSE 0 END) as SinDocumentoSAP
FROM [dbo].[gts_pp_Facturas]
GROUP BY UUID
HAVING COUNT(*) > 1
ORDER BY COUNT(*) DESC;

PRINT '';

-- =============================================
-- PARTE 2: DETALLE COMPLETO DE DUPLICADOS
-- =============================================
PRINT '========================================';
PRINT 'DETALLE COMPLETO DE DUPLICADOS';
PRINT '========================================';
PRINT '';

-- Query principal con toda la información relevante
WITH DuplicadosDetalle AS (
    SELECT
        f.Id,
        f.Uuid,
        f.DocumentoIdSAP,
        f.FechaCompracion,
        f.RutaXml,
        f.RutaPdf,
        f.JsonNoOrdenes,
        f.JsonComparacion,
        f.JsonComprobante,
        -- Análisis de prioridad para decidir cuál mantener
        ROW_NUMBER() OVER (
            PARTITION BY f.Uuid
            ORDER BY
                CASE
                    WHEN f.DocumentoIdSAP IS NOT NULL AND f.DocumentoIdSAP <> ''
                    THEN 0  -- Prioridad 1: Con DocumentoIdSAP (procesado en SAP)
                    ELSE 1  -- Prioridad 2: Sin DocumentoIdSAP
                END,
                f.FechaCompracion DESC  -- Más reciente primero
        ) as Prioridad,
        -- Contar cuántos duplicados tiene este UUID
        COUNT(*) OVER (PARTITION BY f.Uuid) as TotalDuplicados,
        -- Información adicional
        CASE
            WHEN f.DocumentoIdSAP IS NOT NULL AND f.DocumentoIdSAP <> ''
            THEN 'PROCESADO EN SAP'
            ELSE 'PENDIENTE/FALLIDO'
        END as EstadoProcesamiento,
        CASE
            WHEN ROW_NUMBER() OVER (
                PARTITION BY f.Uuid
                ORDER BY
                    CASE WHEN f.DocumentoIdSAP IS NOT NULL AND f.DocumentoIdSAP <> '' THEN 0 ELSE 1 END,
                    f.FechaCompracion DESC
            ) = 1
            THEN 'MANTENER'
            ELSE 'ELIMINAR'
        END as AccionSugerida
    FROM [dbo].[gts_pp_Facturas] f
    WHERE f.Uuid IN (
        SELECT Uuid
        FROM [dbo].[gts_pp_Facturas]
        GROUP BY Uuid
        HAVING COUNT(*) > 1
    )
)
SELECT
    Uuid,
    TotalDuplicados,
    Id,
    Prioridad,
    AccionSugerida,
    EstadoProcesamiento,
    DocumentoIdSAP,
    FechaCompracion,
    DATEDIFF(SECOND,
        LAG(FechaCompracion) OVER (PARTITION BY Uuid ORDER BY FechaCompracion),
        FechaCompracion
    ) as SegundosDesdeAnterior,
    RutaXml,
    RutaPdf,
    JsonNoOrdenes,
    LEFT(JsonComparacion, 100) + '...' as JsonComparacion_Preview,
    LEFT(JsonComprobante, 100) + '...' as JsonComprobante_Preview
FROM DuplicadosDetalle
ORDER BY
    TotalDuplicados DESC,  -- UUIDs con más duplicados primero
    Uuid,
    Prioridad;

PRINT '';

-- =============================================
-- PARTE 3: ANÁLISIS POR CATEGORÍAS
-- =============================================
PRINT '========================================';
PRINT 'ANÁLISIS POR CATEGORÍAS';
PRINT '========================================';
PRINT '';

-- Duplicados por diferencia de tiempo
PRINT '1. DUPLICADOS POR DIFERENCIA DE TIEMPO';
PRINT '---------------------------------------';

WITH TiempoDuplicados AS (
    SELECT
        UUID,
        COUNT(*) as Total,
        DATEDIFF(SECOND, MIN(FechaCompracion), MAX(FechaCompracion)) as DiferenciaSegundos
    FROM [dbo].[gts_pp_Facturas]
    GROUP BY UUID
    HAVING COUNT(*) > 1
)
SELECT
    CASE
        WHEN DiferenciaSegundos = 0 THEN '0 segundos (simultáneo/double-click)'
        WHEN DiferenciaSegundos < 5 THEN '1-4 segundos (double-click probable)'
        WHEN DiferenciaSegundos < 60 THEN '5-59 segundos (reintento rápido)'
        WHEN DiferenciaSegundos < 3600 THEN '1-59 minutos (reintento normal)'
        ELSE '1+ horas (reintento posterior)'
    END as Categoria,
    COUNT(*) as CantidadUUIDs,
    SUM(Total - 1) as RegistrosDuplicados
FROM TiempoDuplicados
GROUP BY
    CASE
        WHEN DiferenciaSegundos = 0 THEN '0 segundos (simultáneo/double-click)'
        WHEN DiferenciaSegundos < 5 THEN '1-4 segundos (double-click probable)'
        WHEN DiferenciaSegundos < 60 THEN '5-59 segundos (reintento rápido)'
        WHEN DiferenciaSegundos < 3600 THEN '1-59 minutos (reintento normal)'
        ELSE '1+ horas (reintento posterior)'
    END
ORDER BY CantidadUUIDs DESC;

PRINT '';
PRINT '2. DUPLICADOS POR ESTADO DE PROCESAMIENTO SAP';
PRINT '-----------------------------------------------';

WITH EstadoSAP AS (
    SELECT
        UUID,
        COUNT(*) as Total,
        SUM(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 ELSE 0 END) as ConSAP,
        SUM(CASE WHEN DocumentoIdSAP IS NULL OR DocumentoIdSAP = '' THEN 1 ELSE 0 END) as SinSAP
    FROM [dbo].[gts_pp_Facturas]
    GROUP BY UUID
    HAVING COUNT(*) > 1
)
SELECT
    CASE
        WHEN ConSAP = Total THEN 'Todos con DocumentoIdSAP (duplicados exitosos)'
        WHEN SinSAP = Total THEN 'Todos sin DocumentoIdSAP (duplicados fallidos)'
        WHEN ConSAP > 0 AND SinSAP > 0 THEN 'Mixto (algunos exitosos, otros fallidos)'
        ELSE 'Indeterminado'
    END as Categoria,
    COUNT(*) as CantidadUUIDs,
    SUM(Total - 1) as RegistrosDuplicados
FROM EstadoSAP
GROUP BY
    CASE
        WHEN ConSAP = Total THEN 'Todos con DocumentoIdSAP (duplicados exitosos)'
        WHEN SinSAP = Total THEN 'Todos sin DocumentoIdSAP (duplicados fallidos)'
        WHEN ConSAP > 0 AND SinSAP > 0 THEN 'Mixto (algunos exitosos, otros fallidos)'
        ELSE 'Indeterminado'
    END
ORDER BY CantidadUUIDs DESC;

PRINT '';

-- =============================================
-- PARTE 4: QUERY PARA LIMPIEZA (COMENTADO - NO EJECUTAR)
-- =============================================
PRINT '========================================';
PRINT 'SCRIPT DE LIMPIEZA (COMENTADO)';
PRINT '========================================';
PRINT '';
PRINT 'El siguiente query está comentado por seguridad.';
PRINT 'Revisa los resultados del análisis antes de ejecutar limpieza.';
PRINT 'Ver archivo: SCRIPT_LIMPIEZA_DUPLICADOS.sql';
PRINT '';

-- =============================================
-- RESUMEN FINAL
-- =============================================
PRINT '╔════════════════════════════════════════════════════════╗';
PRINT '║                    RESUMEN FINAL                       ║';
PRINT '╚════════════════════════════════════════════════════════╝';
PRINT '';

DECLARE @TotalUUIDs INT;
DECLARE @TotalRegistros INT;
DECLARE @RegistrosEliminar INT;

SELECT
    @TotalUUIDs = COUNT(DISTINCT UUID),
    @TotalRegistros = COUNT(*),
    @RegistrosEliminar = COUNT(*) - COUNT(DISTINCT UUID)
FROM [dbo].[gts_pp_Facturas]
WHERE UUID IN (
    SELECT UUID
    FROM [dbo].[gts_pp_Facturas]
    GROUP BY UUID
    HAVING COUNT(*) > 1
);

PRINT 'UUIDs con duplicados: ' + CAST(@TotalUUIDs AS VARCHAR(10));
PRINT 'Total de registros duplicados: ' + CAST(@TotalRegistros AS VARCHAR(10));
PRINT 'Registros a eliminar (sugerido): ' + CAST(@RegistrosEliminar AS VARCHAR(10));
PRINT '';
PRINT 'IMPORTANTE: Revisar detalle antes de eliminar registros.';
PRINT '';

GO
