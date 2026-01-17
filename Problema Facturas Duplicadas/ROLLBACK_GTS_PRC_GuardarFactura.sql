-- =============================================
-- ROLLBACK: GTS_PRC_GuardarFactura
-- =============================================
-- Base de datos: GTS (PRODUCCIÓN)
-- Fecha: 2025-10-29
-- Objetivo: Restaurar versión anterior del SP en caso de problemas
--
-- ⚠️ IMPORTANTE: Solo ejecutar si hay problemas en producción
-- =============================================

USE [GTS]
GO

PRINT '========================================';
PRINT '⚠️ ROLLBACK: GTS_PRC_GuardarFactura';
PRINT '========================================';
PRINT '';
GO

-- =============================================
-- PASO 1: Verificar que existe backup
-- =============================================
PRINT 'Verificando existencia de backup...';
GO

IF NOT EXISTS (SELECT * FROM [dbo].[GTS_PRC_GuardarFactura_BACKUP])
BEGIN
    PRINT '❌ ERROR: No existe backup del stored procedure';
    PRINT '   No se puede hacer rollback';
    RAISERROR('No existe backup para restaurar', 16, 1);
    RETURN;
END
GO

-- =============================================
-- PASO 2: Mostrar backups disponibles
-- =============================================
PRINT '';
PRINT 'Backups disponibles:';
PRINT '--------------------';

SELECT
    BackupId,
    BackupDate,
    Comentario,
    LEFT(SPDefinition, 100) + '...' AS Preview
FROM [dbo].[GTS_PRC_GuardarFactura_BACKUP]
ORDER BY BackupDate DESC;
GO

-- =============================================
-- PASO 3: Restaurar última versión del backup
-- =============================================
PRINT '';
PRINT 'Restaurando última versión del backup...';
GO

DECLARE @SPDefinition NVARCHAR(MAX);
DECLARE @BackupDate DATETIME;

-- Obtener el backup más reciente
SELECT TOP 1
    @SPDefinition = SPDefinition,
    @BackupDate = BackupDate
FROM [dbo].[GTS_PRC_GuardarFactura_BACKUP]
ORDER BY BackupDate DESC;

-- Verificar que se obtuvo el backup
IF @SPDefinition IS NULL
BEGIN
    PRINT '❌ ERROR: No se pudo obtener definición del backup';
    RAISERROR('No se pudo obtener definición del backup', 16, 1);
    RETURN;
END

PRINT '✅ Backup encontrado del: ' + CONVERT(VARCHAR(20), @BackupDate, 120);

-- Ejecutar la definición del SP
EXEC sp_executesql @SPDefinition;
GO

PRINT '✅ Stored Procedure restaurado exitosamente';
PRINT '';
GO

-- =============================================
-- PASO 4: Verificar restauración
-- =============================================
PRINT '========================================';
PRINT 'Verificando restauración...';
PRINT '========================================';
GO

SELECT
    OBJECT_NAME(object_id) AS ProcedureName,
    create_date AS FechaCreacion,
    modify_date AS FechaModificacion,
    CASE
        WHEN modify_date > DATEADD(MINUTE, -5, GETDATE())
        THEN '✅ Modificado recientemente (rollback aplicado)'
        ELSE '⚠️ No se modificó recientemente'
    END AS Estado
FROM sys.procedures
WHERE name = 'GTS_PRC_GuardarFactura';
GO

PRINT '';
PRINT '========================================';
PRINT '✅ ROLLBACK COMPLETADO';
PRINT '========================================';
PRINT '';
PRINT 'El stored procedure ha sido restaurado a su versión anterior.';
PRINT 'Versión restaurada del: ' + CONVERT(VARCHAR(20), (SELECT TOP 1 BackupDate FROM [dbo].[GTS_PRC_GuardarFactura_BACKUP] ORDER BY BackupDate DESC), 120);
PRINT '';
PRINT 'Próximos pasos:';
PRINT '1. Investigar la causa del problema';
PRINT '2. Validar funcionamiento con la versión antigua';
PRINT '3. Reportar incidencia al equipo de desarrollo';
PRINT '';
GO

-- =============================================
-- OPCIONAL: Mostrar comparación antes/después
-- =============================================
PRINT '========================================';
PRINT 'Comparación de versiones (opcional)';
PRINT '========================================';
PRINT '';
PRINT 'Versión ACTUAL (después del rollback):';
SELECT
    'VERSIÓN ACTUAL' AS Tipo,
    LEN(OBJECT_DEFINITION(OBJECT_ID('[dbo].[GTS_PRC_GuardarFactura]'))) AS Tamaño_Caracteres
UNION ALL
SELECT
    'VERSIÓN BACKUP',
    LEN((SELECT TOP 1 SPDefinition FROM [dbo].[GTS_PRC_GuardarFactura_BACKUP] ORDER BY BackupDate DESC))
;
GO

PRINT '';
PRINT '⚠️ NOTA: Si el tamaño es diferente, verifica que se restauró correctamente';
PRINT '';
GO
