-- =============================================
-- VALIDAR HIPÓTESIS: 7 Duplicados del mismo UUID
-- =============================================
-- Base de datos: GTS (PRODUCCIÓN)
-- Fecha: 2025-10-30
-- Objetivo: Verificar si los 7 duplicados llegaron a SAP o no
-- =============================================

USE [GTS]
GO

SET NOCOUNT ON;

PRINT '╔════════════════════════════════════════════════════════╗';
PRINT '║  VALIDACIÓN: 7 DUPLICADOS - UUID CON MÁS INTENTOS      ║';
PRINT '╚════════════════════════════════════════════════════════╝';
PRINT '';

DECLARE @UUID NVARCHAR(50) = 'aff9e613-12aa-483c-9ea9-b2d581c8a294';

-- =============================================
-- PARTE 1: DETALLE COMPLETO DE LOS 7 REGISTROS
-- =============================================
PRINT '========================================';
PRINT 'PARTE 1: Detalle de los 7 registros';
PRINT '========================================';
PRINT '';

SELECT
    Id,
    Uuid,
    FechaCompracion,
    DocumentoIdSAP,
    CASE
        WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> ''
        THEN 'SÍ - ' + DocumentoIdSAP
        ELSE 'NO (NULL o vacío)'
    END as TieneDocumentoSAP,
    JsonNoOrdenes,
    RutaXml,
    RutaPdf
FROM [dbo].[gts_pp_Facturas]
WHERE Uuid = @UUID
ORDER BY Id;

PRINT '';
PRINT 'Verificar columna "TieneDocumentoSAP":';
PRINT 'Si TODOS dicen "NO (NULL o vacío)" → Hipótesis race condition CORRECTA';
PRINT 'Si ALGUNO tiene número SAP → Investigar por qué se procesó';
PRINT '';
GO

-- =============================================
-- PARTE 2: EXTRAER ÓRDENES DE COMPRA
-- =============================================
PRINT '========================================';
PRINT 'PARTE 2: Órdenes de Compra asociadas';
PRINT '========================================';
PRINT '';

DECLARE @UUID2 NVARCHAR(50) = 'aff9e613-12aa-483c-9ea9-b2d581c8a294';

-- Obtener el JSON de órdenes (debería ser el mismo en todos)
DECLARE @JsonOrdenes NVARCHAR(MAX);

SELECT TOP 1 @JsonOrdenes = JsonNoOrdenes
FROM [dbo].[gts_pp_Facturas]
WHERE Uuid = @UUID2;

-- Extraer las órdenes del JSON array
IF ISJSON(@JsonOrdenes) = 1
BEGIN
    -- Parsear JSON y extraer NoOrden de cada elemento
    SELECT DISTINCT
        JSON_VALUE(value, '$.NoOrden') as OrdenCompra,
        JSON_VALUE(value, '$.Proveedor') as Proveedor,
        JSON_VALUE(value, '$.Sucursal') as Sucursal,
        JSON_VALUE(value, '$.NumeroEntrada') as NumeroEntrada,
        JSON_VALUE(value, '$.EjercicioFiscal') as EjercicioFiscal
    FROM OPENJSON(@JsonOrdenes);

    PRINT '';
    PRINT 'ÓRDENES DE COMPRA A VERIFICAR EN SAP:';

    SELECT DISTINCT
        'Verificar OC: ' + JSON_VALUE(value, '$.NoOrden') +
        ' - Proveedor: ' + JSON_VALUE(value, '$.Proveedor') as VerificarEnSAP
    FROM OPENJSON(@JsonOrdenes);
END
ELSE
BEGIN
    PRINT 'JSON inválido o vacío';
    PRINT 'JSON completo: ' + ISNULL(@JsonOrdenes, 'NULL');
END

PRINT '';
GO

-- =============================================
-- PARTE 3: CONTEO Y RESUMEN
-- =============================================
PRINT '========================================';
PRINT 'PARTE 3: Resumen y conteo';
PRINT '========================================';
PRINT '';

DECLARE @UUID3 NVARCHAR(50) = 'aff9e613-12aa-483c-9ea9-b2d581c8a294';

SELECT
    COUNT(*) as TotalRegistros,
    COUNT(DISTINCT Id) as IdsDistintos,
    COUNT(DISTINCT RutaXml) as RutasDistintas,
    COUNT(DISTINCT JsonNoOrdenes) as JSONsDistintos,
    SUM(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 ELSE 0 END) as ConDocumentoSAP,
    SUM(CASE WHEN DocumentoIdSAP IS NULL OR DocumentoIdSAP = '' THEN 1 ELSE 0 END) as SinDocumentoSAP,
    MIN(FechaCompracion) as PrimeraOcurrencia,
    MAX(FechaCompracion) as UltimaOcurrencia,
    DATEDIFF(MILLISECOND, MIN(FechaCompracion), MAX(FechaCompracion)) as DiferenciaMilisegundos
FROM [dbo].[gts_pp_Facturas]
WHERE Uuid = @UUID3;

PRINT '';
GO

