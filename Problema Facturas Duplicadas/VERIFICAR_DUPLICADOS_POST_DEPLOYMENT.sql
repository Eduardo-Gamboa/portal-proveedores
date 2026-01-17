-- =============================================
-- VERIFICAR DUPLICADOS DESPUÉS DEL DEPLOYMENT
-- =============================================
-- Base de datos: GTS (PRODUCCIÓN)
-- Fecha: 2025-10-30
-- Objetivo: Verificar si se crearon duplicados DESPUÉS del deployment del SP UPSERT
--
-- Deployment del SP UPSERT: 2025-10-29 17:15:45
-- =============================================

USE [GTS]
GO

SET NOCOUNT ON;

PRINT '╔════════════════════════════════════════════════════════╗';
PRINT '║  VERIFICACIÓN: DUPLICADOS POST-DEPLOYMENT              ║';
PRINT '╚════════════════════════════════════════════════════════╝';
PRINT '';

DECLARE @FechaDeployment DATETIME = '2025-10-29 17:15:45';

-- =============================================
-- ANÁLISIS 1: DUPLICADOS CREADOS DESPUÉS DEL DEPLOYMENT
-- =============================================
PRINT '========================================';
PRINT 'ANÁLISIS 1: Duplicados DESPUÉS del deployment';
PRINT 'Deployment: 2025-10-29 17:15:45';
PRINT '========================================';
PRINT '';

-- Buscar registros con UUID duplicado donde ALGUNO fue creado DESPUÉS del deployment
WITH DuplicadosPostDeployment AS (
    SELECT
        f.Uuid,
        COUNT(*) as TotalRegistros,
        MIN(f.FechaCompracion) as PrimeraOcurrencia,
        MAX(f.FechaCompracion) as UltimaOcurrencia,
        SUM(CASE WHEN f.FechaCompracion > @FechaDeployment THEN 1 ELSE 0 END) as RegistrosPostDeployment,
        SUM(CASE WHEN f.FechaCompracion <= @FechaDeployment THEN 1 ELSE 0 END) as RegistrosPreDeployment
    FROM [dbo].[gts_pp_Facturas] f
    GROUP BY f.Uuid
    HAVING COUNT(*) > 1  -- Solo UUIDs duplicados
)
SELECT
    Uuid,
    TotalRegistros,
    RegistrosPreDeployment,
    RegistrosPostDeployment,
    PrimeraOcurrencia,
    UltimaOcurrencia,
    CASE
        WHEN RegistrosPostDeployment >= 2 THEN '⚠️ NUEVO DUPLICADO POST-DEPLOYMENT'
        WHEN RegistrosPostDeployment = 1 THEN 'Reintento de UUID antiguo (OK si es UPDATE)'
        ELSE 'Duplicado antiguo (pre-deployment)'
    END as Diagnostico
FROM DuplicadosPostDeployment
WHERE RegistrosPostDeployment > 0  -- Solo los que tienen al menos 1 registro post-deployment
ORDER BY RegistrosPostDeployment DESC, TotalRegistros DESC;

DECLARE @NuevosDuplicados INT;
SELECT @NuevosDuplicados = COUNT(*)
FROM (
    SELECT f.Uuid, COUNT(*) as Total
    FROM [dbo].[gts_pp_Facturas] f
    WHERE f.FechaCompracion > @FechaDeployment
    GROUP BY f.Uuid
    HAVING COUNT(*) > 1
) AS NuevosDup;

PRINT '';
PRINT 'Total de UUIDs con NUEVOS duplicados (2+ registros después del deployment): ' + CAST(@NuevosDuplicados AS VARCHAR(10));
PRINT '';

-- =============================================
-- ANÁLISIS 2: DETALLE DE DUPLICADOS CRÍTICOS POST-DEPLOYMENT
-- =============================================
PRINT '========================================';
PRINT 'ANÁLISIS 2: UUIDs con 2+ registros POST-deployment';
PRINT '========================================';
PRINT '';

-- Mostrar detalle completo de UUIDs que tienen 2 o más registros DESPUÉS del deployment
-- (esto indica que el UPSERT NO funcionó)
WITH UUIDsProblematicos AS (
    SELECT Uuid
    FROM [dbo].[gts_pp_Facturas]
    WHERE FechaCompracion > @FechaDeployment
    GROUP BY Uuid
    HAVING COUNT(*) > 1
)
SELECT
    f.Id,
    f.Uuid,
    f.FechaCompracion,
    f.DocumentoIdSAP,
    DATEDIFF(SECOND, LAG(f.FechaCompracion) OVER (PARTITION BY f.Uuid ORDER BY f.FechaCompracion), f.FechaCompracion) as SegundosDesdeAnterior,
    CASE
        WHEN f.DocumentoIdSAP IS NOT NULL AND f.DocumentoIdSAP <> ''
        THEN 'CON SAP'
        ELSE 'SIN SAP'
    END as EstadoSAP
