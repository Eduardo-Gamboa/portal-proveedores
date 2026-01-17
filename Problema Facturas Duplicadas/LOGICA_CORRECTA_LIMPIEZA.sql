-- =============================================
-- LÓGICA CORRECTA DE LIMPIEZA DE DUPLICADOS
-- =============================================
-- Base de datos: GTS (PRODUCCIÓN)
-- Fecha: 2025-10-30
--
-- PROBLEMA IDENTIFICADO:
-- La lógica de "mantener MIN(Id)" es INCORRECTA cuando
-- algún duplicado tiene DocumentoIdSAP (llegó a SAP).
--
-- EJEMPLO DEL PROBLEMA:
-- Id=815 (sin SAP)     → Mi lógica: MANTENER ❌ INCORRECTO
-- Id=816 (sin SAP)     → Mi lógica: ELIMINAR ✅
-- Id=817 (con SAP)     → Mi lógica: ELIMINAR ❌ INCORRECTO!
--
-- LÓGICA CORRECTA:
-- 1. Si hay UN registro con DocumentoIdSAP → MANTENER ese
-- 2. Si hay MÚLTIPLES con DocumentoIdSAP → ERROR, requiere análisis manual
-- 3. Si NINGUNO tiene DocumentoIdSAP → MANTENER MIN(Id)
-- =============================================

USE [GTS]
GO

PRINT '========================================';
PRINT 'LÓGICA CORRECTA DE LIMPIEZA';
PRINT '========================================';
PRINT '';
GO

-- =============================================
-- QUERY 1: IDENTIFICAR QUÉ REGISTRO MANTENER
-- =============================================
PRINT '----------------------------------------';
PRINT 'QUERY 1: Identificar registros a MANTENER';
PRINT '----------------------------------------';
PRINT '';
GO

WITH RegistrosAMantener AS (
    SELECT
        Uuid,
        -- Contar cuántos tienen DocumentoIdSAP
        COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 END) as CantidadConSAP,
        COUNT(*) as TotalRegistros,
        -- Determinar cuál mantener
        CASE
            -- Caso 1: UN solo registro con DocumentoIdSAP → Mantener ese
            WHEN COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 END) = 1
            THEN MAX(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN Id END)

            -- Caso 2: MÚLTIPLES con DocumentoIdSAP → NULL (requiere análisis manual)
            WHEN COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 END) > 1
            THEN NULL

            -- Caso 3: NINGUNO con DocumentoIdSAP → Mantener MIN(Id)
            ELSE MIN(Id)
        END as IdAMantener,

        -- Clasificar
        CASE
            WHEN COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 END) = 1
            THEN 'CASO-A: Un registro con SAP'
            WHEN COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 END) > 1
            THEN 'CASO-B: CRÍTICO - Múltiples con SAP'
            ELSE 'CASO-C: Ninguno con SAP'
        END as TipoCaso
    FROM gts_pp_Facturas
    WHERE Uuid IN (
        SELECT Uuid
        FROM gts_pp_Facturas
        GROUP BY Uuid
        HAVING COUNT(*) > 1
    )
    GROUP BY Uuid
)
SELECT
    TipoCaso,
    COUNT(*) as CantidadUUIDs,
    SUM(TotalRegistros) as TotalRegistros,
    SUM(CASE WHEN IdAMantener IS NOT NULL THEN 1 ELSE 0 END) as LimpiezaAutomatica,
    SUM(CASE WHEN IdAMantener IS NULL THEN 1 ELSE 0 END) as RequiereAnalisisManual
FROM RegistrosAMantener
GROUP BY TipoCaso
ORDER BY TipoCaso;
GO

PRINT '';
PRINT 'Interpretación:';
PRINT '- CASO-A: Un registro llegó a SAP → Mantener ese, eliminar los demás';
PRINT '- CASO-B: CRÍTICO - Múltiples llegaron a SAP → Requiere análisis manual';
PRINT '- CASO-C: Ninguno llegó a SAP → Mantener el primero (MIN Id), eliminar los demás';
PRINT '';
GO

-- =============================================
-- QUERY 2: DETALLE DE CASOS CRÍTICOS (CASO-B)
-- =============================================
PRINT '----------------------------------------';
PRINT 'QUERY 2: CASOS CRÍTICOS - Múltiples con SAP';
PRINT '----------------------------------------';
PRINT '';
GO

