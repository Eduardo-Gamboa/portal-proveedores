-- =============================================
-- ANÁLISIS: Duplicados y sus Órdenes de Compra
-- =============================================
-- Base de datos: GTS (PRODUCCIÓN)
-- Fecha: 2025-10-30
-- Objetivo: Verificar si duplicados son reintentos legítimos o race conditions
-- =============================================

USE [GTS]
GO

SET NOCOUNT ON;

PRINT '╔════════════════════════════════════════════════════════╗';
PRINT '║  ANÁLISIS: DUPLICADOS POST-DEPLOYMENT - ÓRDENES        ║';
PRINT '╚════════════════════════════════════════════════════════╝';
PRINT '';

-- =============================================
-- ANÁLISIS 1: DUPLICADOS POST-DEPLOYMENT CON ÓRDENES
-- =============================================
PRINT '========================================';
PRINT 'ANÁLISIS 1: Duplicados con Órdenes de Compra';
PRINT '========================================';
PRINT '';

-- Los 5 UUIDs identificados anteriormente
DECLARE @UUIDs TABLE (Uuid NVARCHAR(50));

INSERT INTO @UUIDs VALUES ('aff9e613-12aa-483c-9ea9-b2d581c8a294');
INSERT INTO @UUIDs VALUES ('24D567B0-13A0-A34D-B784-766BD5D72ADD');
INSERT INTO @UUIDs VALUES ('82F1BAA8-EE7A-44A4-BC48-637D29DC5EBA');
INSERT INTO @UUIDs VALUES ('74d782c3-f2d1-4f20-835c-40f4c3c814b1');
INSERT INTO @UUIDs VALUES ('92360E76-D5D8-464B-AB47-DB81A11B3601');

-- Detalle completo de cada duplicado
SELECT
    f.Id,
    f.Uuid,
    f.FechaCompracion,
    f.DocumentoIdSAP,
    f.JsonNoOrdenes,
    f.RutaXml,
    f.RutaPdf,
    -- Calcular diferencia con el registro anterior del mismo UUID
    DATEDIFF(MILLISECOND,
        LAG(f.FechaCompracion) OVER (PARTITION BY f.Uuid ORDER BY f.FechaCompracion),
        f.FechaCompracion
    ) as MilisegundosDesdeAnterior,
    -- Verificar si JsonNoOrdenes es igual al anterior
    CASE
        WHEN f.JsonNoOrdenes = LAG(f.JsonNoOrdenes) OVER (PARTITION BY f.Uuid ORDER BY f.FechaCompracion)
        THEN 'MISMO JSON'
        ELSE 'JSON DIFERENTE'
    END as ComparacionJSON,
    -- Verificar si RutaXml es igual al anterior
    CASE
        WHEN f.RutaXml = LAG(f.RutaXml) OVER (PARTITION BY f.Uuid ORDER BY f.FechaCompracion)
        THEN 'MISMA RUTA'
        ELSE 'RUTA DIFERENTE'
    END as ComparacionRuta
FROM [dbo].[gts_pp_Facturas] f
INNER JOIN @UUIDs u ON f.Uuid = u.Uuid
ORDER BY f.Uuid, f.FechaCompracion;

PRINT '';
GO

-- =============================================
-- ANÁLISIS 2: EXTRAER ÓRDENES DE COMPRA
-- =============================================
PRINT '========================================';
PRINT 'ANÁLISIS 2: Órdenes extraídas del JSON';
PRINT '========================================';
PRINT '';

-- Declarar UUIDs
DECLARE @UUIDs2 TABLE (Uuid NVARCHAR(50));

INSERT INTO @UUIDs2 VALUES ('aff9e613-12aa-483c-9ea9-b2d581c8a294');
INSERT INTO @UUIDs2 VALUES ('24D567B0-13A0-A34D-B784-766BD5D72ADD');
INSERT INTO @UUIDs2 VALUES ('82F1BAA8-EE7A-44A4-BC48-637D29DC5EBA');
INSERT INTO @UUIDs2 VALUES ('74d782c3-f2d1-4f20-835c-40f4c3c814b1');
INSERT INTO @UUIDs2 VALUES ('92360E76-D5D8-464B-AB47-DB81A11B3601');

-- Extraer y mostrar órdenes de compra
SELECT
    f.Id,
    f.Uuid,
    f.FechaCompracion,
    f.JsonNoOrdenes,
    -- Intentar extraer primer elemento del JSON array
    CASE
        WHEN ISJSON(f.JsonNoOrdenes) = 1
        THEN JSON_VALUE(f.JsonNoOrdenes, '$[0]')
        ELSE f.JsonNoOrdenes
    END as PrimeraOrden,
    -- Mostrar JSON completo
    f.JsonNoOrdenes as JSONCompleto
FROM [dbo].[gts_pp_Facturas] f
INNER JOIN @UUIDs2 u ON f.Uuid = u.Uuid
ORDER BY f.Uuid, f.FechaCompracion;

PRINT '';
GO

-- =============================================
-- ANÁLISIS 3: RESUMEN POR UUID
-- =============================================
PRINT '========================================';
PRINT 'ANÁLISIS 3: Resumen por UUID';
PRINT '========================================';
PRINT '';

DECLARE @UUIDs3 TABLE (Uuid NVARCHAR(50));

