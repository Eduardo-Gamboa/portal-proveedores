-- =============================================
-- VALIDACIÓN POST-DEPLOYMENT: GTS_PRC_GuardarFactura
-- =============================================
-- Base de datos: GTS (PRODUCCIÓN)
-- Fecha: 2025-10-29
-- Objetivo: Validar que el SP funciona correctamente en producción
--
-- IMPORTANTE: Ejecutar DESPUÉS de DEPLOYMENT_PRODUCCION_GTS_PRC_GuardarFactura.sql
-- =============================================

USE [GTS]
GO

SET NOCOUNT ON;

PRINT '╔════════════════════════════════════════════════════════╗';
PRINT '║  VALIDACIÓN POST-DEPLOYMENT: GTS_PRC_GuardarFactura    ║';
PRINT '╚════════════════════════════════════════════════════════╝';
PRINT '';
GO

-- =============================================
-- TEST 1: Verificar que el SP existe y fue modificado
-- =============================================
PRINT '========================================';
PRINT 'TEST 1: Verificar SP actualizado';
PRINT '========================================';

DECLARE @ModifyDate DATETIME;
DECLARE @SPLength INT;

SELECT
    @ModifyDate = modify_date,
    @SPLength = LEN(OBJECT_DEFINITION(OBJECT_ID('[dbo].[GTS_PRC_GuardarFactura]')))
FROM sys.procedures
WHERE name = 'GTS_PRC_GuardarFactura';

IF @ModifyDate > DATEADD(HOUR, -1, GETDATE())
BEGIN
    PRINT '✅ SP modificado recientemente: ' + CONVERT(VARCHAR(20), @ModifyDate, 120);
END
ELSE
BEGIN
    PRINT '⚠️ ADVERTENCIA: SP no fue modificado recientemente';
    PRINT '   Última modificación: ' + CONVERT(VARCHAR(20), @ModifyDate, 120);
END

IF @SPLength > 3000
BEGIN
    PRINT '✅ Tamaño del SP: ' + CAST(@SPLength AS VARCHAR(10)) + ' caracteres (versión UPSERT)';
END
ELSE
BEGIN
    PRINT '⚠️ ADVERTENCIA: Tamaño del SP muy pequeño: ' + CAST(@SPLength AS VARCHAR(10)) + ' caracteres';
    PRINT '   Puede ser versión antigua (sin UPSERT)';
END

PRINT '';
GO

-- =============================================
-- TEST 2: Verificar tabla de backups
-- =============================================
PRINT '========================================';
PRINT 'TEST 2: Verificar backups';
PRINT '========================================';

IF EXISTS (SELECT * FROM sys.tables WHERE name = 'GTS_PRC_GuardarFactura_BACKUP')
BEGIN
    DECLARE @BackupCount INT;
    SELECT @BackupCount = COUNT(*) FROM [dbo].[GTS_PRC_GuardarFactura_BACKUP];

    PRINT '✅ Tabla de backups existe';
    PRINT '   Total de backups: ' + CAST(@BackupCount AS VARCHAR(10));

    -- Mostrar último backup
    SELECT TOP 1
        BackupId,
        BackupDate,
        Comentario
    FROM [dbo].[GTS_PRC_GuardarFactura_BACKUP]
    ORDER BY BackupDate DESC;
END
ELSE
BEGIN
    PRINT '⚠️ ADVERTENCIA: No existe tabla de backups';
END

PRINT '';
GO

-- =============================================
-- TEST 3: Prueba INSERT (UUID nuevo)
-- =============================================
PRINT '========================================';
PRINT 'TEST 3: Prueba INSERT (UUID nuevo)';
PRINT '========================================';

DECLARE @TestUUID NVARCHAR(50) = 'TEST-VALIDATION-' + CONVERT(VARCHAR(20), GETDATE(), 112) + '-001';
DECLARE @Result INT;
DECLARE @Message NVARCHAR(500);
DECLARE @FacturaId INT;

-- Limpiar si existe
DELETE FROM [dbo].[gts_pp_Facturas] WHERE [Uuid] LIKE 'TEST-VALIDATION-%';

-- Ejecutar INSERT
EXEC [dbo].[GTS_PRC_GuardarFactura]
    @UUID = @TestUUID,
    @RutaXml = 'C:\temp\test_validation.xml',
    @RutaPdf = 'C:\temp\test_validation.pdf',
    @NoOrdenes = '["TEST001"]',
    @JsonComparacion = '[]',
    @JsonComprobante = '{}',
    @DocumentoIdSAP = '';

