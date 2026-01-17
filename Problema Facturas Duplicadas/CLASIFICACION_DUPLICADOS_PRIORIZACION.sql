-- =============================================
-- CLASIFICACIÓN Y PRIORIZACIÓN DE DUPLICADOS
-- =============================================
-- Base de datos: GTS (PRODUCCIÓN)
-- Fecha: 2025-10-30
-- Objetivo: Clasificar los 437 UUIDs con duplicados por riesgo y complejidad
--
-- ESTRATEGIA DE LIMPIEZA:
-- 1. PRIORIDAD ALTA - BAJA COMPLEJIDAD (Empezar aquí)
--    → Duplicados sin DocumentoIdSAP, mismo timestamp (doble-click)
--
-- 2. PRIORIDAD MEDIA - MEDIA COMPLEJIDAD
--    → Duplicados sin DocumentoIdSAP, diferentes timestamps (reintentos)
--
-- 3. PRIORIDAD BAJA - ALTA COMPLEJIDAD (Dejar al final)
--    → Duplicados con DocumentoIdSAP (requieren limpieza SAP primero)
-- =============================================

USE [GTS]
GO

PRINT '========================================';
PRINT 'CLASIFICACIÓN DE DUPLICADOS';
PRINT 'Total UUIDs con duplicados: 437';
PRINT 'Total registros a eliminar: 1,470';
PRINT '========================================';
PRINT '';
GO

-- =============================================
-- QUERY 1: CLASIFICACIÓN POR RIESGO Y COMPLEJIDAD
-- =============================================
PRINT '----------------------------------------';
PRINT 'CLASIFICACIÓN GENERAL';
PRINT '----------------------------------------';
GO

WITH DuplicadosBase AS (
    SELECT
        f.Uuid,
        f.Id,
        f.DocumentoIdSAP,
        f.FechaCompracion,
        -- Calcular timestamps
        MIN(f.FechaCompracion) OVER (PARTITION BY f.Uuid) as PrimeraFecha,
        MAX(f.FechaCompracion) OVER (PARTITION BY f.Uuid) as UltimaFecha,
        COUNT(*) OVER (PARTITION BY f.Uuid) as TotalDuplicados
    FROM gts_pp_Facturas f
    WHERE f.Uuid IN (
        SELECT Uuid
        FROM gts_pp_Facturas
        GROUP BY Uuid
        HAVING COUNT(*) > 1
    )
),
Clasificacion AS (
    SELECT
        Uuid,
        TotalDuplicados,
        -- Contar cuántos tienen DocumentoIdSAP
        SUM(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 ELSE 0 END) as ConDocumentoSAP,
        -- Calcular diferencia temporal
        DATEDIFF(SECOND, PrimeraFecha, UltimaFecha) as DiferenciaSegundos,
        DATEDIFF(MILLISECOND, PrimeraFecha, UltimaFecha) as DiferenciaMilisegundos,
        PrimeraFecha,
        UltimaFecha,
        -- Clasificar por patrón temporal
        CASE
            WHEN DATEDIFF(MILLISECOND, PrimeraFecha, UltimaFecha) = 0 THEN 'MISMO_MILISEGUNDO'
            WHEN DATEDIFF(SECOND, PrimeraFecha, UltimaFecha) < 60 THEN 'MENOS_1_MINUTO'
            WHEN DATEDIFF(SECOND, PrimeraFecha, UltimaFecha) < 3600 THEN 'MENOS_1_HORA'
            WHEN DATEDIFF(SECOND, PrimeraFecha, UltimaFecha) < 86400 THEN 'MENOS_1_DIA'
            ELSE 'MAS_1_DIA'
        END as PatronTemporal,
        -- Clasificar por presencia de DocumentoIdSAP
        CASE
            WHEN SUM(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 ELSE 0 END) = 0
            THEN 'SIN_SAP'
            WHEN SUM(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 ELSE 0 END) = COUNT(*)
            THEN 'TODOS_EN_SAP'
            ELSE 'PARCIAL_SAP'
        END as EstadoSAP
    FROM DuplicadosBase
    GROUP BY
        Uuid,
        TotalDuplicados,
        PrimeraFecha,
        UltimaFecha
)
SELECT
    -- Asignar categoría de limpieza
    CASE
        -- CATEGORÍA 1: SIMPLE (Empezar aquí)
        WHEN EstadoSAP = 'SIN_SAP' AND PatronTemporal = 'MISMO_MILISEGUNDO'
        THEN '1-SIMPLE-DOBLE_CLICK'

        -- CATEGORÍA 2: FÁCIL
        WHEN EstadoSAP = 'SIN_SAP' AND PatronTemporal IN ('MENOS_1_MINUTO', 'MENOS_1_HORA')
        THEN '2-FACIL-REINTENTOS'

        -- CATEGORÍA 3: NORMAL
        WHEN EstadoSAP = 'SIN_SAP' AND PatronTemporal IN ('MENOS_1_DIA', 'MAS_1_DIA')
        THEN '3-NORMAL-LARGO_PLAZO'

        -- CATEGORÍA 4: COMPLEJA (Requiere análisis)
        WHEN EstadoSAP = 'PARCIAL_SAP'
        THEN '4-COMPLEJA-PARCIAL_SAP'

        -- CATEGORÍA 5: CRÍTICA (Requiere limpieza SAP primero)
        WHEN EstadoSAP = 'TODOS_EN_SAP'
        THEN '5-CRITICA-TODOS_EN_SAP'

        ELSE '6-DESCONOCIDA'
    END as CategoriaLimpieza,
    COUNT(*) as CantidadUUIDs,
    SUM(TotalDuplicados) as TotalRegistros,
    SUM(TotalDuplicados - 1) as RegistrosAEliminar,
    AVG(CAST(TotalDuplicados AS FLOAT)) as PromedioRegistrosPorUUID,
    MIN(TotalDuplicados) as MinRegistros,
    MAX(TotalDuplicados) as MaxRegistros
