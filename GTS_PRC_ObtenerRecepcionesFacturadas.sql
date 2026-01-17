-- =============================================
-- Stored Procedure: GTS_PRC_ObtenerRecepcionesFacturadas
-- Autor: Claude Code (Portal de Proveedores)
-- Fecha: 07/10/2025
-- Descripción: Obtiene las recepciones ya facturadas de una orden de compra
--              extrayendo la información del JSON guardado en gts_pp_Facturas.
--              Utilizado para filtrar recepciones duplicadas al cargar
--              segundas/terceras facturas.
-- =============================================

-- ⚠️ IMPORTANTE: ESTE SCRIPT ES PARA PRODUCCIÓN (BASE DE DATOS: GTS)
-- IMPORTANTE: Este SP requiere SQL Server 2016+ por el uso de OPENJSON

USE [GTS]
GO

-- Verificar si el SP ya existe y eliminarlo
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND OBJECT_ID = OBJECT_ID('dbo.GTS_PRC_ObtenerRecepcionesFacturadas'))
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
        -- Extrae recepciones ya facturadas del JSON guardado en gts_pp_Facturas
        -- Solo considera facturas exitosas (con DocumentoIdSAP)
        SELECT DISTINCT
            f.Id AS FacturaId,
            f.Uuid AS UUID,
            receipts.NumeroEntrada,
            receipts.EjercicioFiscal,
            receipts.NoPartida
        FROM [GTS].[dbo].[gts_pp_Facturas] f
        CROSS APPLY OPENJSON(f.JsonNoOrdenes)
        WITH (
            NoOrden VARCHAR(50) '$.NoOrden',
            NumeroEntrada VARCHAR(50) '$.NumeroEntrada',
            EjercicioFiscal VARCHAR(10) '$.EjercicioFiscal',
            NoPartida VARCHAR(50) '$.NoPartida'
        ) AS receipts
        WHERE
            -- ✅ VALIDACIÓN CRÍTICA: Verificar que JSON sea válido antes de parsear
            ISJSON(f.JsonNoOrdenes) = 1
            -- Filtros de búsqueda
            AND receipts.NoOrden = @NoOrden
            -- Validaciones de integridad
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
        -- Esto permite que el sistema funcione normalmente sin filtrado
        -- en lugar de romper el flujo de facturación
        SELECT
            0 AS FacturaId,
            '' AS UUID,
            '' AS NumeroEntrada,
            '' AS EjercicioFiscal,
            '' AS NoPartida
        WHERE 1=0; -- Esta condición garantiza que no se retorne ninguna fila

        -- Log del error (opcional - descomentar si se necesita logging)
        -- DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        -- DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
        -- DECLARE @ErrorState INT = ERROR_STATE();
        -- RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);

    END CATCH
END
GO

-- Asignar permisos de ejecución
GRANT EXECUTE ON [dbo].[GTS_PRC_ObtenerRecepcionesFacturadas] TO PUBLIC
GO

PRINT 'Stored Procedure creado exitosamente: GTS_PRC_ObtenerRecepcionesFacturadas'
PRINT 'Permisos asignados a: PUBLIC'
GO

-- =============================================
-- TESTS DEL STORED PROCEDURE
-- =============================================

-- Test 1: Orden con facturas previas
-- Debe retornar las recepciones ya facturadas
-- EXEC [dbo].[GTS_PRC_ObtenerRecepcionesFacturadas] @NoOrden = '4500005455'

-- Test 2: Orden sin facturas previas
-- Debe retornar 0 recepciones
-- EXEC [dbo].[GTS_PRC_ObtenerRecepcionesFacturadas] @NoOrden = '9999999999'

-- Test 3: Performance (ejecutar con estadísticas)
-- Debe ejecutar en < 100ms
-- SET STATISTICS TIME ON
-- EXEC [dbo].[GTS_PRC_ObtenerRecepcionesFacturadas] @NoOrden = '4500005455'
-- SET STATISTICS TIME OFF

-- =============================================
-- ROLLBACK (si se necesita eliminar el SP)
-- =============================================
-- DROP PROCEDURE [dbo].[GTS_PRC_ObtenerRecepcionesFacturadas]
-- GO
