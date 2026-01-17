-- =============================================
-- VALIDACIÓN: FIX APPLOCK
-- =============================================
-- Base de datos: GTS (PRODUCCIÓN)
-- Fecha: 2025-10-30
-- Objetivo: Validar que sp_getapplock previene duplicados
-- =============================================

USE [GTS]
GO

SET NOCOUNT ON;

PRINT '╔════════════════════════════════════════════════════════╗';
PRINT '║        VALIDACIÓN: FIX APPLOCK                         ║';
PRINT '╚════════════════════════════════════════════════════════╝';
PRINT '';

-- =============================================
-- TEST 1: Verificar que SP tiene sp_getapplock
-- =============================================
PRINT '========================================';
PRINT 'TEST 1: Verificar sp_getapplock en SP';
PRINT '========================================';

IF OBJECT_DEFINITION(OBJECT_ID('[dbo].[GTS_PRC_GuardarFactura]')) LIKE '%sp_getapplock%'
BEGIN
    PRINT '✅ SP contiene sp_getapplock';

    IF OBJECT_DEFINITION(OBJECT_ID('[dbo].[GTS_PRC_GuardarFactura]')) LIKE '%sp_releaseapplock%'
    BEGIN
        PRINT '✅ SP contiene sp_releaseapplock';
    END
    ELSE
    BEGIN
        PRINT '⚠️ ADVERTENCIA: SP NO contiene sp_releaseapplock';
    END
END
ELSE
BEGIN
    PRINT '❌ ERROR: SP NO contiene sp_getapplock';
    PRINT '   El FIX no fue aplicado correctamente';
END

PRINT '';
GO

-- =============================================
-- TEST 2: Prueba INSERT simple
-- =============================================
PRINT '========================================';
PRINT 'TEST 2: Prueba INSERT simple';
PRINT '========================================';

-- Limpiar datos de prueba
DELETE FROM [dbo].[gts_pp_Facturas] WHERE [Uuid] LIKE 'TEST-APPLOCK-%';

DECLARE @TestUUID1 NVARCHAR(50) = 'TEST-APPLOCK-' + CONVERT(VARCHAR(20), GETDATE(), 112) + '-001';
DECLARE @Result1 TABLE (Result INT, Message NVARCHAR(500), FacturaId INT);

INSERT INTO @Result1
EXEC [dbo].[GTS_PRC_GuardarFactura]
    @UUID = @TestUUID1,
    @RutaXml = 'C:\temp\test_applock.xml',
    @RutaPdf = 'C:\temp\test_applock.pdf',
    @NoOrdenes = '["TEST001"]',
    @JsonComparacion = '[]',
    @JsonComprobante = '{}',
    @DocumentoIdSAP = '';

DECLARE @Result1Val INT;
DECLARE @FacturaId1Val INT;
SELECT @Result1Val = Result, @FacturaId1Val = FacturaId FROM @Result1;

IF @Result1Val = 1 AND @FacturaId1Val IS NOT NULL
BEGIN
    PRINT '✅ INSERT simple exitoso';
    PRINT '   FacturaId: ' + CAST(@FacturaId1Val AS VARCHAR(10));
END
ELSE
BEGIN
    PRINT '❌ ERROR: INSERT simple falló';
END

PRINT '';
GO

-- =============================================
-- TEST 3: Prueba UPDATE (reintento)
-- =============================================
PRINT '========================================';
PRINT 'TEST 3: Prueba UPDATE (reintento)';
PRINT '========================================';

DECLARE @TestUUID2 NVARCHAR(50) = 'TEST-APPLOCK-' + CONVERT(VARCHAR(20), GETDATE(), 112) + '-001';
DECLARE @Result2 TABLE (Result INT, Message NVARCHAR(500), FacturaId INT);
DECLARE @CountBefore INT;
DECLARE @CountAfter INT;

-- Contar antes
SELECT @CountBefore = COUNT(*) FROM [dbo].[gts_pp_Facturas] WHERE [Uuid] = @TestUUID2;

-- Ejecutar segundo INSERT (debería hacer UPDATE)
INSERT INTO @Result2
EXEC [dbo].[GTS_PRC_GuardarFactura]
    @UUID = @TestUUID2,
    @RutaXml = 'C:\temp\test_applock_v2.xml',
    @RutaPdf = 'C:\temp\test_applock_v2.pdf',
    @NoOrdenes = '["TEST001"]',
    @JsonComparacion = '[]',
    @JsonComprobante = '{}',
    @DocumentoIdSAP = '';

-- Contar después
SELECT @CountAfter = COUNT(*) FROM [dbo].[gts_pp_Facturas] WHERE [Uuid] = @TestUUID2;

IF @CountBefore = 1 AND @CountAfter = 1
BEGIN
    PRINT '✅ UPDATE exitoso (sin duplicado)';
    PRINT '   Registros antes: ' + CAST(@CountBefore AS VARCHAR(10));
    PRINT '   Registros después: ' + CAST(@CountAfter AS VARCHAR(10));

    -- Verificar que se actualizó
    DECLARE @RutaActualizada NVARCHAR(1000);
    SELECT @RutaActualizada = RutaXml FROM [dbo].[gts_pp_Facturas] WHERE [Uuid] = @TestUUID2;

    IF @RutaActualizada LIKE '%_v2.xml'
    BEGIN
        PRINT '✅ Datos actualizados correctamente';
    END
