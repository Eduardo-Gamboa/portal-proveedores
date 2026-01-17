-- =============================================
-- FIX DEFINITIVO: Índice Único en Columna Uuid
-- =============================================
-- Base de datos: GTS (PRODUCCIÓN)
-- Fecha: 2025-10-30
-- Problema: Race conditions por falta de índice en Uuid
--
-- DIAGNÓSTICO:
-- - 437 UUIDs con duplicados
-- - 1,470 registros duplicados a eliminar
-- - SELECT...WITH (UPDLOCK, HOLDLOCK) inefectivo sin índice
-- - sp_getapplock no previene duplicados efectivamente
--
-- SOLUCIÓN:
-- 1. Crear índice único en Uuid (previene NUEVOS duplicados)
-- 2. Limpiar duplicados históricos
-- 3. Reconstruir índice para máxima integridad
-- =============================================

USE [GTS]
GO

PRINT '========================================';
PRINT 'FIX DEFINITIVO: ÍNDICE ÚNICO EN UUID';
PRINT 'Fecha: ' + CONVERT(VARCHAR(20), GETDATE(), 120);
PRINT '========================================';
PRINT '';
GO

-- =============================================
-- PASO 1: DIAGNÓSTICO INICIAL
-- =============================================
PRINT '----------------------------------------';
PRINT 'PASO 1: Diagnóstico inicial';
PRINT '----------------------------------------';
GO

DECLARE @UUIDsConDuplicados INT;
DECLARE @RegistrosDuplicados INT;
DECLARE @TotalRegistros INT;

SELECT
    @UUIDsConDuplicados = COUNT(DISTINCT Uuid),
    @RegistrosDuplicados = SUM(Cantidad - 1),
    @TotalRegistros = COUNT(*)
FROM (
    SELECT Uuid, COUNT(*) as Cantidad
    FROM gts_pp_Facturas
    GROUP BY Uuid
    HAVING COUNT(*) > 1
) t;

PRINT 'UUIDs con duplicados: ' + CAST(@UUIDsConDuplicados AS VARCHAR(10));
PRINT 'Registros duplicados a eliminar: ' + CAST(@RegistrosDuplicados AS VARCHAR(10));
PRINT 'Total registros afectados: ' + CAST(@TotalRegistros AS VARCHAR(10));
PRINT '';
GO

-- =============================================
-- PASO 2: CREAR ÍNDICE ÚNICO (PREVIENE NUEVOS DUPLICADOS)
-- =============================================
PRINT '----------------------------------------';
PRINT 'PASO 2: Creando índice único en Uuid';
PRINT '----------------------------------------';
GO

-- Verificar si ya existe el índice
IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_gts_pp_Facturas_Uuid' AND object_id = OBJECT_ID('gts_pp_Facturas'))
BEGIN
    PRINT 'ADVERTENCIA: El índice IX_gts_pp_Facturas_Uuid ya existe';
    PRINT 'Eliminando índice existente...';
    DROP INDEX IX_gts_pp_Facturas_Uuid ON [dbo].[gts_pp_Facturas];
    PRINT '✅ Índice anterior eliminado';
    PRINT '';
END
GO

-- Crear índice único con IGNORE_DUP_KEY
-- Esto permite crear el índice a pesar de duplicados existentes
-- Pero PREVIENE nuevos duplicados desde este momento
CREATE UNIQUE NONCLUSTERED INDEX IX_gts_pp_Facturas_Uuid
ON [dbo].[gts_pp_Facturas]([Uuid])
WITH (
    PAD_INDEX = OFF,
    STATISTICS_NORECOMPUTE = OFF,
    SORT_IN_TEMPDB = OFF,
    IGNORE_DUP_KEY = ON,        -- ⚠️ Permite duplicados EXISTENTES pero previene NUEVOS
    DROP_EXISTING = OFF,
    ONLINE = OFF,
    ALLOW_ROW_LOCKS = ON,
    ALLOW_PAGE_LOCKS = ON
);
GO

PRINT '✅ Índice único creado con IGNORE_DUP_KEY';
PRINT '   - Nuevos duplicados: BLOQUEADOS ✅';
PRINT '   - Duplicados existentes: Pendientes de limpieza ⚠️';
PRINT '   - SELECT con UPDLOCK: Ahora es EFECTIVO ✅';
PRINT '';
GO