FROM Clasificacion
GROUP BY
    CASE
        WHEN EstadoSAP = 'SIN_SAP' AND PatronTemporal = 'MISMO_MILISEGUNDO'
        THEN '1-SIMPLE-DOBLE_CLICK'
        WHEN EstadoSAP = 'SIN_SAP' AND PatronTemporal IN ('MENOS_1_MINUTO', 'MENOS_1_HORA')
        THEN '2-FACIL-REINTENTOS'
        WHEN EstadoSAP = 'SIN_SAP' AND PatronTemporal IN ('MENOS_1_DIA', 'MAS_1_DIA')
        THEN '3-NORMAL-LARGO_PLAZO'
        WHEN EstadoSAP = 'PARCIAL_SAP'
        THEN '4-COMPLEJA-PARCIAL_SAP'
        WHEN EstadoSAP = 'TODOS_EN_SAP'
        THEN '5-CRITICA-TODOS_EN_SAP'
        ELSE '6-DESCONOCIDA'
    END
ORDER BY CategoriaLimpieza;
GO

-- =============================================
-- QUERY 2: DETALLE CATEGORÍA 1 - SIMPLE (DOBLE-CLICK)
-- =============================================
PRINT '';
PRINT '----------------------------------------';
PRINT 'CATEGORÍA 1: SIMPLE - DOBLE CLICK';
PRINT 'Prioridad: ALTA | Complejidad: BAJA';
PRINT 'Acción: Eliminar automáticamente';
PRINT '----------------------------------------';
GO

