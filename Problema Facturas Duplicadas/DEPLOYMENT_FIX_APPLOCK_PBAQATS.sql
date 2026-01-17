-- =============================================
-- DEPLOYMENT: FIX APPLOCK - AMBIENTE QA (PBAQATS)
-- =============================================
-- Base de datos: PBAQATS (QA/TEST)
-- Fecha: 2025-10-30
-- Objetivo: Desplegar sp_getapplock en ambiente de pruebas
-- =============================================
-- IMPORTANTE: Este es el script para QA/TEST
-- Después de validar aquí, usar DEPLOYMENT_FIX_APPLOCK.sql para producción
-- =============================================

USE [PBAQATS]
GO

SET NOCOUNT ON;

PRINT '╔════════════════════════════════════════════════════════╗';
PRINT '║   DEPLOYMENT: FIX APPLOCK - AMBIENTE QA (PBAQATS)     ║';
PRINT '╚════════════════════════════════════════════════════════╝';
PRINT '';
PRINT 'Base de datos: PBAQATS (QA/TEST)';
PRINT 'Fecha: ' + CONVERT(VARCHAR(20), GETDATE(), 120);
PRINT '';

-- =============================================
-- PASO 1: BACKUP DEL SP ACTUAL
-- =============================================
PRINT '========================================'
PRINT 'PASO 1: Guardando backup del SP actual'
PRINT '========================================'
PRINT '';

-- Crear tabla de backup si no existe
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GTS_PRC_GuardarFactura_BACKUP_QA]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[GTS_PRC_GuardarFactura_BACKUP_QA](
        [BackupId] [int] IDENTITY(1,1) NOT NULL,
        [BackupDate] [datetime] NOT NULL,
        [SPDefinition] [nvarchar](max) NOT NULL,
        [BackupReason] [nvarchar](500) NULL,
        [Environment] [nvarchar](50) NOT NULL DEFAULT 'PBAQATS',
        PRIMARY KEY CLUSTERED ([BackupId] ASC)
    );
    PRINT '✅ Tabla de backup creada: GTS_PRC_GuardarFactura_BACKUP_QA';
END
ELSE
BEGIN
    PRINT '   Tabla de backup ya existe';
END

-- Guardar versión actual
INSERT INTO [dbo].[GTS_PRC_GuardarFactura_BACKUP_QA]
    ([BackupDate], [SPDefinition], [BackupReason], [Environment])
SELECT
    GETDATE(),
    OBJECT_DEFINITION(OBJECT_ID('[dbo].[GTS_PRC_GuardarFactura]')),
    'Pre-deployment backup - sp_getapplock fix (QA)',
    'PBAQATS';

PRINT '✅ Backup guardado en GTS_PRC_GuardarFactura_BACKUP_QA';
PRINT '   BackupId: ' + CAST(SCOPE_IDENTITY() AS VARCHAR(10));
PRINT '';

-- =============================================
-- PASO 2: APLICAR FIX CON sp_getapplock
-- =============================================
PRINT '========================================'
PRINT 'PASO 2: Aplicando FIX con sp_getapplock'
PRINT '========================================'
PRINT '';
GO