-- =============================================
-- PARTE 4: QUERY PARA VERIFICAR EN SAP
-- =============================================
PRINT '========================================';
PRINT 'PARTE 4: Query para SAP';
PRINT '========================================';
PRINT '';
PRINT 'PASOS PARA VERIFICAR EN SAP:';
PRINT '';
PRINT '1. Ir a transacción ME23N (Visualizar Orden de Compra)';
PRINT '2. Ingresar la orden de compra obtenida arriba';
PRINT '3. Ir a la pestaña "Entrada de Mercancías" o "Facturas"';
PRINT '4. Verificar si hay facturas asociadas con fecha 2025-10-30';
PRINT '';
PRINT 'RESULTADO ESPERADO:';
PRINT '  - Si NO hay facturas → Confirma race condition (ninguno llegó a SAP)';
PRINT '  - Si hay 1 factura → Normal (uno llegó, otros 6 fallaron)';
PRINT '  - Si hay 7 facturas → PROBLEMA CRÍTICO (todos llegaron a SAP)';
PRINT '';
GO

-- =============================================
-- PARTE 5: DIAGNÓSTICO FINAL
-- =============================================
PRINT '╔════════════════════════════════════════════════════════╗';
PRINT '║                 DIAGNÓSTICO                            ║';
PRINT '╚════════════════════════════════════════════════════════╝';
PRINT '';

DECLARE @UUID4 NVARCHAR(50) = 'aff9e613-12aa-483c-9ea9-b2d581c8a294';
DECLARE @ConSAP INT;
DECLARE @SinSAP INT;

SELECT
    @ConSAP = SUM(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 ELSE 0 END),
    @SinSAP = SUM(CASE WHEN DocumentoIdSAP IS NULL OR DocumentoIdSAP = '' THEN 1 ELSE 0 END)
FROM [dbo].[gts_pp_Facturas]
WHERE Uuid = @UUID4;

IF @ConSAP = 0
BEGIN
    PRINT '✅ CONFIRMADO: NINGUNO de los 7 registros tiene DocumentoIdSAP';
    PRINT '';
    PRINT 'CONCLUSIÓN:';
    PRINT '  - Los 7 registros fueron creados por race condition';
    PRINT '  - NINGUNO llegó a SAP (todos fallaron antes de enviar)';
    PRINT '  - Son duplicados "fantasma" en BD local';
    PRINT '  - sp_getapplock es la solución correcta';
    PRINT '';
    PRINT 'PRÓXIMO PASO:';
    PRINT '  1. Verificar en SAP que la OC no tenga facturas';
    PRINT '  2. Si SAP también muestra 0 facturas → Confirma race condition';
    PRINT '  3. Ejecutar DEPLOYMENT_FIX_APPLOCK.sql';
END
ELSE IF @ConSAP = 1
BEGIN
    PRINT '⚠️ ADVERTENCIA: 1 registro tiene DocumentoIdSAP';
    PRINT '';
    PRINT 'CONCLUSIÓN:';
    PRINT '  - 1 factura SÍ llegó a SAP (correcto)';
    PRINT '  - 6 duplicados NO llegaron a SAP (race condition)';
    PRINT '  - sp_getapplock prevendría los 6 duplicados';
    PRINT '';
    PRINT 'VERIFICAR EN SAP:';
    PRINT '  - Debería haber solo 1 factura en la OC';
END
ELSE
BEGIN
    PRINT '❌ PROBLEMA CRÍTICO: ' + CAST(@ConSAP AS VARCHAR(10)) + ' registros tienen DocumentoIdSAP';
    PRINT '';
    PRINT 'CONCLUSIÓN:';
    PRINT '  - Múltiples registros llegaron a SAP';
    PRINT '  - Puede haber facturas duplicadas en SAP';
    PRINT '';
    PRINT 'ACCIÓN REQUERIDA:';
    PRINT '  1. Verificar en SAP cuántas facturas existen';
    PRINT '  2. Si hay duplicados en SAP → Eliminar duplicados';
    PRINT '  3. Ejecutar sp_getapplock + revisar lógica de envío a SAP';
END

PRINT '';
GO

-- =============================================
-- BONUS: MOSTRAR LOS IDS PARA REFERENCIA
-- =============================================
PRINT '========================================';
PRINT 'BONUS: IDs de los 7 registros';
PRINT '========================================';
PRINT '';

DECLARE @UUID5 NVARCHAR(50) = 'aff9e613-12aa-483c-9ea9-b2d581c8a294';

SELECT
    ROW_NUMBER() OVER (ORDER BY Id) as NumeroIntento,
    Id,
    FechaCompracion,
    CASE
        WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> ''
        THEN 'SÍ - ' + DocumentoIdSAP
        ELSE 'NO'
    END as TieneDocSAP
FROM [dbo].[gts_pp_Facturas]
WHERE Uuid = @UUID5
ORDER BY Id;

PRINT '';
PRINT 'Total de registros: 7';
PRINT 'IDs mostrados arriba para referencia';
PRINT '';
GO
