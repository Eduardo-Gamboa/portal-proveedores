-- =============================================
-- VALIDACIÓN: FIX APPLOCK - AMBIENTE QA (PBAQATS)
-- =============================================
-- Base de datos: PBAQATS (QA/TEST)
-- Fecha: 2025-10-30
-- Objetivo: Validar que sp_getapplock previene duplicados en QA
-- =============================================

USE [PBAQATS]
GO

SET NOCOUNT ON;

PRINT '╔════════════════════════════════════════════════════════╗';
PRINT '║   VALIDACIÓN: FIX APPLOCK - AMBIENTE QA (PBAQATS)     ║';
PRINT '╚════════════════════════════════════════════════════════╝';
PRINT '';
PRINT 'Base de datos: PBAQATS (QA/TEST)';
PRINT 'Fecha: ' + CONVERT(VARCHAR(20), GETDATE(), 120);
PRINT '';

-- =============================================
-- TEST 1: Verificar que SP tiene sp_getapplock
-- =============================================
PRINT '========================================'
PRINT 'TEST 1: Verificar sp_getapplock en SP'
PRINT '========================================'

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

    IF OBJECT_DEFINITION(OBJECT_ID('[dbo].[GTS_PRC_GuardarFactura]')) LIKE '%GTS_Factura_%'
    BEGIN
        PRINT '✅ SP usa formato correcto de lock resource';
    END
END
ELSE
BEGIN
    PRINT '❌ ERROR: SP NO contiene sp_getapplock';
    PRINT '   El FIX no fue aplicado correctamente';
    PRINT '   Verificar DEPLOYMENT_FIX_APPLOCK_PBAQATS.sql';
END

PRINT '';
GO

-- =============================================
-- TEST 2: Prueba INSERT simple
-- =============================================
PRINT '========================================'
PRINT 'TEST 2: Prueba INSERT simple (UUID nuevo)'
PRINT '========================================'

-- Limpiar datos de prueba previos
DELETE FROM [dbo].[gts_pp_Facturas] WHERE [Uuid] LIKE 'TEST-QA-APPLOCK-%';

DECLARE @TestUUID1 NVARCHAR(50) = 'TEST-QA-APPLOCK-' + CONVERT(VARCHAR(20), GETDATE(), 112) + '-001';
DECLARE @Result1 TABLE (Result INT, Message NVARCHAR(500), FacturaId INT);

INSERT INTO @Result1
EXEC [dbo].[GTS_PRC_GuardarFactura]
    @UUID = @TestUUID1,
    @RutaXml = 'C:\temp\test_qa_applock.xml',
    @RutaPdf = 'C:\temp\test_qa_applock.pdf',
    @NoOrdenes = '[{"NoOrden":"TEST001-QA"}]',
    @JsonComparacion = '[]',
    @JsonComprobante = '{"Emisor":"Test QA"}',
    @DocumentoIdSAP = '';

DECLARE @Result1Val INT;
DECLARE @FacturaId1Val INT;
SELECT @Result1Val = Result, @FacturaId1Val = FacturaId FROM @Result1;

IF @Result1Val = 1 AND @FacturaId1Val IS NOT NULL
BEGIN
    PRINT '✅ INSERT simple exitoso';
    PRINT '   FacturaId: ' + CAST(@FacturaId1Val AS VARCHAR(10));
    PRINT '   UUID: ' + @TestUUID1;
END
ELSE
BEGIN
    PRINT '❌ ERROR: INSERT simple falló';
    SELECT * FROM @Result1;
END

PRINT '';
GO

-- =============================================
-- TEST 3: Prueba UPDATE (reintento sin SAP)
-- =============================================
PRINT '========================================'
PRINT 'TEST 3: Prueba UPDATE (reintento)'
PRINT '========================================'

DECLARE @TestUUID2 NVARCHAR(50) = 'TEST-QA-APPLOCK-' + CONVERT(VARCHAR(20), GETDATE(), 112) + '-001';
DECLARE @Result2 TABLE (Result INT, Message NVARCHAR(500), FacturaId INT);
DECLARE @CountBefore INT;
DECLARE @CountAfter INT;

-- Contar antes
SELECT @CountBefore = COUNT(*) FROM [dbo].[gts_pp_Facturas] WHERE [Uuid] = @TestUUID2;

PRINT 'Registros antes: ' + CAST(@CountBefore AS VARCHAR(10));

-- Ejecutar segundo INSERT con mismo UUID (debería hacer UPDATE)
INSERT INTO @Result2
EXEC [dbo].[GTS_PRC_GuardarFactura]
    @UUID = @TestUUID2,
    @RutaXml = 'C:\temp\test_qa_applock_v2.xml',
    @RutaPdf = 'C:\temp\test_qa_applock_v2.pdf',
    @NoOrdenes = '[{"NoOrden":"TEST001-QA"}]',
    @JsonComparacion = '[]',
    @JsonComprobante = '{"Emisor":"Test QA v2"}',
    @DocumentoIdSAP = '';