-- Aplicar el fix
ALTER PROCEDURE [dbo].[GTS_PRC_GuardarFactura] (
    @UUID nvarchar(50),
    @RutaXml nvarchar(1000),
    @RutaPdf nvarchar(1000),
    @NoOrdenes nvarchar(max),
    @JsonComparacion nvarchar(max),
    @JsonComprobante nvarchar(max),
    @DocumentoIdSAP nvarchar(50)
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @FacturaId INT;
    DECLARE @ExistenteConSAP BIT = 0;
    DECLARE @LockResult INT;
    DECLARE @LockResourceName NVARCHAR(255);
    DECLARE @LockTimeout INT = 30000;  -- 30 segundos

    -- ========================================
    -- PASO 0: Iniciar transacción y obtener lock
    -- ========================================
    -- IMPORTANTE: Iniciar transacción ANTES de sp_getapplock
    -- porque usamos @LockOwner = 'Transaction'
    BEGIN TRANSACTION
    BEGIN TRY

        -- Crear lock a nivel de aplicación por UUID
        -- Esto previene race conditions en UUIDs nuevos
        SET @LockResourceName = 'GTS_Factura_' + @UUID;

        EXEC @LockResult = sp_getapplock
            @Resource = @LockResourceName,
            @LockMode = 'Exclusive',
            @LockOwner = 'Transaction',
            @LockTimeout = @LockTimeout;

        -- Verificar si el lock fue exitoso
        IF @LockResult < 0
        BEGIN
            DECLARE @LockErrorMsg NVARCHAR(500);
            SET @LockErrorMsg = CASE @LockResult
                WHEN -1 THEN 'Error: Lock timeout después de ' + CAST(@LockTimeout/1000 AS VARCHAR(10)) + ' segundos'
                WHEN -2 THEN 'Error: Lock cancelado'
                WHEN -3 THEN 'Error: Lock deadlock detectado'
                WHEN -999 THEN 'Error: Parámetro inválido en sp_getapplock'
                ELSE 'Error desconocido al obtener lock: ' + CAST(@LockResult AS VARCHAR(10))
            END;

            ROLLBACK TRANSACTION;
            SELECT 0 as Result, @LockErrorMsg as Message, NULL as FacturaId;
            RETURN;
        END

        -- Lock exitoso (@LockResult >= 0)
        -- Continuar con la lógica de negocio

        -- ========================================
        -- PASO 1: Verificar existencia del UUID
        -- ========================================
        -- Ahora que tenemos el applock, podemos verificar con seguridad
        SELECT
            @FacturaId = Id,
            @ExistenteConSAP = CASE
                WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1
                ELSE 0
            END
        FROM [dbo].[gts_pp_Facturas] WITH (UPDLOCK, HOLDLOCK)
        WHERE [Uuid] = @UUID;

        -- ========================================
        -- CASO 1: UUID ya existe con DocumentoIdSAP
        -- ========================================
        IF @FacturaId IS NOT NULL AND @ExistenteConSAP = 1
        BEGIN
            -- Ya fue procesado en SAP → RECHAZAR
            -- Lock se libera automáticamente con ROLLBACK (@LockOwner = 'Transaction')
            ROLLBACK TRANSACTION;

            SELECT 0 as Result,
                   'La factura con UUID ' + @UUID + ' ya fue procesada en SAP. No se permite duplicar.' as Message,
                   @FacturaId as FacturaId;
            RETURN;
        END

        -- ========================================
        -- CASO 2: UUID ya existe sin DocumentoIdSAP
        -- ========================================
        IF @FacturaId IS NOT NULL AND @ExistenteConSAP = 0
        BEGIN
            -- Actualizar el registro existente (REINTENTO)
            UPDATE [dbo].[gts_pp_Facturas]
            SET
                [RutaXml] = @RutaXml,
                [RutaPdf] = @RutaPdf,
                [JsonNoOrdenes] = @NoOrdenes,
                [JsonComparacion] = @JsonComparacion,
                [JsonComprobante] = @JsonComprobante,
                [FechaCompracion] = GETDATE(),
                [DocumentoIdSAP] = CASE WHEN @DocumentoIdSAP = '' THEN NULL ELSE @DocumentoIdSAP END
            WHERE [Id] = @FacturaId;

            -- Lock se libera automáticamente con COMMIT (@LockOwner = 'Transaction')
            COMMIT TRANSACTION;

            SELECT 1 as Result,
                   'Factura actualizada exitosamente (reintento)' as Message,
                   @FacturaId as FacturaId;
            RETURN;
        END

        -- ========================================
        -- CASO 3: UUID nuevo → INSERT
        -- ========================================
        INSERT INTO [dbo].[gts_pp_Facturas]
            ([Uuid], [RutaXml], [RutaPdf], [JsonNoOrdenes], [JsonComparacion], [JsonComprobante], [FechaCompracion], [DocumentoIdSAP])
        VALUES
            (@UUID, @RutaXml, @RutaPdf, @NoOrdenes, @JsonComparacion, @JsonComprobante, GETDATE(),
             CASE WHEN @DocumentoIdSAP = '' THEN NULL ELSE @DocumentoIdSAP END);

        SET @FacturaId = @@IDENTITY;

        -- Lock se libera automáticamente con COMMIT (@LockOwner = 'Transaction')
        COMMIT TRANSACTION;

        SELECT 1 as Result, '' as Message, @FacturaId as FacturaId;

    END TRY
    BEGIN CATCH

        IF @@TRANCOUNT > 0
        BEGIN
            -- Lock se libera automáticamente con ROLLBACK (@LockOwner = 'Transaction')
            ROLLBACK TRANSACTION;
        END

        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
        DECLARE @ErrorState INT = ERROR_STATE();

        SELECT 0 as Result,
               'Error al guardar factura: ' + @ErrorMessage as Message,
               NULL as FacturaId;

    END CATCH
END
GO

PRINT '✅ FIX APPLOCK aplicado exitosamente';
PRINT '';

-- =============================================
-- PASO 3: VERIFICAR DEPLOYMENT
-- =============================================
PRINT '========================================'
PRINT 'PASO 3: Verificando deployment'
PRINT '========================================'
PRINT '';

-- Verificar que el SP contiene sp_getapplock
IF OBJECT_DEFINITION(OBJECT_ID('[dbo].[GTS_PRC_GuardarFactura]')) LIKE '%sp_getapplock%'
BEGIN
    PRINT '✅ SP contiene sp_getapplock (FIX aplicado correctamente)';

    IF OBJECT_DEFINITION(OBJECT_ID('[dbo].[GTS_PRC_GuardarFactura]')) LIKE '%@LockOwner = ''Transaction''%'
    BEGIN
        PRINT '✅ SP usa @LockOwner = ''Transaction'' (locks automáticos)';
    END

    -- Verificar fecha de modificación
    SELECT
        name as StoredProcedure,
        modify_date as FechaModificacion,
        DATEDIFF(SECOND, modify_date, GETDATE()) as SegundosDesdeModificacion
    FROM sys.objects
    WHERE object_id = OBJECT_ID('[dbo].[GTS_PRC_GuardarFactura]');

    PRINT '';
    PRINT '✅ Deployment exitoso';
END
ELSE
BEGIN
    PRINT '❌ ERROR: SP NO contiene sp_getapplock';
    PRINT '   El deployment puede haber fallado';
    PRINT '   Revisar mensajes de error arriba';
END

PRINT '';
GO

-- =============================================
-- RESUMEN
-- =============================================
PRINT '╔════════════════════════════════════════════════════════╗';
PRINT '║           DEPLOYMENT COMPLETADO - QA (PBAQATS)        ║';
PRINT '╚════════════════════════════════════════════════════════╝';
PRINT '';
PRINT 'Próximos pasos:';
PRINT '1. Ejecutar VALIDACION_FIX_APPLOCK_PBAQATS.sql';
PRINT '2. Verificar que todos los tests pasen (6/6)';
PRINT '3. Si todo es exitoso → Desplegar en producción (GTS)';
PRINT '';
PRINT 'Para rollback (si es necesario):';
PRINT '  SELECT TOP 1 SPDefinition';
PRINT '  FROM [dbo].[GTS_PRC_GuardarFactura_BACKUP_QA]';
PRINT '  ORDER BY BackupDate DESC;';
PRINT '';
GO