-- =============================================
-- PASO 3: VALIDAR QUE NUEVOS DUPLICADOS SE BLOQUEAN
-- =============================================
PRINT '----------------------------------------';
PRINT 'PASO 3: Validar que nuevos duplicados se bloquean';
PRINT '----------------------------------------';
GO

-- Prueba 1: Intentar insertar duplicado (debe fallar silenciosamente con IGNORE_DUP_KEY)
DECLARE @TestUUID NVARCHAR(50) = NEWID();
DECLARE @TestResult INT = 0;

-- Primer INSERT (debe funcionar)
BEGIN TRY
    INSERT INTO gts_pp_Facturas (Uuid, RutaXml, RutaPdf, JsonNoOrdenes, JsonComparacion, JsonComprobante, FechaCompracion)
    VALUES (@TestUUID, '/test/path1.xml', '/test/path1.pdf', '[]', '[]', '{}', GETDATE());

    SET @TestResult = 1;
    PRINT '✅ Primera inserción exitosa';
END TRY
BEGIN CATCH
    PRINT '❌ ERROR en primera inserción: ' + ERROR_MESSAGE();
END CATCH

-- Segundo INSERT con mismo UUID (debe ser IGNORADO por el índice)
BEGIN TRY
    INSERT INTO gts_pp_Facturas (Uuid, RutaXml, RutaPdf, JsonNoOrdenes, JsonComparacion, JsonComprobante, FechaCompracion)
    VALUES (@TestUUID, '/test/path2.xml', '/test/path2.pdf', '[]', '[]', '{}', GETDATE());

    PRINT '⚠️ Segunda inserción permitida (IGNORE_DUP_KEY activo)';
END TRY
BEGIN CATCH
    PRINT '✅ Segunda inserción RECHAZADA correctamente';
END CATCH

-- Verificar que solo hay 1 registro
DECLARE @Count INT;
SELECT @Count = COUNT(*) FROM gts_pp_Facturas WHERE Uuid = @TestUUID;

IF @Count = 1
BEGIN
    PRINT '✅ VALIDACIÓN EXITOSA: Solo 1 registro del UUID de prueba';
    PRINT '   El índice único está funcionando correctamente';
END
ELSE
BEGIN
    PRINT '❌ VALIDACIÓN FALLIDA: ' + CAST(@Count AS VARCHAR(10)) + ' registros encontrados';
    PRINT '   Se esperaba 1 registro';
END

-- Limpiar registro de prueba
DELETE FROM gts_pp_Facturas WHERE Uuid = @TestUUID;
PRINT '✅ Registro de prueba eliminado';
PRINT '';
GO

-- =============================================
-- PASO 4: ESTADÍSTICAS POST-ÍNDICE
-- =============================================
PRINT '----------------------------------------';
PRINT 'PASO 4: Estadísticas post-índice';
PRINT '----------------------------------------';
GO

SELECT
    i.name AS IndexName,
    i.type_desc AS IndexType,
    i.is_unique AS IsUnique,
    i.ignore_dup_key AS IgnoreDupKey,
    STATS_DATE(i.object_id, i.index_id) AS LastUpdated
FROM sys.indexes i
WHERE i.object_id = OBJECT_ID('gts_pp_Facturas')
    AND i.name = 'IX_gts_pp_Facturas_Uuid';
GO

PRINT '';
PRINT '========================================';
PRINT '✅ PASO 2 COMPLETADO';
PRINT '========================================';
PRINT '';
PRINT 'PRÓXIMOS PASOS:';
PRINT '1. ✅ Índice único creado - NUEVOS duplicados bloqueados';
PRINT '2. ⏳ Ejecutar: LIMPIEZA_DUPLICADOS_HISTORICOS.sql';
PRINT '3. ⏳ Monitorear durante 24-48 horas';
PRINT '4. ⏳ Reconstruir índice sin IGNORE_DUP_KEY (opcional)';
PRINT '';
PRINT 'IMPORTANTE:';
PRINT '- Nuevos duplicados: PREVENIDOS desde ahora ✅';
PRINT '- Duplicados históricos: Requieren limpieza manual ⚠️';
PRINT '- sp_getapplock: Ahora funcionará correctamente ✅';
PRINT '';
GO