WITH RegistrosConSAP AS (
    SELECT
        Uuid,
        COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 END) as CantidadConSAP,
        COUNT(DISTINCT DocumentoIdSAP) as DocsDistintosEnSAP
    FROM gts_pp_Facturas
    WHERE Uuid IN (
        SELECT Uuid
        FROM gts_pp_Facturas
        GROUP BY Uuid
        HAVING COUNT(*) > 1
    )
    GROUP BY Uuid
    HAVING COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 END) > 1
)
SELECT
    r.Uuid,
    r.CantidadConSAP,
    r.DocsDistintosEnSAP,
    CASE
        WHEN r.DocsDistintosEnSAP = 1
        THEN '⚠️ Mismo DocumentoIdSAP (posible error de envío)'
        ELSE '🔴 CRÍTICO: Diferentes DocumentoIdSAP (se enviaron múltiples veces)'
    END as TipoProblema
FROM RegistrosConSAP r
ORDER BY r.CantidadConSAP DESC, r.Uuid;
GO

PRINT '';
PRINT 'Estos casos requieren análisis manual antes de limpieza.';
PRINT '';
GO

-- =============================================
-- QUERY 3: VISTA PREVIA DE LIMPIEZA AUTOMÁTICA
-- =============================================
PRINT '----------------------------------------';
PRINT 'QUERY 3: Vista previa de limpieza automática';
PRINT '----------------------------------------';
PRINT '';
GO

WITH RegistrosAMantener AS (
    SELECT
        Uuid,
        CASE
            WHEN COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 END) = 1
            THEN MAX(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN Id END)
            WHEN COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 END) = 0
            THEN MIN(Id)
            ELSE NULL
        END as IdAMantener
    FROM gts_pp_Facturas
    WHERE Uuid IN (
        SELECT Uuid
        FROM gts_pp_Facturas
        GROUP BY Uuid
        HAVING COUNT(*) > 1
    )
    GROUP BY Uuid
)
SELECT
    'MANTENER' as Accion,
    COUNT(*) as CantidadRegistros
FROM gts_pp_Facturas f
INNER JOIN RegistrosAMantener r ON f.Uuid = r.Uuid AND f.Id = r.IdAMantener
WHERE r.IdAMantener IS NOT NULL

UNION ALL

SELECT
    'ELIMINAR' as Accion,
    COUNT(*) as CantidadRegistros
FROM gts_pp_Facturas f
INNER JOIN RegistrosAMantener r ON f.Uuid = r.Uuid
WHERE r.IdAMantener IS NOT NULL
  AND f.Id <> r.IdAMantener

UNION ALL

SELECT
    'REQUIERE_ANALISIS_MANUAL' as Accion,
    COUNT(*) as CantidadRegistros
FROM gts_pp_Facturas f
INNER JOIN RegistrosAMantener r ON f.Uuid = r.Uuid
WHERE r.IdAMantener IS NULL;
GO

PRINT '';
GO

-- =============================================
-- QUERY 4: EJEMPLO DETALLADO (Casos A, B, C)
-- =============================================
PRINT '----------------------------------------';
PRINT 'QUERY 4: Ejemplos detallados de cada caso';
PRINT '----------------------------------------';
PRINT '';
GO

-- Encontrar 1 ejemplo de cada tipo
DECLARE @EjemploCasoA NVARCHAR(50);
DECLARE @EjemploCasoB NVARCHAR(50);
DECLARE @EjemploCasoC NVARCHAR(50);

-- Caso A: Un registro con SAP
SELECT TOP 1 @EjemploCasoA = Uuid
FROM gts_pp_Facturas
WHERE Uuid IN (SELECT Uuid FROM gts_pp_Facturas GROUP BY Uuid HAVING COUNT(*) > 1)
GROUP BY Uuid
HAVING COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 END) = 1;

-- Caso B: Múltiples con SAP
SELECT TOP 1 @EjemploCasoB = Uuid
FROM gts_pp_Facturas
WHERE Uuid IN (SELECT Uuid FROM gts_pp_Facturas GROUP BY Uuid HAVING COUNT(*) > 1)
GROUP BY Uuid
HAVING COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 END) > 1;

-- Caso C: Ninguno con SAP
SELECT TOP 1 @EjemploCasoC = Uuid
FROM gts_pp_Facturas
WHERE Uuid IN (SELECT Uuid FROM gts_pp_Facturas GROUP BY Uuid HAVING COUNT(*) > 1)
GROUP BY Uuid
HAVING COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 END) = 0;