FROM [dbo].[gts_pp_Facturas] f
INNER JOIN UUIDsProblematicos u ON f.Uuid = u.Uuid
WHERE f.FechaCompracion > @FechaDeployment
ORDER BY f.Uuid, f.FechaCompracion;

PRINT '';

-- =============================================
-- ANÁLISIS 3: VERIFICAR SI SON UPDATES O INSERTS
-- =============================================
PRINT '========================================';
PRINT 'ANÁLISIS 3: Verificar si SP está haciendo UPDATE';
PRINT '========================================';
PRINT '';

-- Para cada UUID con registros post-deployment, verificar si son UPDATES o INSERTS nuevos
-- Un UPDATE mantiene el mismo Id, un INSERT crea nuevo Id
WITH UUIDsConPostDeployment AS (
    SELECT DISTINCT Uuid
    FROM [dbo].[gts_pp_Facturas]
    WHERE FechaCompracion > @FechaDeployment
    AND Uuid IN (
        SELECT Uuid
        FROM [dbo].[gts_pp_Facturas]
        GROUP BY Uuid
        HAVING COUNT(*) > 1
    )
)
SELECT
    u.Uuid,
    COUNT(DISTINCT f.Id) as TotalIdsDistintos,
    COUNT(*) as TotalRegistros,
    MIN(f.Id) as IdMinimo,
    MAX(f.Id) as IdMaximo,
    CASE
        WHEN COUNT(DISTINCT f.Id) = 1 THEN '✅ MISMO ID (UPDATE funcionó)'
        WHEN COUNT(DISTINCT f.Id) > 1 THEN '❌ MÚLTIPLES IDs (INSERTs - UPSERT NO funcionó)'
    END as Diagnostico
FROM UUIDsConPostDeployment u
INNER JOIN [dbo].[gts_pp_Facturas] f ON u.Uuid = f.Uuid
GROUP BY u.Uuid
ORDER BY COUNT(DISTINCT f.Id) DESC;

PRINT '';

-- =============================================
-- ANÁLISIS 4: ESTADÍSTICAS GENERALES
-- =============================================
PRINT '========================================';
PRINT 'ANÁLISIS 4: Estadísticas generales';
PRINT '========================================';
PRINT '';

DECLARE @TotalFacturasPostDeployment INT;
DECLARE @UUIDsUnicosPostDeployment INT;

SELECT
    @TotalFacturasPostDeployment = COUNT(*),
    @UUIDsUnicosPostDeployment = COUNT(DISTINCT Uuid)
FROM [dbo].[gts_pp_Facturas]
WHERE FechaCompracion > @FechaDeployment;

PRINT 'Total de registros creados después del deployment: ' + CAST(@TotalFacturasPostDeployment AS VARCHAR(10));
PRINT 'UUIDs únicos después del deployment: ' + CAST(@UUIDsUnicosPostDeployment AS VARCHAR(10));
PRINT 'Duplicados generados post-deployment: ' + CAST(@TotalFacturasPostDeployment - @UUIDsUnicosPostDeployment AS VARCHAR(10));
PRINT '';

-- =============================================
-- RESUMEN Y DIAGNÓSTICO
-- =============================================
PRINT '╔════════════════════════════════════════════════════════╗';
PRINT '║                    DIAGNÓSTICO                         ║';
PRINT '╚════════════════════════════════════════════════════════╝';
PRINT '';

IF @NuevosDuplicados = 0
BEGIN
    PRINT '✅ NO SE DETECTARON NUEVOS DUPLICADOS POST-DEPLOYMENT';
    PRINT '   El SP UPSERT está funcionando correctamente.';
    PRINT '';
    PRINT '   Los duplicados reportados en el análisis anterior son:';
    PRINT '   - Duplicados antiguos (creados ANTES del deployment)';
    PRINT '   - Reintentos legítimos (UUIDs antiguos reintentados después)';
END
ELSE
BEGIN
    PRINT '⚠️ SE DETECTARON ' + CAST(@NuevosDuplicados AS VARCHAR(10)) + ' NUEVOS DUPLICADOS POST-DEPLOYMENT';
    PRINT '';
    PRINT 'Posibles causas:';
    PRINT '1. El SP no está siendo usado (aplicación usa otro método)';
    PRINT '2. Hay un bug en el SP UPSERT';
    PRINT '3. Hay concurrencia extrema que supera los locks';
    PRINT '';
    PRINT 'Acciones recomendadas:';
    PRINT '1. Revisar logs de aplicación para verificar qué SP se está llamando';
    PRINT '2. Verificar si hay errores en logs de SQL Server';
    PRINT '3. Revisar ANÁLISIS 2 arriba para ver detalles de los duplicados';
END

PRINT '';
GO
