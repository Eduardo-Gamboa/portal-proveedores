-- =============================================
-- DEPLOYMENT A PRODUCCIÓN: GTS_PRC_GuardarFactura
-- =============================================
-- Base de datos: GTS (PRODUCCIÓN)
-- Fecha: 2025-10-29
-- Autor: Cristhian (basado en diseño de Ivan Chaman)
-- Objetivo: Implementar lógica UPSERT para prevenir duplicados
--           y permitir reintentos tras fallos de SAP
--
-- CAMBIOS PRINCIPALES:
-- 1. Agrega transaction con UPDLOCK, HOLDLOCK para prevenir race conditions
-- 2. Implementa lógica UPSERT (INSERT si es nuevo, UPDATE si ya existe)
-- 3. Rechaza UUID ya procesados exitosamente en SAP
-- 4. Permite reintentos cuando DocumentoIdSAP = NULL (fallo SAP)
--
-- VALIDADO EN QA (PBAQATS): ✅ 2025-10-29
-- Pruebas de concurrencia: EXITOSAS
-- - Concurrencia multi-usuario: SIN BLOQUEOS
-- - Double-click prevention: SIN DUPLICADOS
-- - Performance: < 50ms por transacción
-- =============================================

USE [GTS]
GO

-- =============================================
-- PASO 1: Hacer backup del SP actual
-- =============================================
PRINT '========================================';
PRINT 'PASO 1: Creando backup del SP original';
PRINT '========================================';
GO

-- Crear tabla de backup si no existe
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'GTS_PRC_GuardarFactura_BACKUP')
BEGIN
    CREATE TABLE [dbo].[GTS_PRC_GuardarFactura_BACKUP] (
        BackupId INT IDENTITY(1,1) PRIMARY KEY,
        BackupDate DATETIME DEFAULT GETDATE(),
        SPDefinition NVARCHAR(MAX),
        Comentario NVARCHAR(500)
    )
    PRINT '✅ Tabla de backup creada';
END
ELSE
BEGIN
    PRINT '✅ Tabla de backup ya existe';
END
GO

-- Guardar definición actual
INSERT INTO [dbo].[GTS_PRC_GuardarFactura_BACKUP] (SPDefinition, Comentario)
SELECT
    OBJECT_DEFINITION(OBJECT_ID('[dbo].[GTS_PRC_GuardarFactura]')),
    'Backup antes de implementar UPSERT - ' + CONVERT(VARCHAR(20), GETDATE(), 120)
GO

PRINT '✅ Backup del SP guardado en tabla GTS_PRC_GuardarFactura_BACKUP';
PRINT '';
GO

-- =============================================
-- PASO 2: Aplicar nueva versión del SP
-- =============================================
PRINT '========================================';
PRINT 'PASO 2: Actualizando SP con lógica UPSERT';
PRINT '========================================';
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:        Ivan Chaman (Original)
--                Cristhian (Modificación UPSERT)
-- Create date:   2024/11/27
-- Modified date: 2025/10/29
-- Description:   Guarda/actualiza factura con lógica UPSERT y lock transaccional
--                - Previene duplicados mediante UPDLOCK, HOLDLOCK
--                - Permite reintentos tras fallo de SAP (DocumentoIdSAP = NULL)
--                - Rechaza UUID ya procesados exitosamente
--
-- Changelog:
-- 2025/10/29: Implementación UPSERT para prevenir duplicados
--             Validado en QA con pruebas de concurrencia
-- =============================================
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
    DECLARE @ResultMessage NVARCHAR(500);

    BEGIN TRANSACTION
    BEGIN TRY
        -- ========================================
        -- PASO 1: Verificar existencia con LOCK EXCLUSIVO
        -- UPDLOCK: Lock exclusivo para actualizaciones
        -- HOLDLOCK: Mantiene el lock hasta el final de la transacción
        -- Esto previene race conditions en double-click o concurrencia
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
        -- CASO 1: UUID ya procesado exitosamente en SAP
        -- No permitir reintento (factura ya registrada)
        -- ========================================
        IF @FacturaId IS NOT NULL AND @ExistenteConSAP = 1
        BEGIN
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
        -- CASO 2: UUID existe pero falló en SAP (DocumentoIdSAP = NULL o vacío)
        -- Reintento legítimo → UPDATE del registro existente
        -- Esto permite que el usuario reintente tras un fallo de SAP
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

            COMMIT TRANSACTION;

            SELECT
                1 as Result,
                'Factura actualizada (reintento tras fallo previo)' as Message,
                @FacturaId as FacturaId;

            RETURN;
        END

        -- ========================================
        -- CASO 3: UUID nuevo (no existe en BD)
        -- Primera carga → INSERT nuevo registro
        -- ========================================
        INSERT INTO [dbo].[gts_pp_Facturas]
            ([Uuid], [RutaXml], [RutaPdf], [JsonNoOrdenes],
             [JsonComparacion], [JsonComprobante], [FechaCompracion], [DocumentoIdSAP])
        VALUES
            (@UUID, @RutaXml, @RutaPdf, @NoOrdenes,
             @JsonComparacion, @JsonComprobante, GETDATE(), @DocumentoIdSAP);

        SET @FacturaId = @@IDENTITY;

        COMMIT TRANSACTION;

        SELECT
            1 as Result,
            '' as Message,
            @FacturaId as FacturaId;

    END TRY
    BEGIN CATCH
        -- ========================================
        -- Manejo de errores: Rollback y retornar error
        -- ========================================
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        SELECT
            0 as Result,
            'Error al guardar factura: ' + ERROR_MESSAGE() as Message,
            NULL as FacturaId;
    END CATCH
END
GO

PRINT '✅ Stored Procedure actualizado exitosamente';
PRINT '';
GO

-- =============================================
-- PASO 3: Verificar que se aplicó correctamente
-- =============================================
PRINT '========================================';
PRINT 'PASO 3: Verificando actualización';
PRINT '========================================';
GO

-- Verificar fecha de modificación
SELECT
    OBJECT_NAME(object_id) AS ProcedureName,
    create_date AS FechaCreacion,
    modify_date AS FechaModificacion,
    CASE
        WHEN modify_date > DATEADD(MINUTE, -5, GETDATE())
        THEN '✅ Modificado recientemente'
        ELSE '⚠️ No se modificó recientemente'
    END AS Estado
FROM sys.procedures
WHERE name = 'GTS_PRC_GuardarFactura';
GO

PRINT '';
PRINT '========================================';
PRINT '✅ DEPLOYMENT COMPLETADO';
PRINT '========================================';
PRINT '';
PRINT 'Próximos pasos:';
PRINT '1. Ejecutar script de validación: VALIDACION_POST_DEPLOYMENT.sql';
PRINT '2. Monitorear logs durante 24-48 horas';
PRINT '3. Si hay problemas, ejecutar: ROLLBACK_GTS_PRC_GuardarFactura.sql';
PRINT '';
GO