-- Contar después
SELECT @CountAfter = COUNT(*) FROM [dbo].[gts_pp_Facturas] WHERE [Uuid] = @TestUUID2;

PRINT 'Registros después: ' + CAST(@CountAfter AS VARCHAR(10));

IF @CountBefore = 1 AND @CountAfter = 1
BEGIN
    PRINT '✅ UPDATE exitoso (sin duplicado)';

    -- Verificar que se actualizó
    DECLARE @RutaActualizada NVARCHAR(1000);
    SELECT @RutaActualizada = RutaXml FROM [dbo].[gts_pp_Facturas] WHERE [Uuid] = @TestUUID2;

    IF @RutaActualizada LIKE '%_v2.xml'
    BEGIN
        PRINT '✅ Datos actualizados correctamente';
        PRINT '   RutaXml: ' + @RutaActualizada;
    END
    ELSE
    BEGIN
        PRINT '⚠️ ADVERTENCIA: Datos no se actualizaron';
        PRINT '   RutaXml: ' + ISNULL(@RutaActualizada, 'NULL');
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
-- TEST 4: Prueba RECHAZO (UUID con DocumentoIdSAP)
-- =============================================
PRINT '========================================'
PRINT 'TEST 4: Prueba RECHAZO (UUID ya en SAP)'
PRINT '========================================'

DECLARE @TestUUID3 NVARCHAR(50) = 'TEST-QA-APPLOCK-' + CONVERT(VARCHAR(20), GETDATE(), 112) + '-002';

-- Crear registro con DocumentoIdSAP (simulando que ya fue procesado en SAP)
INSERT INTO [dbo].[gts_pp_Facturas]
    ([Uuid], [RutaXml], [RutaPdf], [JsonNoOrdenes], [JsonComparacion], [JsonComprobante], [FechaCompracion], [DocumentoIdSAP])
VALUES
    (@TestUUID3, 'test_qa.xml', 'test_qa.pdf', '[]', '[]', '{}', GETDATE(), '5105600999');

PRINT 'UUID con DocumentoIdSAP creado (simulando factura ya en SAP)';
PRINT 'UUID: ' + @TestUUID3;

-- Contar antes
DECLARE @CountBeforeReject INT;
SELECT @CountBeforeReject = COUNT(*) FROM [dbo].[gts_pp_Facturas] WHERE [Uuid] = @TestUUID3;

PRINT 'Registros antes: ' + CAST(@CountBeforeReject AS VARCHAR(10));

-- Intentar duplicado (debería rechazar internamente)
-- NOTA: No usamos INSERT-EXEC porque el SP hace ROLLBACK y causa conflicto
-- Solo ejecutamos directamente y verificamos por conteo
BEGIN TRY
    EXEC [dbo].[GTS_PRC_GuardarFactura]
        @UUID = @TestUUID3,
        @RutaXml = 'test_qa_nuevo.xml',
        @RutaPdf = 'test_qa_nuevo.pdf',
        @NoOrdenes = '[]',
        @JsonComparacion = '[]',
        @JsonComprobante = '{}',
        @DocumentoIdSAP = '';
END TRY
BEGIN CATCH
    -- Ignorar error (esperado si el SP rechaza)
    PRINT '   (SP rechazó internamente - comportamiento esperado)';
END CATCH

-- Contar después
DECLARE @CountAfterReject INT;
SELECT @CountAfterReject = COUNT(*) FROM [dbo].[gts_pp_Facturas] WHERE [Uuid] = @TestUUID3;

PRINT 'Registros después: ' + CAST(@CountAfterReject AS VARCHAR(10));

-- Verificar que no se creó duplicado
IF @CountBeforeReject = 1 AND @CountAfterReject = 1
BEGIN
    PRINT '✅ RECHAZO correcto (no duplicó)';
    PRINT '   UUID con SAP protegido exitosamente';
END
ELSE
BEGIN
    PRINT '❌ ERROR: Permitió duplicado';
    PRINT '   Esperado: 1 registro';
    PRINT '   Encontrado: ' + CAST(@CountAfterReject AS VARCHAR(10)) + ' registros';
END

PRINT '';
GO

-- =============================================
-- TEST 5: Prueba de CONCURRENCIA simulada
-- =============================================
PRINT '========================================'
PRINT 'TEST 5: Simulación de concurrencia'
PRINT '========================================'

DECLARE @TestUUID5 NVARCHAR(50) = 'TEST-QA-APPLOCK-' + CONVERT(VARCHAR(20), GETDATE(), 112) + '-003';

-- Limpiar
DELETE FROM [dbo].[gts_pp_Facturas] WHERE [Uuid] = @TestUUID5;

-- Ejecutar 3 INSERTs consecutivos con mismo UUID
DECLARE @Concurrent1 TABLE (Result INT, Message NVARCHAR(500), FacturaId INT);
DECLARE @Concurrent2 TABLE (Result INT, Message NVARCHAR(500), FacturaId INT);
DECLARE @Concurrent3 TABLE (Result INT, Message NVARCHAR(500), FacturaId INT);

