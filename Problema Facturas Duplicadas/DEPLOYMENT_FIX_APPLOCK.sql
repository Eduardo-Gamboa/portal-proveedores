-- =============================================
-- DEPLOYMENT: FIX APPLOCK
-- =============================================
-- Base de datos: GTS (PRODUCCIÓN)
-- Fecha: 2025-10-30
-- Objetivo: Aplicar fix sp_getapplock para prevenir duplicados en UUIDs nuevos
-- =============================================

USE [GTS]
GO

PRINT '╔════════════════════════════════════════════════════════╗';
PRINT '║        DEPLOYMENT: FIX APPLOCK - GTS_PRC_GuardarFactura║';
PRINT '╚════════════════════════════════════════════════════════╝';
PRINT '';

-- =============================================
-- PASO 1: Hacer backup del SP actual
-- =============================================
PRINT '========================================';
PRINT 'PASO 1: Backup del SP actual';
PRINT '========================================';

-- Guardar versión actual en tabla de backup
INSERT INTO [dbo].[GTS_PRC_GuardarFactura_BACKUP] (SPDefinition, Comentario)
SELECT
    OBJECT_DEFINITION(OBJECT_ID('[dbo].[GTS_PRC_GuardarFactura]')),
    'Backup antes de aplicar FIX APPLOCK - ' + CONVERT(VARCHAR(20), GETDATE(), 120);

PRINT '✅ Backup guardado';
PRINT '';
GO

