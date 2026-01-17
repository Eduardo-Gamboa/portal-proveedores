-- =============================================
-- SCRIPTS DE UTILIDAD PARA EXPLORAR ESTRUCTURA DE BASE DE DATOS
-- Base de Datos: GTS
-- =============================================

USE [GTS]
GO

-- =============================================
-- 1. LISTAR TODOS LOS STORED PROCEDURES
-- =============================================
SELECT
    SCHEMA_NAME(schema_id) AS [Esquema],
    name AS [Nombre_SP],
    create_date AS [Fecha_Creacion],
    modify_date AS [Fecha_Modificacion],
    OBJECT_DEFINITION(object_id) AS [Definicion]
FROM sys.objects
WHERE type = 'P'
ORDER BY name;
GO

-- =============================================
-- 2. BUSCAR SP ESPECÍFICO (GTS_PRC_ObtenerRecepcionesFacturadas)
-- =============================================
SELECT
    SCHEMA_NAME(schema_id) AS [Esquema],
    name AS [Nombre_SP],
    create_date AS [Fecha_Creacion],
    modify_date AS [Fecha_Modificacion]
FROM sys.objects
WHERE type = 'P'
  AND name LIKE '%ObtenerRecepciones%'
ORDER BY name;
GO

-- =============================================
-- 3. VER DEFINICIÓN COMPLETA DEL SP
-- =============================================
SELECT OBJECT_DEFINITION(OBJECT_ID('dbo.GTS_PRC_ObtenerRecepcionesFacturadas')) AS [Definicion_SP];
GO

-- O usando sp_helptext
EXEC sp_helptext 'dbo.GTS_PRC_ObtenerRecepcionesFacturadas';
GO

-- =============================================
-- 4. LISTAR TODAS LAS TABLAS
-- =============================================
SELECT
    SCHEMA_NAME(schema_id) AS [Esquema],
    name AS [Nombre_Tabla],
    create_date AS [Fecha_Creacion],
    modify_date AS [Fecha_Modificacion]
FROM sys.tables
ORDER BY name;
GO

-- =============================================
-- 5. VER ESTRUCTURA DE TABLA gts_pp_Facturas
-- =============================================
SELECT
    c.name AS [Columna],
    t.name AS [Tipo_Dato],
    c.max_length AS [Longitud_Maxima],
    c.precision AS [Precision],
    c.scale AS [Escala],
    c.is_nullable AS [Permite_Null],
    c.is_identity AS [Es_Identity]
FROM sys.columns c
INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
WHERE c.object_id = OBJECT_ID('dbo.gts_pp_Facturas')
ORDER BY c.column_id;
GO

-- =============================================
-- 6. LISTAR TODOS LOS SPs QUE EMPIEZAN CON "GTS_PRC"
-- =============================================
SELECT
    name AS [Nombre_SP],
    create_date AS [Creado],
    modify_date AS [Modificado]
FROM sys.objects
WHERE type = 'P'
  AND name LIKE 'GTS_PRC%'
ORDER BY name;
GO

-- =============================================
-- 7. VER PARÁMETROS DE UN SP
-- =============================================
SELECT
    p.name AS [Parametro],
    TYPE_NAME(p.user_type_id) AS [Tipo],
    p.max_length AS [Longitud],
    p.is_output AS [Es_Output]
FROM sys.parameters p
WHERE p.object_id = OBJECT_ID('dbo.GTS_PRC_ObtenerRecepcionesFacturadas')
ORDER BY p.parameter_id;
GO

-- =============================================
-- 8. VERIFICAR PERMISOS DEL SP
-- =============================================
SELECT
    dp.state_desc AS [Estado],
    dp.permission_name AS [Permiso],
    USER_NAME(dp.grantee_principal_id) AS [Usuario_Grupo]
FROM sys.database_permissions dp
WHERE dp.major_id = OBJECT_ID('dbo.GTS_PRC_ObtenerRecepcionesFacturadas');
GO

