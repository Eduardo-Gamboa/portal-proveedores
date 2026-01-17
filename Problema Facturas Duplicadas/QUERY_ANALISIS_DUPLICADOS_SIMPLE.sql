-- =============================================
-- ANÁLISIS DE DUPLICADOS - VERSIÓN SIMPLE Y LIGERA
-- =============================================
-- Base de datos: GTS (PRODUCCIÓN)
-- Fecha: 2025-10-29
-- Objetivo: Identificar duplicados sin sobrecargar el servidor
-- =============================================

USE [GTS]
GO

SET NOCOUNT ON;

PRINT '╔════════════════════════════════════════════════════════╗';
PRINT '║     ANÁLISIS DE DUPLICADOS (VERSIÓN SIMPLE)            ║';
PRINT '╚════════════════════════════════════════════════════════╝';
PRINT '';

-- =============================================
-- QUERY 1: CONTEO SIMPLE DE DUPLICADOS
-- =============================================
PRINT '========================================';
PRINT 'QUERY 1: Conteo simple de duplicados';
PRINT '========================================';
PRINT '';

SELECT
    COUNT(*) as TotalUUIDsDuplicados
FROM (
    SELECT UUID
    FROM [dbo].[gts_pp_Facturas]
    GROUP BY UUID
    HAVING COUNT(*) > 1
) AS Duplicados;

PRINT '';

-- =============================================
-- QUERY 2: TOP 20 UUIDs MÁS DUPLICADOS (SIMPLE)
-- =============================================
PRINT '========================================';
PRINT 'QUERY 2: Top 20 UUIDs más duplicados';
PRINT '========================================';
PRINT '';

SELECT TOP 20
    UUID,
    COUNT(*) as TotalDuplicados
FROM [dbo].[gts_pp_Facturas]
GROUP BY UUID
HAVING COUNT(*) > 1
ORDER BY COUNT(*) DESC;

PRINT '';

-- =============================================
-- QUERY 3: DETALLE DEL UUID MÁS DUPLICADO
-- =============================================
PRINT '========================================';
PRINT 'QUERY 3: Detalle del UUID más duplicado';
PRINT '========================================';
PRINT '';

DECLARE @UUIDMasDuplicado NVARCHAR(50);

SELECT TOP 1 @UUIDMasDuplicado = UUID
FROM [dbo].[gts_pp_Facturas]
GROUP BY UUID
HAVING COUNT(*) > 1
ORDER BY COUNT(*) DESC;

IF @UUIDMasDuplicado IS NOT NULL
BEGIN
    PRINT 'Analizando UUID: ' + @UUIDMasDuplicado;
    PRINT '';

    SELECT
        Id,
        Uuid,
        DocumentoIdSAP,
        FechaCompracion,
        DATEDIFF(SECOND,
            LAG(FechaCompracion) OVER (ORDER BY FechaCompracion),
            FechaCompracion
        ) as SegundosDesdeAnterior,
        CASE
            WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> ''
            THEN 'CON SAP'
            ELSE 'SIN SAP'
        END as Estado,
        RutaXml
    FROM [dbo].[gts_pp_Facturas]
    WHERE UUID = @UUIDMasDuplicado
    ORDER BY FechaCompracion;
END
ELSE
BEGIN
    PRINT 'No se encontraron duplicados.';
END

PRINT '';

-- =============================================
-- QUERY 4: ESTADÍSTICAS POR FECHA
-- =============================================
PRINT '========================================';
PRINT 'QUERY 4: Duplicados por fecha';
PRINT '========================================';
PRINT '';

SELECT
    CONVERT(DATE, FechaCompracion) as Fecha,
    COUNT(*) as RegistrosDelDia,
    COUNT(DISTINCT UUID) as UUIDsUnicos,
    COUNT(*) - COUNT(DISTINCT UUID) as DuplicadosDelDia
FROM [dbo].[gts_pp_Facturas]
WHERE FechaCompracion >= DATEADD(DAY, -30, GETDATE())
GROUP BY CONVERT(DATE, FechaCompracion)
HAVING COUNT(*) - COUNT(DISTINCT UUID) > 0
ORDER BY Fecha DESC;

PRINT '';

-- =============================================
-- QUERY 5: DUPLICADOS CON/SIN DOCUMENTO SAP
-- =============================================
PRINT '========================================';
PRINT 'QUERY 5: Estado de duplicados (SAP)';
PRINT '========================================';
PRINT '';

SELECT
    CASE
        WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> ''
        THEN 'CON DocumentoIdSAP'
        ELSE 'SIN DocumentoIdSAP'
    END as Estado,
    COUNT(*) as TotalRegistros
FROM [dbo].[gts_pp_Facturas]
WHERE UUID IN (
    SELECT UUID
    FROM [dbo].[gts_pp_Facturas]
    GROUP BY UUID
    HAVING COUNT(*) > 1
)
GROUP BY
    CASE
        WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> ''
        THEN 'CON DocumentoIdSAP'
        ELSE 'SIN DocumentoIdSAP'
    END;

PRINT '';

-- =============================================
-- QUERY 6: SAMPLE DE 10 UUIDs DUPLICADOS ALEATORIOS
-- =============================================
PRINT '========================================';
PRINT 'QUERY 6: Sample de UUIDs duplicados';
PRINT '========================================';
PRINT '';

WITH DuplicadosUUIDs AS (
    SELECT TOP 10 UUID, COUNT(*) as Total
    FROM [dbo].[gts_pp_Facturas]
    GROUP BY UUID
    HAVING COUNT(*) > 1
    ORDER BY NEWID()  -- Orden aleatorio
)
SELECT
    d.UUID,
    d.Total as TotalDuplicados,
    f.Id,
    f.DocumentoIdSAP,
    f.FechaCompracion
FROM DuplicadosUUIDs d
INNER JOIN [dbo].[gts_pp_Facturas] f ON d.UUID = f.UUID
ORDER BY d.UUID, f.FechaCompracion;

PRINT '';

-- =============================================
-- QUERY 7: EXPORTAR LISTA DE UUIDs DUPLICADOS
-- =============================================
PRINT '========================================';
PRINT 'QUERY 7: Lista completa de UUIDs duplicados';
PRINT '========================================';
PRINT '';
PRINT 'Ejecutando query... (puede tardar un momento)';
PRINT '';

SELECT
    UUID,
    COUNT(*) as TotalDuplicados,
    MIN(FechaCompracion) as PrimeraOcurrencia,
    MAX(FechaCompracion) as UltimaOcurrencia,
    DATEDIFF(SECOND, MIN(FechaCompracion), MAX(FechaCompracion)) as DiferenciaSegundos,
    SUM(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 ELSE 0 END) as ConSAP,
    SUM(CASE WHEN DocumentoIdSAP IS NULL OR DocumentoIdSAP = '' THEN 1 ELSE 0 END) as SinSAP
FROM [dbo].[gts_pp_Facturas]
GROUP BY UUID
HAVING COUNT(*) > 1
ORDER BY COUNT(*) DESC;

PRINT '';
PRINT '========================================';
PRINT 'ANÁLISIS COMPLETADO';
PRINT '========================================';
PRINT '';

GO