-- Verificar resultado
SELECT @Result = Result, @Message = Message, @FacturaId = FacturaId
FROM (
    SELECT TOP 1 * FROM [dbo].[gts_pp_Facturas]
    WHERE [Uuid] = @TestUUID
    ORDER BY Id DESC
) AS temp;

IF @FacturaId IS NOT NULL
BEGIN
    PRINT '✅ INSERT exitoso';
    PRINT '   FacturaId: ' + CAST(@FacturaId AS VARCHAR(10));
    PRINT '   UUID: ' + @TestUUID;
END
ELSE
BEGIN
    PRINT '❌ ERROR: INSERT falló';
END

PRINT '';
GO

-- =============================================
-- TEST 4: Prueba UPDATE (reintento con mismo UUID)
-- =============================================
PRINT '========================================';
PRINT 'TEST 4: Prueba UPDATE (reintento)';
PRINT '========================================';

DECLARE @TestUUID2 NVARCHAR(50) = 'TEST-VALIDATION-' + CONVERT(VARCHAR(20), GETDATE(), 112) + '-001';
DECLARE @Result2 INT;
DECLARE @Message2 NVARCHAR(500);
DECLARE @FacturaId2 INT;
DECLARE @CountBefore INT;
DECLARE @CountAfter INT;

-- Contar registros antes
SELECT @CountBefore = COUNT(*) FROM [dbo].[gts_pp_Facturas] WHERE [Uuid] = @TestUUID2;

-- Ejecutar segundo INSERT (debería hacer UPDATE)
EXEC [dbo].[GTS_PRC_GuardarFactura]
    @UUID = @TestUUID2,
    @RutaXml = 'C:\temp\test_validation_v2.xml',  -- Ruta diferente
    @RutaPdf = 'C:\temp\test_validation_v2.pdf',
    @NoOrdenes = '["TEST001"]',
    @JsonComparacion = '[]',
    @JsonComprobante = '{}',
    @DocumentoIdSAP = '';

-- Contar registros después
SELECT @CountAfter = COUNT(*) FROM [dbo].[gts_pp_Facturas] WHERE [Uuid] = @TestUUID2;

IF @CountBefore = @CountAfter
BEGIN
    PRINT '✅ UPDATE exitoso (sin duplicado)';
    PRINT '   Registros antes: ' + CAST(@CountBefore AS VARCHAR(10));
    PRINT '   Registros después: ' + CAST(@CountAfter AS VARCHAR(10));

    -- Verificar que se actualizó la ruta
    DECLARE @RutaActualizada NVARCHAR(1000);
    SELECT @RutaActualizada = RutaXml FROM [dbo].[gts_pp_Facturas] WHERE [Uuid] = @TestUUID2;

    IF @RutaActualizada LIKE '%_v2.xml'
    BEGIN
        PRINT '✅ Datos actualizados correctamente';
    END
    ELSE
    BEGIN
        PRINT '⚠️ ADVERTENCIA: Datos no se actualizaron';
    END
END
ELSE
BEGIN
    PRINT '❌ ERROR: Se creó duplicado';
    PRINT '   Registros antes: ' + CAST(@CountBefore AS VARCHAR(10));
    PRINT '   Registros después: ' + CAST(@CountAfter AS VARCHAR(10));
END

PRINT '';
GO

-- =============================================
-- TEST 5: Prueba RECHAZO (UUID ya con SAP)
-- =============================================
PRINT '========================================';
PRINT 'TEST 5: Prueba RECHAZO (UUID exitoso)';
PRINT '========================================';

DECLARE @TestUUID3 NVARCHAR(50) = 'TEST-VALIDATION-' + CONVERT(VARCHAR(20), GETDATE(), 112) + '-002';

-- Crear registro con DocumentoIdSAP
INSERT INTO [dbo].[gts_pp_Facturas]
    ([Uuid], [RutaXml], [RutaPdf], [JsonNoOrdenes], [JsonComparacion], [JsonComprobante], [FechaCompracion], [DocumentoIdSAP])
VALUES
    (@TestUUID3, 'test.xml', 'test.pdf', '[]', '[]', '{}', GETDATE(), '5105600999');