WITH DuplicadosBase AS (
    SELECT
        f.Uuid,
        f.Id,
        f.DocumentoIdSAP,
        f.FechaCompracion,
        MIN(f.FechaCompracion) OVER (PARTITION BY f.Uuid) as PrimeraFecha,
        MAX(f.FechaCompracion) OVER (PARTITION BY f.Uuid) as UltimaFecha,
        COUNT(*) OVER (PARTITION BY f.Uuid) as TotalDuplicados,
        ROW_NUMBER() OVER (PARTITION BY f.Uuid ORDER BY f.Id ASC) as RowNum
    FROM gts_pp_Facturas f
    WHERE f.Uuid IN (
        SELECT Uuid
        FROM gts_pp_Facturas
        GROUP BY Uuid
        HAVING COUNT(*) > 1
    )
),
SimpleDoubleClick AS (
    SELECT
        Uuid,
        TotalDuplicados,
        PrimeraFecha,
        UltimaFecha,
        DATEDIFF(MILLISECOND, PrimeraFecha, UltimaFecha) as DiferenciaMilisegundos,
        SUM(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 ELSE 0 END) as ConDocumentoSAP
    FROM DuplicadosBase
    GROUP BY Uuid, TotalDuplicados, PrimeraFecha, UltimaFecha
    HAVING
        -- Sin DocumentoIdSAP
        SUM(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 ELSE 0 END) = 0
        -- Mismo milisegundo
        AND DATEDIFF(MILLISECOND, PrimeraFecha, UltimaFecha) = 0
)
SELECT
    COUNT(*) as TotalUUIDs,
    SUM(TotalDuplicados) as TotalRegistros,
    SUM(TotalDuplicados - 1) as RegistrosAEliminar,
    AVG(CAST(TotalDuplicados AS FLOAT)) as PromedioRegistrosPorUUID,
    MIN(TotalDuplicados) as MinRegistros,
    MAX(TotalDuplicados) as MaxRegistros
FROM SimpleDoubleClick;
GO

-- Listado de UUIDs Categoría 1
SELECT TOP 20
    Uuid,
    TotalDuplicados,
    PrimeraFecha,
    'Todos al mismo milisegundo' as Patron,
    'Eliminar ' + CAST(TotalDuplicados - 1 AS VARCHAR(10)) + ' registros' as Accion
FROM (
    SELECT
        f.Uuid,
        COUNT(*) as TotalDuplicados,
        MIN(f.FechaCompracion) as PrimeraFecha,
        MAX(f.FechaCompracion) as UltimaFecha
    FROM gts_pp_Facturas f
    WHERE f.Uuid IN (
        SELECT Uuid
        FROM gts_pp_Facturas
        GROUP BY Uuid
        HAVING COUNT(*) > 1
    )
    GROUP BY f.Uuid
    HAVING
        SUM(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 ELSE 0 END) = 0
        AND DATEDIFF(MILLISECOND, MIN(f.FechaCompracion), MAX(f.FechaCompracion)) = 0
) t
ORDER BY TotalDuplicados DESC;
GO

-- =============================================
-- QUERY 3: DETALLE CATEGORÍA 5 - CRÍTICA (TODOS EN SAP)
-- =============================================
PRINT '';
PRINT '----------------------------------------';
PRINT 'CATEGORÍA 5: CRÍTICA - TODOS EN SAP';
PRINT 'Prioridad: BAJA | Complejidad: ALTA';
PRINT 'Acción: Requiere limpieza SAP primero';
PRINT '----------------------------------------';
GO

WITH DuplicadosConSAP AS (
    SELECT
        f.Uuid,
        COUNT(*) as TotalDuplicados,
        COUNT(DISTINCT f.DocumentoIdSAP) as DocsDistintos,
        STRING_AGG(CAST(f.DocumentoIdSAP AS VARCHAR(50)), ', ') as ListaDocsSAP,
        MIN(f.FechaCompracion) as PrimeraFecha,
        MAX(f.FechaCompracion) as UltimaFecha
    FROM gts_pp_Facturas f
    WHERE f.Uuid IN (
        SELECT Uuid
        FROM gts_pp_Facturas
        GROUP BY Uuid
        HAVING COUNT(*) > 1
    )
    GROUP BY f.Uuid
    HAVING
        -- Todos tienen DocumentoIdSAP
        SUM(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 ELSE 0 END) = COUNT(*)
)
SELECT
    COUNT(*) as TotalUUIDs,
    SUM(TotalDuplicados) as TotalRegistros,
    SUM(DocsDistintos - 1) as DocsASAPEliminar,
    AVG(CAST(DocsDistintos AS FLOAT)) as PromedioDocsPorUUID
FROM DuplicadosConSAP;
GO

-- Listado TOP 20 casos críticos con docs en SAP
SELECT TOP 20
    Uuid,
    TotalDuplicados,
    DocsDistintos as DocumentosDistintosEnSAP,
    ListaDocsSAP,
    PrimeraFecha,
    DATEDIFF(SECOND, PrimeraFecha, UltimaFecha) as DiferenciaSegundos,
    'Limpieza manual SAP requerida' as Accion
