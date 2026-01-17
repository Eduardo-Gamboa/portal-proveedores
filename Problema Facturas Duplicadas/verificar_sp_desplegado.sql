-- ============================================================================
-- VERIFICAR SI EL SP ESTÁ CORRECTAMENTE DESPLEGADO
-- ============================================================================

-- Query 1: Buscar el SP por nombre exacto
SELECT
    name AS StoredProcedure,
    OBJECT_ID(name) AS ObjectID,
    modify_date AS UltimaModificacion,
    create_date AS FechaCreacion
FROM sys.objects
WHERE name = 'GTS_PRC_CompararFacturaSAP'
    AND type = 'P';

-- Query 2: Ver el código completo del SP actual
SELECT OBJECT_DEFINITION(OBJECT_ID('GTS_PRC_CompararFacturaSAP')) AS CodigoActual;

-- Query 3: Buscar cualquier SP que contenga "Comparar" en el nombre
SELECT
    name,
    modify_date,
    create_date
FROM sys.objects
WHERE type = 'P'
    AND name LIKE '%Comparar%'
ORDER BY modify_date DESC;

-- Query 4: Ver si hay algún error en el SP
EXEC sp_helptext 'GTS_PRC_CompararFacturaSAP';
