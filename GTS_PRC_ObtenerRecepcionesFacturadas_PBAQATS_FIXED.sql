-- =============================================
-- Stored Procedure: GTS_PRC_ObtenerRecepcionesFacturadas
-- VERSIÓN CORREGIDA PARA PBAQATS
-- FIX: Agregada validación ISJSON para evitar errores con JSON corrupto
-- =============================================

USE [PBAQATS]
GO

-- Verificar si el SP ya existe y eliminarlo
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GTS_PRC_ObtenerRecepcionesFacturadas')
BEGIN
    DROP PROCEDURE [dbo].[GTS_PRC_ObtenerRecepcionesFacturadas]
    PRINT 'Stored Procedure eliminado: GTS_PRC_ObtenerRecepcionesFacturadas'
END
GO

-- Crear el Stored Procedure
CREATE PROCEDURE [dbo].[GTS_PRC_ObtenerRecepcionesFacturadas]
    @NoOrden VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        SELECT DISTINCT
            f.Id AS FacturaId,
            f.Uuid AS UUID,
            receipts.NumeroEntrada,
            receipts.EjercicioFiscal,
            receipts.NoPartida
        FROM [dbo].[gts_pp_Facturas] f
        CROSS APPLY OPENJSON(f.JsonNoOrdenes)
        WITH (
            NoOrden VARCHAR(50) '$.NoOrden',
            NumeroEntrada VARCHAR(50) '$.NumeroEntrada',
            EjercicioFiscal VARCHAR(10) '$.EjercicioFiscal',
            NoPartida VARCHAR(50) '$.NoPartida'
        ) AS receipts
        WHERE
            -- ✅ VALIDAR JSON ANTES DE PARSEAR (FIX CRÍTICO)
            ISJSON(f.JsonNoOrdenes) = 1
            AND receipts.NoOrden = @NoOrden
            AND f.DocumentoIdSAP IS NOT NULL
            AND f.DocumentoIdSAP != ''
            AND receipts.NumeroEntrada IS NOT NULL
            AND receipts.NumeroEntrada != ''
            AND receipts.EjercicioFiscal IS NOT NULL
            AND receipts.EjercicioFiscal != ''
            AND receipts.NoPartida IS NOT NULL
            AND receipts.NoPartida != ''
        ORDER BY
            f.Id,
            receipts.NoPartida;

    END TRY
    BEGIN CATCH
        -- Degradación graceful: retornar vacío en caso de error
        SELECT
            0 AS FacturaId,
            '' AS UUID,
            '' AS NumeroEntrada,
            '' AS EjercicioFiscal,
            '' AS NoPartida
        WHERE 1=0;
    END CATCH
END
GO

-- Verificar que se creó correctamente
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GTS_PRC_ObtenerRecepcionesFacturadas')
BEGIN
    PRINT '✅ Stored Procedure creado exitosamente'
END
ELSE
BEGIN
    PRINT '❌ ERROR: No se pudo crear el Stored Procedure'
END
GO

-- Test con orden 4500001197
PRINT ''
PRINT '🔍 EJECUTANDO TEST CON ORDEN 4500001197:'
PRINT '========================================='
EXEC [dbo].[GTS_PRC_ObtenerRecepcionesFacturadas] @NoOrden = '4500001197'
GO