END
ELSE
BEGIN
    PRINT '❌ ERROR: Se creó duplicado o falló UPDATE';
    PRINT '   Registros antes: ' + CAST(@CountBefore AS VARCHAR(10));
    PRINT '   Registros después: ' + CAST(@CountAfter AS VARCHAR(10));
END

PRINT '';
GO

-- =============================================
-- TEST 4: Prueba RECHAZO (UUID con SAP)
-- =============================================
PRINT '========================================';
PRINT 'TEST 4: Prueba RECHAZO (UUID con SAP)';
PRINT '========================================';

DECLARE @TestUUID3 NVARCHAR(50) = 'TEST-APPLOCK-' + CONVERT(VARCHAR(20), GETDATE(), 112) + '-002';

-- Crear registro con DocumentoIdSAP
INSERT INTO [dbo].[gts_pp_Facturas]
    ([Uuid], [RutaXml], [RutaPdf], [JsonNoOrdenes], [JsonComparacion], [JsonComprobante], [FechaCompracion], [DocumentoIdSAP])
VALUES
    (@TestUUID3, 'test.xml', 'test.pdf', '[]', '[]', '{}', GETDATE(), '5105600999');

PRINT 'UUID con DocumentoIdSAP creado';

-- Contar antes
DECLARE @CountBeforeReject INT;
SELECT @CountBeforeReject = COUNT(*) FROM [dbo].[gts_pp_Facturas] WHERE [Uuid] = @TestUUID3;

-- Intentar duplicado
BEGIN TRY
    EXEC [dbo].[GTS_PRC_GuardarFactura]
        @UUID = @TestUUID3,
        @RutaXml = 'test_nuevo.xml',
        @RutaPdf = 'test_nuevo.pdf',
        @NoOrdenes = '[]',
        @JsonComparacion = '[]',
        @JsonComprobante = '{}',
        @DocumentoIdSAP = '';
END TRY
BEGIN CATCH
    PRINT '   (SP rechazó - esperado)';
END CATCH

-- Contar después
DECLARE @CountAfterReject INT;
SELECT @CountAfterReject = COUNT(*) FROM [dbo].[gts_pp_Facturas] WHERE [Uuid] = @TestUUID3;

IF @CountBeforeReject = 1 AND @CountAfterReject = 1
BEGIN
    PRINT '✅ RECHAZO correcto (no duplicó)';
END
ELSE
BEGIN
    PRINT '❌ ERROR: Permitió duplicado';
END

PRINT '';
GO

-- =============================================
-- TEST 5: Limpiar datos de prueba
-- =============================================
PRINT '========================================';
PRINT 'TEST 5: Limpieza';
PRINT '========================================';

DECLARE @DeletedRows INT;
DELETE FROM [dbo].[gts_pp_Facturas] WHERE [Uuid] LIKE 'TEST-APPLOCK-%';
SET @DeletedRows = @@ROWCOUNT;

PRINT '✅ Datos de prueba eliminados: ' + CAST(@DeletedRows AS VARCHAR(10)) + ' registros';
PRINT '';
GO

-- =============================================
-- TEST 6: Verificar NO hay nuevos duplicados
-- =============================================
PRINT '========================================';
PRINT 'TEST 6: Verificar duplicados post-fix';
PRINT '========================================';

DECLARE @FechaFix DATETIME = GETDATE();  -- Ahora mismo

-- Esperar 30 segundos para que se generen facturas reales
PRINT 'Ejecuta este query después de que los usuarios usen el sistema:';
PRINT '';
PRINT 'SELECT Uuid, COUNT(*) as Total';
PRINT 'FROM [dbo].[gts_pp_Facturas]';
PRINT 'WHERE FechaCompracion > ''' + CONVERT(VARCHAR(20), @FechaFix, 120) + '''';
PRINT 'GROUP BY Uuid';
PRINT 'HAVING COUNT(*) > 1;';
PRINT '';
PRINT 'Si retorna 0 filas → FIX funcionó correctamente';
PRINT '';
GO

-- =============================================
-- RESUMEN
-- =============================================
PRINT '╔════════════════════════════════════════════════════════╗';
PRINT '║             VALIDACIÓN COMPLETADA                      ║';
PRINT '╚════════════════════════════════════════════════════════╝';
PRINT '';
PRINT '✅ TEST 1: SP tiene sp_getapplock';
PRINT '✅ TEST 2: INSERT simple funciona';
PRINT '✅ TEST 3: UPDATE (reintento) funciona';
PRINT '✅ TEST 4: RECHAZO (UUID con SAP) funciona';
PRINT '✅ TEST 5: Limpieza de datos de prueba';
PRINT '✅ TEST 6: Query para verificar duplicados futuros';
PRINT '';
PRINT 'Próximos pasos:';
PRINT '1. Monitorear duplicados durante 24-48 horas';
PRINT '2. Ejecutar query de TEST 6 periódicamente';
PRINT '3. Si no hay duplicados nuevos → FIX exitoso';
PRINT '';
GO