-- =============================================
-- 9. TEST BÁSICO DEL SP (con orden ficticia)
-- =============================================
-- Probar con una orden que no existe (debería retornar 0 filas)
EXEC [dbo].[GTS_PRC_ObtenerRecepcionesFacturadas] @NoOrden = '9999999999';
GO

-- =============================================
-- 10. TEST CON ORDEN REAL (si tienes una)
-- =============================================
-- Primero, buscar una orden que tenga facturas
SELECT TOP 5
    f.Id,
    f.Uuid,
    f.DocumentoIdSAP,
    SUBSTRING(f.JsonNoOrdenes, 1, 200) AS [Preview_JSON]
FROM [dbo].[gts_pp_Facturas] f
WHERE f.DocumentoIdSAP IS NOT NULL
  AND f.DocumentoIdSAP != ''
  AND f.JsonNoOrdenes IS NOT NULL
ORDER BY f.Id DESC;
GO

-- Si identificaste una orden, prueba el SP:
-- EXEC [dbo].[GTS_PRC_ObtenerRecepcionesFacturadas] @NoOrden = '4500005455';
-- GO

-- =============================================
-- 11. REFRESCAR VISTA EN SSMS (INSTRUCCIONES)
-- =============================================
/*
PARA VER EL SP VISUALMENTE EN SQL SERVER MANAGEMENT STUDIO:

1. En el Object Explorer (panel izquierdo):
   - Expande tu servidor
   - Expande "Databases"
   - Expande "GTS"
   - Expande "Programmability"
   - Expande "Stored Procedures"

2. Si NO aparece el SP:
   - Click derecho en "Stored Procedures"
   - Selecciona "Refresh" o presiona F5

3. Busca el SP:
   - Debería aparecer como: dbo.GTS_PRC_ObtenerRecepcionesFacturadas

4. Para ver su código:
   - Click derecho en el SP
   - Selecciona "Modify" o "Script Stored Procedure as > CREATE To > New Query Editor Window"
*/

-- =============================================
-- 12. INFORMACIÓN COMPLETA DEL SP
-- =============================================
SELECT
    o.name AS [SP_Name],
    SCHEMA_NAME(o.schema_id) AS [Schema],
    o.type_desc AS [Type],
    o.create_date AS [Created],
    o.modify_date AS [Modified],
    OBJECTPROPERTY(o.object_id, 'ExecIsStartup') AS [ExecAtStartup],
    OBJECTPROPERTY(o.object_id, 'IsMSShipped') AS [IsSystemObject],
    OBJECT_DEFINITION(o.object_id) AS [Definition]
FROM sys.objects o
WHERE o.object_id = OBJECT_ID('dbo.GTS_PRC_ObtenerRecepcionesFacturadas');
GO

-- =============================================
-- 13. BUSCAR EN QUÉ BASE DE DATOS ESTÁ EL SP
-- =============================================
EXEC sp_MSforeachdb 'USE [?];
IF EXISTS (SELECT * FROM sys.objects WHERE type = ''P'' AND name = ''GTS_PRC_ObtenerRecepcionesFacturadas'')
BEGIN
    SELECT
        ''[?]'' AS [Database],
        name AS [SP_Name],
        create_date AS [Created],
        modify_date AS [Modified]
    FROM sys.objects
    WHERE type = ''P''
      AND name = ''GTS_PRC_ObtenerRecepcionesFacturadas''
END'
GO

-- =============================================
-- 14. SCRIPT PARA ELIMINAR EL SP (SI ES NECESARIO)
-- =============================================
/*
USE [GTS]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GTS_PRC_ObtenerRecepcionesFacturadas')
BEGIN
    DROP PROCEDURE [dbo].[GTS_PRC_ObtenerRecepcionesFacturadas]
    PRINT '✅ Stored Procedure eliminado correctamente'
END
ELSE
BEGIN
    PRINT '⚠️ El Stored Procedure no existe'
END
GO
*/
