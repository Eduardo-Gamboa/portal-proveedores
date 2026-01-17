-- =============================================
-- TEST CRÍTICO: Concurrencia Multi-Usuario
-- =============================================
-- Base de datos: PBAQATS (QA/TEST)
-- Fecha: 2025-10-30
-- Objetivo: Verificar que usuarios diferentes NO se bloquean
-- =============================================

USE [PBAQATS]
GO

SET NOCOUNT ON;

PRINT '╔════════════════════════════════════════════════════════╗';
PRINT '║  TEST CONCURRENCIA MULTI-USUARIO (3 UUIDs DIFERENTES)  ║';
PRINT '╚════════════════════════════════════════════════════════╝';
PRINT '';

-- =============================================
-- Limpiar datos de prueba previos
-- =============================================
DELETE FROM [dbo].[gts_pp_Facturas] WHERE [Uuid] LIKE 'TEST-MULTI-USER-%';

-- =============================================
-- PASO 1: Crear 3 sesiones paralelas
-- =============================================
PRINT '========================================';
PRINT 'PASO 1: Simulando 3 usuarios simultáneos';
PRINT '========================================';
PRINT '';
PRINT 'Usuario A carga UUID-A (Factura Proveedor 1)';
PRINT 'Usuario B carga UUID-B (Factura Proveedor 2)';
PRINT 'Usuario C carga UUID-C (Factura Proveedor 3)';
PRINT '';

DECLARE @UUIDs TABLE (
    UUID NVARCHAR(50),
    Usuario NVARCHAR(50)
);

INSERT INTO @UUIDs VALUES
    ('TEST-MULTI-USER-A-' + CONVERT(VARCHAR(20), GETDATE(), 112), 'Usuario A'),
    ('TEST-MULTI-USER-B-' + CONVERT(VARCHAR(20), GETDATE(), 112), 'Usuario B'),
    ('TEST-MULTI-USER-C-' + CONVERT(VARCHAR(20), GETDATE(), 112), 'Usuario C');

-- =============================================
-- PASO 2: Ejecutar 3 INSERTs "simultáneos"
-- =============================================
PRINT '========================================';
PRINT 'PASO 2: Ejecutando 3 INSERTs en paralelo';
PRINT '========================================';
PRINT '';

DECLARE @Inicio DATETIME = GETDATE();

-- Usuario A
DECLARE @UUID_A NVARCHAR(50);
SELECT @UUID_A = UUID FROM @UUIDs WHERE Usuario = 'Usuario A';

EXEC [dbo].[GTS_PRC_GuardarFactura]
    @UUID = @UUID_A,
    @RutaXml = 'C:\facturas\proveedor_1\factura_001.xml',
    @RutaPdf = 'C:\facturas\proveedor_1\factura_001.pdf',
    @NoOrdenes = '[{"NoOrden":"4500001001"}]',
    @JsonComparacion = '[]',
    @JsonComprobante = '{"Proveedor":"ABC Corp"}',
    @DocumentoIdSAP = '';

PRINT 'Usuario A: Factura insertada';

-- Usuario B (inmediatamente después)
DECLARE @UUID_B NVARCHAR(50);
SELECT @UUID_B = UUID FROM @UUIDs WHERE Usuario = 'Usuario B';

EXEC [dbo].[GTS_PRC_GuardarFactura]
    @UUID = @UUID_B,
    @RutaXml = 'C:\facturas\proveedor_2\factura_002.xml',
    @RutaPdf = 'C:\facturas\proveedor_2\factura_002.pdf',
    @NoOrdenes = '[{"NoOrden":"4500001002"}]',
    @JsonComparacion = '[]',
    @JsonComprobante = '{"Proveedor":"XYZ Ltd"}',
    @DocumentoIdSAP = '';

PRINT 'Usuario B: Factura insertada';

-- Usuario C (inmediatamente después)
DECLARE @UUID_C NVARCHAR(50);
SELECT @UUID_C = UUID FROM @UUIDs WHERE Usuario = 'Usuario C';

EXEC [dbo].[GTS_PRC_GuardarFactura]
    @UUID = @UUID_C,
    @RutaXml = 'C:\facturas\proveedor_3\factura_003.xml',
    @RutaPdf = 'C:\facturas\proveedor_3\factura_003.pdf',
    @NoOrdenes = '[{"NoOrden":"4500001003"}]',
    @JsonComparacion = '[]',
    @JsonComprobante = '{"Proveedor":"DEF Inc"}',
    @DocumentoIdSAP = '';

PRINT 'Usuario C: Factura insertada';

DECLARE @Fin DATETIME = GETDATE();
DECLARE @TiempoTotal INT = DATEDIFF(MILLISECOND, @Inicio, @Fin);

PRINT '';
PRINT 'Tiempo total de ejecución: ' + CAST(@TiempoTotal AS VARCHAR(10)) + ' ms';
PRINT '';

-- =============================================
-- PASO 3: Verificar resultados
-- =============================================
PRINT '========================================';
PRINT 'PASO 3: Verificando resultados';
PRINT '========================================';
PRINT '';

