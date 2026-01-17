-- =============================================
-- Fix for GTS_PRC_ProcesoComparacion (PRODUCTION - GTS Database)
-- Problem: Grouping by SKU only causes products with same SKU but different prices
--          (bonifications at $0.01 and regular products) to be merged incorrectly
-- Solution: Add PrecioUnitario to GROUP BY clause to keep them as separate rows
-- Date: 17/10/2025
-- Author: Claude Code (based on analysis of bonification grouping issue)
-- =============================================

USE [GTS]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:        Ivan Chaman
-- Create date: 2024/11/27
-- Description:    Proceso de comparacion entre xml y recepcion
-- Modified: 17/10/2025 - Added PrecioUnitario to GROUP BY to fix bonification grouping
-- =============================================
ALTER PROCEDURE [dbo].[GTS_PRC_ProcesoComparacion]
     @jsonFactura as varchar(max),
     @jsonOrden as varchar(max)
AS
BEGIN
    SET NOCOUNT ON;
    declare @toleranciaV decimal(18,2) = (SELECT Valor FROM [dbo].[gts_pp_Configuraciones] where Clave = 'ToleranciaValor')
    declare @toleranciaP decimal(18,2) = (SELECT Valor FROM [dbo].[gts_pp_Configuraciones] where Clave = 'ToleranciaPorcentaje')
    declare   @OrdenesCompra as table (SKU varchar(255)
                , Descripcion varchar(255)
                , Cantidad decimal(18,6)
                , PrecioUnitario decimal(18,6)
                )
    declare @ItemsXMl as table (
     Id varchar(255)
                , Descripcion varchar(255)
                , Cantidad decimal(18,6)
                , PrecioUnitario decimal(18,6)    )

    -- FIX: Changed sum(PrecioUnitario) to PrecioUnitario and added PrecioUnitario to GROUP BY
    -- This prevents bonifications (price $0.00 or $0.01) from being merged with regular products
    Insert into @OrdenesCompra(SKU,Descripcion,Cantidad,PrecioUnitario)
    select SKU,max(Descripcion),sum(Cantidad),PrecioUnitario from openjson (@jsonOrden)
    with(
            SKU varchar(255)
        , Descripcion varchar(255)
        , Cantidad decimal(18,6)
        , PrecioUnitario decimal(18,6)
        )
        group by SKU, PrecioUnitario -- FIX: Added PrecioUnitario to GROUP BY

    -- FIX: Also fixed for XML side for consistency (though less critical)
    Insert into @ItemsXMl(Id,Descripcion,Cantidad,PrecioUnitario)
    select Id,max(Descripcion),sum(Cantidad),PrecioUnitario from
    openjson (@jsonFactura)
        with(
                 Id varchar(255)
                , Descripcion varchar(255)
                , Cantidad decimal(18,6)
                , PrecioUnitario decimal(18,6)
                )
    group by Id, PrecioUnitario -- FIX: Added PrecioUnitario to GROUP BY

    SELECT
       ROW_NUMBER() OVER (ORDER BY A.SKU DESC) AS Id,
       A.SKU RecepcionSKU
      ,A.Descripcion RecepcionDescripcion
      ,A.[Cantidad] RecepcionCantidad
      ,A.PrecioUnitario RecepcionPrecio
       ,Agrupados.Total TotalElementos
      ,isnull(B.[Id],'') XMLSKU
      ,isnull(B.[Id],'') PrevioXMLSKU
      ,isnull(B.Descripcion,'') XMLDescripcion
      ,case when isnull(B.[Cantidad],0)>A.[Cantidad] then A.[Cantidad] else isnull(B.[Cantidad],0)end  XMLCantidad
      ,isnull(B.PrecioUnitario,0) XMLPrecio
    FROM  @OrdenesCompra A
        left join @ItemsXMl B on A.SKU = B.Id
            AND --hacemos filtros por limite inferior
                (isnull(B.PrecioUnitario,0)  * case
                                    when isnull(B.[Cantidad],0)>A.[Cantidad] then A.[Cantidad] --esto se debe a q esta topado a la recepcion
                                    else isnull(B.[Cantidad],0) end)                        >= (A.[Cantidad] *A.PrecioUnitario) - CASE  --buscamos que es mas chico la tolerancia por valor o la tolerancia por porcentaje
                                                                                                                                    WHEN @toleranciaV <  (A.[Cantidad] *A.PrecioUnitario) * (@toleranciaP / 100) THEN @toleranciaV
                                                                                                                                ELSE (A.[Cantidad] *A.PrecioUnitario) * (@toleranciaP / 100) END
            AND --hacemos filtros por limite superior
                (isnull(B.PrecioUnitario,0)  * case
                                    when isnull(B.[Cantidad],0)>A.[Cantidad] then A.[Cantidad] --esto se debe a q esta topado a la recepcion
                                    else isnull(B.[Cantidad],0) end)                        <=  (A.[Cantidad] *A.PrecioUnitario) + CASE --buscamos que es mas chico la tolerancia por valor o la tolerancia por porcentaje
                                                                                                                                    WHEN @toleranciaV <  (A.[Cantidad] *A.PrecioUnitario) * (@toleranciaP / 100) THEN @toleranciaV
                                                                                                                                    ELSE (A.[Cantidad] *A.PrecioUnitario) * (@toleranciaP / 100) END


        outer apply (select SKU,count(SKU) total from @OrdenesCompra where SKU = A.SKU group by SKU) Agrupados
    Order by  A.SKU asc
END
GO

PRINT ''
PRINT '=========================================='
PRINT 'Stored Procedure GTS_PRC_ProcesoComparacion UPDATED SUCCESSFULLY'
PRINT '=========================================='
PRINT 'Changes applied:'
PRINT '  1. Line 29: Changed sum(PrecioUnitario) to PrecioUnitario (Receipt side)'
PRINT '  2. Line 36: Added PrecioUnitario to GROUP BY clause (Receipt side)'
PRINT '  3. Line 41: Changed sum(PrecioUnitario) to PrecioUnitario (XML side)'
PRINT '  4. Line 48: Added PrecioUnitario to GROUP BY clause (XML side)'
PRINT ''
PRINT 'Effect: Products with same SKU but different prices (bonifications)'
PRINT '        will now be kept as separate rows instead of being merged.'
PRINT ''
PRINT 'Example: SKU "7501165008892" with 60 units @ $50.83 and 12 units @ $0.01'
PRINT '         BEFORE: 1 row with 72 units @ $50.84 (WRONG - summed prices)'
PRINT '         AFTER:  2 rows with correct individual prices (CORRECT)'
PRINT '=========================================='
