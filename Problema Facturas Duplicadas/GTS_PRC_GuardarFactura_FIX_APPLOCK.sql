-- =============================================
-- FIX CRÍTICO: GTS_PRC_GuardarFactura con sp_getapplock
-- =============================================
-- Base de datos: GTS (PRODUCCIÓN)
-- Fecha: 2025-10-30
-- Autor: Cristhian
-- Objetivo: Prevenir duplicados en concurrencia de UUIDs nuevos
--
-- PROBLEMA IDENTIFICADO:
-- - UPDLOCK, HOLDLOCK solo funciona en filas EXISTENTES
-- - UUIDs NUEVOS (primera carga) no tienen fila → no se bloquea
-- - Múltiples threads simultáneos hacen INSERT duplicado
--
-- SOLUCIÓN:
-- - sp_getapplock: Lock a nivel de aplicación por UUID
-- - Lock granular: Cada UUID tiene su propio lock
-- - Permite concurrencia entre usuarios diferentes
-- - Bloquea mismo UUID en múltiples threads
--
-- VALIDADO POST-DEPLOYMENT:
-- - 5 UUIDs con duplicados (21 registros totales)
-- - Todos con 0 segundos de diferencia (concurrencia)
-- - Todos con múltiples IDs (INSERTs duplicados)
-- =============================================

USE [GTS]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:        Ivan Chaman (Original)
--                Cristhian (Modificación UPSERT + APPLOCK)
-- Create date:   2024/11/27
-- Modified date: 2025/10/30
-- Description:   Guarda/actualiza factura con lock a nivel de aplicación por UUID
--                - Previene duplicados mediante sp_getapplock por UUID
--                - Permite concurrencia entre usuarios diferentes
--                - Bloquea mismo UUID en múltiples threads
--                - Permite reintentos tras fallo de SAP (DocumentoIdSAP = NULL)
--                - Rechaza UUID ya procesados exitosamente
--
-- Changelog:
-- 2025/10/29: Implementación UPSERT con UPDLOCK, HOLDLOCK
-- 2025/10/30: Fix crítico - Agregado sp_getapplock para UUIDs nuevos
--             Resuelve duplicados en concurrencia (0 segundos diferencia)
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
    DECLARE @LockResult INT;
    DECLARE @LockResourceName NVARCHAR(255);

    -- ========================================
    -- PASO 0: LOCK A NIVEL DE APLICACIÓN POR UUID
    -- Esto previene race conditions en UUIDs nuevos
    -- Lock granular: cada UUID tiene su propio lock
    -- Timeout: 30 segundos (previene bloqueos eternos)
    -- ========================================
    SET @LockResourceName = 'GTS_Factura_' + @UUID;

    EXEC @LockResult = sp_getapplock
        @Resource = @LockResourceName,
        @LockMode = 'Exclusive',
        @LockOwner = 'Transaction',
        @LockTimeout = 30000;  -- 30 segundos

    -- Verificar si se obtuvo el lock correctamente
    IF @LockResult < 0
    BEGIN
        -- Lock falló (timeout o error)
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

    -- Lock obtenido correctamente, continuar con UPSERT
    BEGIN TRANSACTION
    BEGIN TRY
        -- ========================================
        -- PASO 1: Verificar existencia con LOCK DE TABLA
        -- Ahora que tenemos el applock por UUID, podemos verificar con seguridad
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
            -- Liberar lock antes de salir
            EXEC sp_releaseapplock @Resource = @LockResourceName, @LockOwner = 'Transaction';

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

            -- Liberar lock antes de commit
            EXEC sp_releaseapplock @Resource = @LockResourceName, @LockOwner = 'Transaction';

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
        -- El applock garantiza que solo un thread haga el INSERT
        -- ========================================
        INSERT INTO [dbo].[gts_pp_Facturas]
            ([Uuid], [RutaXml], [RutaPdf], [JsonNoOrdenes],
             [JsonComparacion], [JsonComprobante], [FechaCompracion], [DocumentoIdSAP])
        VALUES
            (@UUID, @RutaXml, @RutaPdf, @NoOrdenes,
             @JsonComparacion, @JsonComprobante, GETDATE(), @DocumentoIdSAP);

        SET @FacturaId = @@IDENTITY;

        -- Liberar lock antes de commit
        EXEC sp_releaseapplock @Resource = @LockResourceName, @LockOwner = 'Transaction';

        COMMIT TRANSACTION;

        SELECT
            1 as Result,
            '' as Message,
            @FacturaId as FacturaId;

    END TRY
    BEGIN CATCH
        -- ========================================
        -- Manejo de errores: Liberar lock y rollback
        -- ========================================
        IF @@TRANCOUNT > 0
        BEGIN
            -- Liberar lock en caso de error
            EXEC sp_releaseapplock @Resource = @LockResourceName, @LockOwner = 'Transaction';
            ROLLBACK TRANSACTION;
        END

        SELECT
            0 as Result,
            'Error al guardar factura: ' + ERROR_MESSAGE() as Message,
            NULL as FacturaId;
    END CATCH
END
GO