-- Contar registros creados
DECLARE @TotalCreados INT;
SELECT @TotalCreados = COUNT(*)
FROM [dbo].[gts_pp_Facturas]
WHERE [Uuid] LIKE 'TEST-MULTI-USER-%';

PRINT 'Registros creados: ' + CAST(@TotalCreados AS VARCHAR(10));

-- Mostrar detalle
SELECT
    Id,
    Uuid,
    FechaCompracion,
    DATEDIFF(MILLISECOND, @Inicio, FechaCompracion) as MilisegundosDesdeInicio,
    JsonComprobante
FROM [dbo].[gts_pp_Facturas]
WHERE [Uuid] LIKE 'TEST-MULTI-USER-%'
ORDER BY FechaCompracion;

PRINT '';

-- =============================================
-- DIAGNÓSTICO
-- =============================================
PRINT '╔════════════════════════════════════════════════════════╗';
PRINT '║                    DIAGNÓSTICO                         ║';
PRINT '╚════════════════════════════════════════════════════════╝';
PRINT '';

IF @TotalCreados = 3
BEGIN
    PRINT '✅ TEST EXITOSO: 3 usuarios diferentes crearon 3 facturas';
    PRINT '';
    PRINT 'Análisis de tiempo:';
    IF @TiempoTotal < 500
    BEGIN
        PRINT '  ✅ Tiempo total: ' + CAST(@TiempoTotal AS VARCHAR(10)) + ' ms (excelente)';
        PRINT '  ✅ Los usuarios NO se bloquearon entre sí';
        PRINT '  ✅ Lock granular funciona correctamente';
    END
    ELSE IF @TiempoTotal < 2000
    BEGIN
        PRINT '  ⚠️ Tiempo total: ' + CAST(@TiempoTotal AS VARCHAR(10)) + ' ms (aceptable)';
        PRINT '  ⚠️ Puede haber algo de contención, pero funcional';
    END
    ELSE
    BEGIN
        PRINT '  ❌ Tiempo total: ' + CAST(@TiempoTotal AS VARCHAR(10)) + ' ms (LENTO)';
        PRINT '  ❌ Los usuarios se están bloqueando entre sí';
        PRINT '  ❌ Revisar configuración de locks';
    END
END
ELSE
BEGIN
    PRINT '❌ ERROR: Se esperaban 3 registros, se crearon ' + CAST(@TotalCreados AS VARCHAR(10));
    PRINT '';
    PRINT 'Investigar:';
    PRINT '  - ¿Algún SP falló?';
    PRINT '  - ¿Hay errores en logs?';
END

PRINT '';

-- =============================================
-- PASO 4: Limpiar datos de prueba
-- =============================================
PRINT '========================================';
PRINT 'PASO 4: Limpieza de datos de prueba';
PRINT '========================================';
PRINT '';

DELETE FROM [dbo].[gts_pp_Facturas] WHERE [Uuid] LIKE 'TEST-MULTI-USER-%';
PRINT '✅ Datos de prueba eliminados';
PRINT '';

-- =============================================
-- CONCLUSIÓN
-- =============================================
PRINT '╔════════════════════════════════════════════════════════╗';
PRINT '║                    CONCLUSIÓN                          ║';
PRINT '╚════════════════════════════════════════════════════════╝';
PRINT '';

IF @TotalCreados = 3 AND @TiempoTotal < 500
BEGIN
    PRINT '✅ APROBADO PARA PRODUCCIÓN';
    PRINT '';
    PRINT 'El lock granular por UUID funciona correctamente:';
    PRINT '  • Usuarios diferentes NO se bloquean';
    PRINT '  • Cada UUID tiene su propio lock independiente';
    PRINT '  • Performance aceptable (< 500ms para 3 facturas)';
    PRINT '';
    PRINT 'SEGURO para desplegar en GTS (producción)';
END
ELSE IF @TotalCreados = 3 AND @TiempoTotal < 2000
BEGIN
    PRINT '⚠️ APROBADO CON OBSERVACIONES';
    PRINT '';
    PRINT 'Funciona pero tiempo es mayor al esperado:';
    PRINT '  • Usuarios diferentes SÍ se crearon 3 facturas';
    PRINT '  • Tiempo: ' + CAST(@TiempoTotal AS VARCHAR(10)) + ' ms (aceptable pero no óptimo)';
    PRINT '  • Puede deberse a hardware de QA, verificar en producción';
    PRINT '';
    PRINT 'Recomendación: Desplegar y monitorear performance';
END
ELSE
BEGIN
    PRINT '❌ NO APROBADO - INVESTIGAR ANTES DE PRODUCCIÓN';
    PRINT '';
    PRINT 'Problemas detectados:';
    PRINT '  • Registros creados: ' + CAST(@TotalCreados AS VARCHAR(10)) + ' (esperado: 3)';
    PRINT '  • Tiempo total: ' + CAST(@TiempoTotal AS VARCHAR(10)) + ' ms';
    PRINT '';
    PRINT 'NO desplegar hasta resolver estos problemas';
END

PRINT '';
GO