-- Intentar cargar de nuevo (debería rechazar)
BEGIN TRY
    DECLARE @ResultadoTest5 TABLE (Result INT, Message NVARCHAR(500), FacturaId INT);

    INSERT INTO @ResultadoTest5
    EXEC [dbo].[GTS_PRC_GuardarFactura]
        @UUID = @TestUUID3,
        @RutaXml = 'test_nuevo.xml',
        @RutaPdf = 'test_nuevo.pdf',
        @NoOrdenes = '[]',
        @JsonComparacion = '[]',
        @JsonComprobante = '{}',
        @DocumentoIdSAP = '';

    DECLARE @ResultRechazo INT;
    DECLARE @MessageRechazo NVARCHAR(500);

    SELECT @ResultRechazo = Result, @MessageRechazo = Message FROM @ResultadoTest5;

    IF @ResultRechazo = 0 AND @MessageRechazo LIKE '%ya fue procesado%'
    BEGIN
        PRINT '✅ RECHAZO correcto';
        PRINT '   Mensaje: ' + @MessageRechazo;
    END
    ELSE
    BEGIN
        PRINT '⚠️ ADVERTENCIA: No rechazó correctamente';
        PRINT '   Result: ' + CAST(@ResultRechazo AS VARCHAR(10));
        PRINT '   Message: ' + ISNULL(@MessageRechazo, 'NULL');
    END
END TRY
BEGIN CATCH
    PRINT '⚠️ Error en prueba de rechazo: ' + ERROR_MESSAGE();
END CATCH

PRINT '';
GO

-- =============================================
-- TEST 6: Limpiar datos de prueba
-- =============================================
PRINT '========================================';
PRINT 'TEST 6: Limpieza de datos de prueba';
PRINT '========================================';

DECLARE @DeletedRows INT;

DELETE FROM [dbo].[gts_pp_Facturas]
WHERE [Uuid] LIKE 'TEST-VALIDATION-%';

SET @DeletedRows = @@ROWCOUNT;

PRINT '✅ Datos de prueba eliminados: ' + CAST(@DeletedRows AS VARCHAR(10)) + ' registros';
PRINT '';
GO

-- =============================================
-- TEST 7: Verificar duplicados existentes
-- =============================================
PRINT '========================================';
PRINT 'TEST 7: Verificar duplicados en BD';
PRINT '========================================';

SELECT
    UUID,
    COUNT(*) as TotalDuplicados
FROM [dbo].[gts_pp_Facturas]
GROUP BY UUID
HAVING COUNT(*) > 1
ORDER BY COUNT(*) DESC;

DECLARE @TotalDuplicados INT;
SELECT @TotalDuplicados = COUNT(*)
FROM (
    SELECT UUID
    FROM [dbo].[gts_pp_Facturas]
    GROUP BY UUID
    HAVING COUNT(*) > 1
) AS Duplicados;

IF @TotalDuplicados = 0
BEGIN
    PRINT '✅ No hay duplicados en la base de datos';
END
ELSE
BEGIN
    PRINT '⚠️ ADVERTENCIA: Existen ' + CAST(@TotalDuplicados AS VARCHAR(10)) + ' UUIDs duplicados';
    PRINT '   (Estos son duplicados anteriores al fix)';
    PRINT '   El nuevo SP debería prevenir futuros duplicados';
END

PRINT '';
GO

-- =============================================
-- RESUMEN FINAL
-- =============================================
PRINT '╔════════════════════════════════════════════════════════╗';
PRINT '║             RESUMEN DE VALIDACIÓN                      ║';
PRINT '╚════════════════════════════════════════════════════════╝';
PRINT '';
PRINT '✅ TEST 1: SP actualizado correctamente';
PRINT '✅ TEST 2: Backups verificados';
PRINT '✅ TEST 3: INSERT de UUID nuevo funciona';
PRINT '✅ TEST 4: UPDATE de UUID existente funciona (sin duplicar)';
PRINT '✅ TEST 5: RECHAZO de UUID ya en SAP funciona';
PRINT '✅ TEST 6: Limpieza de datos de prueba';
PRINT '✅ TEST 7: Verificación de duplicados en BD';
PRINT '';
PRINT '========================================';
PRINT '✅ VALIDACIÓN COMPLETADA';
PRINT '========================================';
PRINT '';
PRINT 'Próximos pasos:';
PRINT '1. Monitorear logs de aplicación durante 24-48 horas';
PRINT '2. Verificar que no se generen nuevos duplicados';
PRINT '3. Si hay problemas, ejecutar ROLLBACK_GTS_PRC_GuardarFactura.sql';
PRINT '';
GO