FROM (
    SELECT
        f.Uuid,
        COUNT(*) as TotalDuplicados,
        COUNT(DISTINCT f.DocumentoIdSAP) as DocsDistintos,
        STRING_AGG(CAST(f.DocumentoIdSAP AS VARCHAR(50)), ', ') as ListaDocsSAP,
        MIN(f.FechaCompracion) as PrimeraFecha,
        MAX(f.FechaCompracion) as UltimaFecha
    FROM gts_pp_Facturas f
    WHERE f.Uuid IN (
        SELECT Uuid
        FROM gts_pp_Facturas
        GROUP BY Uuid
        HAVING COUNT(*) > 1
    )
    GROUP BY f.Uuid
    HAVING
        SUM(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 ELSE 0 END) = COUNT(*)
) t
ORDER BY DocsDistintos DESC, TotalDuplicados DESC;
GO

-- =============================================
-- QUERY 4: MATRIZ DE DECISIÓN
-- =============================================
PRINT '';
PRINT '----------------------------------------';
PRINT 'MATRIZ DE DECISIÓN DE LIMPIEZA';
PRINT '----------------------------------------';
GO

WITH Clasificacion AS (
    SELECT
        f.Uuid,
        COUNT(*) as TotalDuplicados,
        SUM(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 ELSE 0 END) as ConDocumentoSAP,
        COUNT(DISTINCT DocumentoIdSAP) as DocsDistintos,
        DATEDIFF(SECOND, MIN(FechaCompracion), MAX(FechaCompracion)) as DiferenciaSegundos,
        MIN(FechaCompracion) as PrimeraFecha
    FROM gts_pp_Facturas f
    WHERE f.Uuid IN (
        SELECT Uuid
        FROM gts_pp_Facturas
        GROUP BY Uuid
        HAVING COUNT(*) > 1
    )
    GROUP BY f.Uuid
)
SELECT
    CASE
        WHEN ConDocumentoSAP = 0 AND DiferenciaSegundos = 0
        THEN '1-SIMPLE'
        WHEN ConDocumentoSAP = 0 AND DiferenciaSegundos < 60
        THEN '2-FACIL'
        WHEN ConDocumentoSAP = 0
        THEN '3-NORMAL'
        WHEN ConDocumentoSAP > 0 AND ConDocumentoSAP < TotalDuplicados
        THEN '4-COMPLEJA'
        WHEN ConDocumentoSAP = TotalDuplicados
        THEN '5-CRITICA'
        ELSE '6-DESCONOCIDA'
    END as Categoria,
    COUNT(*) as CantidadUUIDs,
    SUM(TotalDuplicados - 1) as RegistrosAEliminar,
    CASE
        WHEN ConDocumentoSAP = 0 AND DiferenciaSegundos = 0
        THEN 'DELETE automático | 5 minutos'
        WHEN ConDocumentoSAP = 0 AND DiferenciaSegundos < 60
        THEN 'DELETE automático | 10 minutos'
        WHEN ConDocumentoSAP = 0
        THEN 'DELETE automático | 15 minutos'
        WHEN ConDocumentoSAP > 0 AND ConDocumentoSAP < TotalDuplicados
        THEN 'Análisis manual requerido | 2 horas'
        WHEN ConDocumentoSAP = TotalDuplicados
        THEN 'Limpieza SAP + BD | 4-8 horas'
        ELSE 'Análisis detallado'
    END as PlanAccion
FROM Clasificacion
GROUP BY
    CASE
        WHEN ConDocumentoSAP = 0 AND DiferenciaSegundos = 0 THEN '1-SIMPLE'
        WHEN ConDocumentoSAP = 0 AND DiferenciaSegundos < 60 THEN '2-FACIL'
        WHEN ConDocumentoSAP = 0 THEN '3-NORMAL'
        WHEN ConDocumentoSAP > 0 AND ConDocumentoSAP < TotalDuplicados THEN '4-COMPLEJA'
        WHEN ConDocumentoSAP = TotalDuplicados THEN '5-CRITICA'
        ELSE '6-DESCONOCIDA'
    END
ORDER BY Categoria;
GO

-- =============================================
-- QUERY 5: EXPORTAR CATEGORÍAS PARA EXCEL
-- =============================================
PRINT '';
PRINT '----------------------------------------';
PRINT 'DATOS PARA EXPORTAR A EXCEL';
PRINT '----------------------------------------';
GO