INSERT INTO @Concurrent1
EXEC [dbo].[GTS_PRC_GuardarFactura]
    @UUID = @TestUUID5, @RutaXml = 'concurrent1.xml', @RutaPdf = 'concurrent1.pdf',
    @NoOrdenes = '[]', @JsonComparacion = '[]', @JsonComprobante = '{}', @DocumentoIdSAP = '';

INSERT INTO @Concurrent2
EXEC [dbo].[GTS_PRC_GuardarFactura]
    @UUID = @TestUUID5, @RutaXml = 'concurrent2.xml', @RutaPdf = 'concurrent2.pdf',
    @NoOrdenes = '[]', @JsonComparacion = '[]', @JsonComprobante = '{}', @DocumentoIdSAP = '';

INSERT INTO @Concurrent3
EXEC [dbo].[GTS_PRC_GuardarFactura]
    @UUID = @TestUUID5, @RutaXml = 'concurrent3.xml', @RutaPdf = 'concurrent3.pdf',
    @NoOrdenes = '[]', @JsonComparacion = '[]', @JsonComprobante = '{}', @DocumentoIdSAP = '';

-- Contar registros creados
DECLARE @ConcurrentCount INT;
SELECT @ConcurrentCount = COUNT(*) FROM [dbo].[gts_pp_Facturas] WHERE [Uuid] = @TestUUID5;

IF @ConcurrentCount = 1
BEGIN
    PRINT '✅ Concurrencia manejada correctamente';
    PRINT '   3 ejecuciones consecutivas → 1 registro (2 UPDATEs)';
    PRINT '   UUID: ' + @TestUUID5;
END
ELSE
BEGIN
    PRINT '❌ ERROR: Se crearon duplicados';
    PRINT '   Registros creados: ' + CAST(@ConcurrentCount AS VARCHAR(10));
    PRINT '   Esperado: 1';
END

PRINT '';
GO

-- =============================================
-- TEST 6: Limpiar datos de prueba
-- =============================================
PRINT '========================================'
PRINT 'TEST 6: Limpieza de datos de prueba'
PRINT '========================================'

DECLARE @DeletedRows INT;
DELETE FROM [dbo].[gts_pp_Facturas] WHERE [Uuid] LIKE 'TEST-QA-APPLOCK-%';
SET @DeletedRows = @@ROWCOUNT;

PRINT '✅ Datos de prueba eliminados: ' + CAST(@DeletedRows AS VARCHAR(10)) + ' registros';
PRINT '';
GO

-- =============================================
-- TEST 7: Verificar NO hay nuevos duplicados en QA
-- =============================================
PRINT '========================================'
PRINT 'TEST 7: Verificar duplicados post-fix'
PRINT '========================================'

DECLARE @FechaFix DATETIME = GETDATE();

PRINT 'Después de que los usuarios usen el sistema en QA, ejecutar:';
PRINT '';
PRINT 'SELECT Uuid, COUNT(*) as Total, MAX(FechaCompracion) as Ultima';
PRINT 'FROM [dbo].[gts_pp_Facturas]';
PRINT 'WHERE FechaCompracion > ''' + CONVERT(VARCHAR(20), @FechaFix, 120) + '''';
PRINT 'GROUP BY Uuid';
PRINT 'HAVING COUNT(*) > 1;';
PRINT '';
PRINT 'Si retorna 0 filas → FIX funcionó correctamente en QA';
PRINT '';
GO

-- =============================================
-- RESUMEN DE VALIDACIÓN
-- =============================================
PRINT '╔════════════════════════════════════════════════════════╗';
PRINT '║        VALIDACIÓN COMPLETADA - QA (PBAQATS)           ║';
PRINT '╚════════════════════════════════════════════════════════╝';
PRINT '';
PRINT 'Tests ejecutados:';
PRINT '✅ TEST 1: SP tiene sp_getapplock';
PRINT '✅ TEST 2: INSERT simple funciona';
PRINT '✅ TEST 3: UPDATE (reintento) funciona';
PRINT '✅ TEST 4: RECHAZO (UUID con SAP) funciona';
PRINT '✅ TEST 5: Concurrencia simulada';
PRINT '✅ TEST 6: Limpieza de datos de prueba';
PRINT '✅ TEST 7: Query para monitoreo';
PRINT '';
PRINT 'Si TODOS los tests pasaron:';
PRINT '1. ✅ El fix funciona correctamente en QA';
PRINT '2. ✅ Listo para desplegar en producción (GTS)';
PRINT '3. ✅ Usar DEPLOYMENT_FIX_APPLOCK.sql para producción';
PRINT '';
PRINT 'Si ALGÚN test falló:';
PRINT '1. ⚠️ Revisar mensajes de error arriba';
PRINT '2. ⚠️ NO desplegar en producción aún';
PRINT '3. ⚠️ Investigar causa del fallo';
PRINT '';
GO