-- =============================================
-- PASO 2: Aplicar FIX con sp_getapplock
-- =============================================
PRINT '========================================';
PRINT 'PASO 2: Aplicando FIX APPLOCK';
PRINT '========================================';
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[GTS_PRC_GuardarFactura] (
    @UUID nvarchar(50),
    @RutaXml  nvarchar(1000),
    @RutaPdf nvarchar(1000),
    @NoOrdenes nvarchar(max),
    @JsonComparacion nvarchar(max),
    @JsonComprobante nvarchar(max),
    @DocumentoIdSAP nvarchar(100)
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @FacturaId INT;
    DECLARE @ExistenteConSAP BIT = 0;
    DECLARE @LockResult INT;
    DECLARE @LockResourceName NVARCHAR(255);

    -- ========================================
    -- PASO 0: INICIAR TRANSACCIÓN Y OBTENER LOCK
    -- ========================================
    -- IMPORTANTE: Iniciar transacción ANTES de sp_getapplock
    -- porque usamos @LockOwner = 'Transaction'
    BEGIN TRANSACTION
    BEGIN TRY

        SET @LockResourceName = 'GTS_Factura_' + @UUID;

        EXEC @LockResult = sp_getapplock
            @Resource = @LockResourceName,
            @LockMode = 'Exclusive',
            @LockOwner = 'Transaction',
            @LockTimeout = 30000;

        IF @LockResult < 0
        BEGIN
            ROLLBACK TRANSACTION;
            SELECT
                0 as Result,
                CASE @LockResult
                    WHEN -1 THEN 'Error: Lock timeout (otro proceso está usando el mismo UUID)'
                    WHEN -2 THEN 'Error: Lock cancelado'
                    WHEN -3 THEN 'Error: Lock deadlock'
                    ELSE 'Error desconocido al obtener lock: ' + CAST(@LockResult AS NVARCHAR(10))
                END as Message,
                NULL as FacturaId;
            RETURN;
        END
        -- ========================================
        -- PASO 1: Verificar existencia
        -- ========================================
        SELECT
            @FacturaId = Id,
            @ExistenteConSAP = CASE
                WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> ''
                THEN 1
                ELSE 0
            END
        FROM [dbo].[gts_pp_Facturas] WITH (UPDLOCK, HOLDLOCK)
        WHERE [Uuid] = @UUID;

        -- ========================================
        -- CASO 1: UUID ya procesado en SAP
        -- ========================================
        IF @FacturaId IS NOT NULL AND @ExistenteConSAP = 1
        BEGIN
            -- Lock se libera automáticamente con ROLLBACK (@LockOwner = 'Transaction')
            ROLLBACK TRANSACTION;

            SELECT
                0 as Result,
                'El UUID ya fue procesado exitosamente en SAP. DocumentoSAP: ' + ISNULL(DocumentoIdSAP, '') as Message,
                @FacturaId as FacturaId
            FROM [dbo].[gts_pp_Facturas]
            WHERE Id = @FacturaId;

            RETURN;
        END

        -- ========================================
        -- CASO 2: UUID existe pero falló en SAP
        -- ========================================
        IF @FacturaId IS NOT NULL AND @ExistenteConSAP = 0
        BEGIN
            UPDATE [dbo].[gts_pp_Facturas]
            SET
                [RutaXml] = @RutaXml,
                [RutaPdf] = @RutaPdf,
                [JsonNoOrdenes] = @NoOrdenes,
                [JsonComparacion] = @JsonComparacion,
                [JsonComprobante] = @JsonComprobante,
                [FechaCompracion] = GETDATE(),
                [DocumentoIdSAP] = @DocumentoIdSAP
            WHERE [Uuid] = @UUID;

            -- Lock se libera automáticamente con COMMIT (@LockOwner = 'Transaction')
            COMMIT TRANSACTION;

            SELECT
                1 as Result,
                'Factura actualizada (reintento tras fallo previo)' as Message,
                @FacturaId as FacturaId;

            RETURN;
        END

        -- ========================================
        -- CASO 3: UUID nuevo
        -- ========================================
        INSERT INTO [dbo].[gts_pp_Facturas]
            ([Uuid], [RutaXml], [RutaPdf], [JsonNoOrdenes],
             [JsonComparacion], [JsonComprobante], [FechaCompracion], [DocumentoIdSAP])
        VALUES
            (@UUID, @RutaXml, @RutaPdf, @NoOrdenes,
             @JsonComparacion, @JsonComprobante, GETDATE(), @DocumentoIdSAP);

        SET @FacturaId = @@IDENTITY;

        -- Lock se libera automáticamente con COMMIT (@LockOwner = 'Transaction')
        COMMIT TRANSACTION;

        SELECT
            1 as Result,
            '' as Message,
            @FacturaId as FacturaId;

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
        BEGIN
            -- Lock se libera automáticamente con ROLLBACK (@LockOwner = 'Transaction')
            ROLLBACK TRANSACTION;
        END

        SELECT
            0 as Result,
            'Error al guardar factura: ' + ERROR_MESSAGE() as Message,
            NULL as FacturaId;
    END CATCH
END
GO

PRINT '✅ FIX APPLOCK aplicado';
PRINT '';
GO

-- =============================================
-- PASO 3: Verificar deployment
-- =============================================
PRINT '========================================';
PRINT 'PASO 3: Verificación';
PRINT '========================================';

SELECT
    OBJECT_NAME(object_id) AS ProcedureName,
    modify_date AS FechaModificacion,
    LEN(OBJECT_DEFINITION(OBJECT_ID('[dbo].[GTS_PRC_GuardarFactura]'))) as TamañoCaracteres,
    CASE
        WHEN modify_date > DATEADD(MINUTE, -5, GETDATE())
        THEN '✅ Modificado recientemente'
        ELSE '⚠️ No se modificó recientemente'
    END AS Estado
FROM sys.procedures
WHERE name = 'GTS_PRC_GuardarFactura';

-- Verificar que contiene sp_getapplock
IF OBJECT_DEFINITION(OBJECT_ID('[dbo].[GTS_PRC_GuardarFactura]')) LIKE '%sp_getapplock%'
BEGIN
    PRINT '✅ SP contiene sp_getapplock (FIX aplicado correctamente)';
END
ELSE
BEGIN
    PRINT '⚠️ ADVERTENCIA: SP NO contiene sp_getapplock';
END

PRINT '';
GO

-- =============================================
-- RESUMEN
-- =============================================
PRINT '╔════════════════════════════════════════════════════════╗';
PRINT '║                    DEPLOYMENT COMPLETADO               ║';
PRINT '╚════════════════════════════════════════════════════════╝';
PRINT '';
PRINT 'Próximos pasos:';
PRINT '1. Ejecutar VALIDACION_FIX_APPLOCK.sql';
PRINT '2. Monitorear duplicados durante 24-48 horas';
PRINT '3. Verificar logs para detectar timeouts';
PRINT '';
GO