WITH DuplicadosDetalle AS (
    SELECT
        f.Uuid,
        COUNT(*) as TotalDuplicados,
        SUM(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 ELSE 0 END) as ConDocumentoSAP,
        COUNT(DISTINCT DocumentoIdSAP) as DocsDistintos,
        STRING_AGG(CAST(f.Id AS VARCHAR(20)), ', ') as ListaIds,
        STRING_AGG(CAST(DocumentoIdSAP AS VARCHAR(50)), ', ') as ListaDocsSAP,
        MIN(FechaCompracion) as PrimeraFecha,
        MAX(FechaCompracion) as UltimaFecha,
        DATEDIFF(SECOND, MIN(FechaCompracion), MAX(FechaCompracion)) as DiferenciaSegundos,
        DATEDIFF(MILLISECOND, MIN(FechaCompracion), MAX(FechaCompracion)) as DiferenciaMilisegundos,
        MIN(f.RutaXml) as RutaXml,
        MIN(f.JsonNoOrdenes) as JsonNoOrdenes
    FROM gts_pp_Facturas f
    WHERE f.Uuid IN (
        SELECT Uuid FROM gts_pp_Facturas
        GROUP BY Uuid HAVING COUNT(*) > 1
    )
    GROUP BY f.Uuid
)
SELECT
    -- Categorización
    CASE
        WHEN ConDocumentoSAP = 0 AND DiferenciaMilisegundos = 0
        THEN '1-SIMPLE-DOBLE_CLICK'
        WHEN ConDocumentoSAP = 0 AND DiferenciaSegundos < 60
        THEN '2-FACIL-REINTENTOS'
        WHEN ConDocumentoSAP = 0
        THEN '3-NORMAL-LARGO_PLAZO'
        WHEN ConDocumentoSAP > 0 AND ConDocumentoSAP < TotalDuplicados
        THEN '4-COMPLEJA-PARCIAL_SAP'
        WHEN ConDocumentoSAP = TotalDuplicados
        THEN '5-CRITICA-TODOS_EN_SAP'
        ELSE '6-DESCONOCIDA'
    END as Categoria,
    Uuid,
    TotalDuplicados,
    ConDocumentoSAP,
    DocsDistintos,
    TotalDuplicados - 1 as RegistrosAEliminar,
    ListaIds,
    ListaDocsSAP,
    PrimeraFecha,
    UltimaFecha,
    DiferenciaSegundos,
    DiferenciaMilisegundos,
    RutaXml,
    JsonNoOrdenes,
    -- Acción recomendada
    CASE
        WHEN ConDocumentoSAP = 0
        THEN 'DELETE automático'
        WHEN ConDocumentoSAP > 0 AND ConDocumentoSAP < TotalDuplicados
        THEN 'Análisis manual'
        WHEN ConDocumentoSAP = TotalDuplicados
        THEN 'Limpieza SAP primero'
        ELSE 'Investigar'
    END as AccionRecomendada,
    -- Prioridad
    CASE
        WHEN ConDocumentoSAP = 0 AND DiferenciaMilisegundos = 0 THEN 1
        WHEN ConDocumentoSAP = 0 AND DiferenciaSegundos < 60 THEN 2
        WHEN ConDocumentoSAP = 0 THEN 3
        WHEN ConDocumentoSAP > 0 AND ConDocumentoSAP < TotalDuplicados THEN 4
        WHEN ConDocumentoSAP = TotalDuplicados THEN 5
        ELSE 6
    END as Prioridad
FROM DuplicadosDetalle
ORDER BY Prioridad ASC, TotalDuplicados DESC;
GO

PRINT '';
PRINT '========================================';
PRINT 'CLASIFICACIÓN COMPLETADA';
PRINT '========================================';
PRINT '';
PRINT 'PRÓXIMOS PASOS:';
PRINT '1. Ejecutar categorías en orden (1→2→3→4→5)';
PRINT '2. Categoría 1-3: Limpieza automática';
PRINT '3. Categoría 4: Análisis caso por caso';
PRINT '4. Categoría 5: Limpieza SAP + BD';
PRINT '';
GO