-- Mostrar ejemplos
PRINT '=== EJEMPLO CASO-A: Un registro con SAP ===';
PRINT 'UUID: ' + ISNULL(@EjemploCasoA, 'No encontrado');
PRINT '';

IF @EjemploCasoA IS NOT NULL
BEGIN
    WITH RegistroAMantener AS (
        SELECT
            CASE
                WHEN COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 END) = 1
                THEN MAX(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN Id END)
                ELSE MIN(Id)
            END as IdAMantener
        FROM gts_pp_Facturas
        WHERE Uuid = @EjemploCasoA
    )
    SELECT
        f.Id,
        f.DocumentoIdSAP,
        f.FechaCompracion,
        CASE
            WHEN f.Id = r.IdAMantener THEN '✅ MANTENER (tiene DocumentoIdSAP)'
            ELSE '❌ ELIMINAR (intento fallido)'
        END as Accion
    FROM gts_pp_Facturas f
    CROSS JOIN RegistroAMantener r
    WHERE f.Uuid = @EjemploCasoA
    ORDER BY f.FechaCompracion, f.Id;
END
GO

PRINT '';
PRINT '=== EJEMPLO CASO-B: CRÍTICO - Múltiples con SAP ===';
PRINT '';
-- (similar para Caso B)

PRINT '';
PRINT '=== EJEMPLO CASO-C: Ninguno con SAP ===';
PRINT '';
-- (similar para Caso C)

GO

-- =============================================
-- QUERY 5: SCRIPT DE LIMPIEZA CORRECTA
-- =============================================
PRINT '----------------------------------------';
PRINT 'QUERY 5: Script de limpieza con lógica correcta';
PRINT '----------------------------------------';
PRINT '';
PRINT '-- ESTE ES EL DELETE CORRECTO:';
PRINT '';
PRINT 'WITH RegistrosAMantener AS (';
PRINT '    SELECT';
PRINT '        Uuid,';
PRINT '        CASE';
PRINT '            WHEN COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '''' THEN 1 END) = 1';
PRINT '            THEN MAX(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '''' THEN Id END)';
PRINT '            WHEN COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '''' THEN 1 END) = 0';
PRINT '            THEN MIN(Id)';
PRINT '            ELSE NULL  -- Requiere análisis manual';
PRINT '        END as IdAMantener';
PRINT '    FROM gts_pp_Facturas';
PRINT '    WHERE Uuid IN (SELECT Uuid FROM gts_pp_Facturas GROUP BY Uuid HAVING COUNT(*) > 1)';
PRINT '    GROUP BY Uuid';
PRINT ')';
PRINT 'DELETE f';
PRINT 'FROM gts_pp_Facturas f';
PRINT 'INNER JOIN RegistrosAMantener r ON f.Uuid = r.Uuid';
PRINT 'WHERE r.IdAMantener IS NOT NULL  -- Solo limpieza automática';
PRINT '  AND f.Id <> r.IdAMantener;     -- Eliminar todos excepto el que se debe mantener';
PRINT '';
GO

-- =============================================
-- RESUMEN FINAL
-- =============================================
PRINT '========================================';
PRINT 'RESUMEN - LÓGICA CORRECTA';
PRINT '========================================';
PRINT '';
PRINT 'REGLAS DE LIMPIEZA:';
PRINT '';
PRINT '1. Si UN registro tiene DocumentoIdSAP:';
PRINT '   → MANTENER: El que tiene DocumentoIdSAP';
PRINT '   → ELIMINAR: Todos los demás (intentos fallidos)';
PRINT '';
PRINT '2. Si MÚLTIPLES tienen DocumentoIdSAP:';
PRINT '   → REQUIERE ANÁLISIS MANUAL';
PRINT '   → NO ELIMINAR AUTOMÁTICAMENTE';
PRINT '';
PRINT '3. Si NINGUNO tiene DocumentoIdSAP:';
PRINT '   → MANTENER: MIN(Id) - el primer registro';
PRINT '   → ELIMINAR: Todos los demás';
PRINT '';
PRINT 'VENTAJA DE ESTA LÓGICA:';
PRINT '✅ Preserva el registro que llegó exitosamente a SAP';
PRINT '✅ Elimina solo los intentos fallidos';
PRINT '✅ Detecta casos críticos que requieren análisis manual';
PRINT '';
PRINT '========================================';
GO