INSERT INTO @UUIDs3 VALUES ('aff9e613-12aa-483c-9ea9-b2d581c8a294');
INSERT INTO @UUIDs3 VALUES ('24D567B0-13A0-A34D-B784-766BD5D72ADD');
INSERT INTO @UUIDs3 VALUES ('82F1BAA8-EE7A-44A4-BC48-637D29DC5EBA');
INSERT INTO @UUIDs3 VALUES ('74d782c3-f2d1-4f20-835c-40f4c3c814b1');
INSERT INTO @UUIDs3 VALUES ('92360E76-D5D8-464B-AB47-DB81A11B3601');

SELECT
    f.Uuid,
    COUNT(*) as TotalDuplicados,
    MIN(f.FechaCompracion) as PrimeraOcurrencia,
    MAX(f.FechaCompracion) as UltimaOcurrencia,
    DATEDIFF(SECOND, MIN(f.FechaCompracion), MAX(f.FechaCompracion)) as DiferenciaSegundos,
    DATEDIFF(MILLISECOND, MIN(f.FechaCompracion), MAX(f.FechaCompracion)) as DiferenciaMilisegundos,
    -- Verificar si todas las rutas son iguales
    COUNT(DISTINCT f.RutaXml) as RutasDistintas,
    -- Verificar si todos los JSON son iguales
    COUNT(DISTINCT f.JsonNoOrdenes) as JSONsDistintos,
    -- Mostrar JSON de órdenes
    MIN(f.JsonNoOrdenes) as JSONOrdenesEjemplo,
    -- Diagnóstico
    CASE
        WHEN DATEDIFF(MILLISECOND, MIN(f.FechaCompracion), MAX(f.FechaCompracion)) < 100
        THEN 'CONCURRENCIA (< 100ms) - Probablemente race condition'
        WHEN DATEDIFF(SECOND, MIN(f.FechaCompracion), MAX(f.FechaCompracion)) > 5
        THEN 'REINTENTOS (> 5s) - Probablemente usuario reintentando'
        ELSE 'INDETERMINADO'
    END as Diagnostico
FROM [dbo].[gts_pp_Facturas] f
INNER JOIN @UUIDs3 u ON f.Uuid = u.Uuid
GROUP BY f.Uuid
ORDER BY COUNT(*) DESC;

PRINT '';
GO

-- =============================================
-- ANÁLISIS 4: VERIFICAR SI SON ARCHIVOS DIFERENTES
-- =============================================
PRINT '========================================';
PRINT 'ANÁLISIS 4: Comparación de archivos';
PRINT '========================================';
PRINT '';

DECLARE @UUIDs4 TABLE (Uuid NVARCHAR(50));

INSERT INTO @UUIDs4 VALUES ('aff9e613-12aa-483c-9ea9-b2d581c8a294');
INSERT INTO @UUIDs4 VALUES ('24D567B0-13A0-A34D-B784-766BD5D72ADD');
INSERT INTO @UUIDs4 VALUES ('82F1BAA8-EE7A-44A4-BC48-637D29DC5EBA');
INSERT INTO @UUIDs4 VALUES ('74d782c3-f2d1-4f20-835c-40f4c3c814b1');
INSERT INTO @UUIDs4 VALUES ('92360E76-D5D8-464B-AB47-DB81A11B3601');

-- Analizar si los nombres de archivos son diferentes
SELECT
    f.Uuid,
    f.Id,
    f.FechaCompracion,
    -- Extraer nombre del archivo XML
    REVERSE(SUBSTRING(REVERSE(f.RutaXml), 1, CHARINDEX('\', REVERSE(f.RutaXml)) - 1)) as NombreArchivoXML,
    -- Verificar si es el mismo archivo
    CASE
        WHEN REVERSE(SUBSTRING(REVERSE(f.RutaXml), 1, CHARINDEX('\', REVERSE(f.RutaXml)) - 1)) =
             LAG(REVERSE(SUBSTRING(REVERSE(f.RutaXml), 1, CHARINDEX('\', REVERSE(f.RutaXml)) - 1)))
                OVER (PARTITION BY f.Uuid ORDER BY f.FechaCompracion)
        THEN 'MISMO ARCHIVO'
        ELSE 'ARCHIVO DIFERENTE'
    END as ComparacionArchivo,
    f.RutaXml
FROM [dbo].[gts_pp_Facturas] f
INNER JOIN @UUIDs4 u ON f.Uuid = u.Uuid
ORDER BY f.Uuid, f.FechaCompracion;

PRINT '';
GO

-- =============================================
-- RESUMEN Y DIAGNÓSTICO
-- =============================================
PRINT '╔════════════════════════════════════════════════════════╗';
PRINT '║                    DIAGNÓSTICO                         ║';
PRINT '╚════════════════════════════════════════════════════════╝';
PRINT '';
PRINT 'Posibles escenarios:';
PRINT '';
PRINT '1. RACE CONDITION (concurrencia):';
PRINT '   - Diferencia < 100ms';
PRINT '   - MISMO JSON, MISMA ruta, MISMO archivo';
PRINT '   - Solución: sp_getapplock';
PRINT '';
PRINT '2. REINTENTOS LEGÍTIMOS (usuario reintenta tras error SAP):';
PRINT '   - Diferencia > 5 segundos';
PRINT '   - MISMO JSON, rutas DIFERENTES (timestamp diferente)';
PRINT '   - SP UPSERT DEBERÍA hacer UPDATE (pero está haciendo INSERT)';
PRINT '   - Solución: Investigar por qué UPSERT no detecta UUID existente';
PRINT '';
PRINT '3. CARGA MÚLTIPLE (usuario carga mismo XML varias veces):';
PRINT '   - JSONs DIFERENTES';
PRINT '   - Rutas DIFERENTES';
PRINT '   - Puede ser intencional o error del usuario';
PRINT '';
GO
