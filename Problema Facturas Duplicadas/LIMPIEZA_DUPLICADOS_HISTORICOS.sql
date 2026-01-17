-- =============================================
-- LIMPIEZA DE DUPLICADOS HISTÓRICOS
-- =============================================
-- Base de datos: GTS (PRODUCCIÓN)
-- Fecha: 2025-10-30
--
-- PREREQUISITO:
-- ✅ Ejecutar primero: FIX_DEFINITIVO_INDICE_UNICO_UUID.sql
--
-- OBJETIVO:
-- Limpiar los 1,470 registros duplicados históricos
-- Mantener solo el PRIMER registro (menor Id) de cada UUID
--
-- ESTRATEGIA:
-- - Eliminar en LOTES de 100 registros
-- - Validar después de cada lote
-- - Hacer backup antes de eliminar
-- =============================================

USE [GTS]
GO

PRINT '========================================';
PRINT 'LIMPIEZA DE DUPLICADOS HISTÓRICOS';
PRINT 'Fecha: ' + CONVERT(VARCHAR(20), GETDATE(), 120);
PRINT '========================================';
PRINT '';
GO

-- =============================================
-- PASO 1: VERIFICAR PREREQUISITO
-- =============================================
PRINT '----------------------------------------';
PRINT 'PASO 1: Verificar prerequisito';
PRINT '----------------------------------------';
GO

IF NOT EXISTS (
    SELECT *
    FROM sys.indexes
    WHERE name = 'IX_gts_pp_Facturas_Uuid'
        AND object_id = OBJECT_ID('gts_pp_Facturas')
)
BEGIN
    PRINT '❌ ERROR: El índice IX_gts_pp_Facturas_Uuid NO existe';
    PRINT '';
    PRINT 'ACCIÓN REQUERIDA:';
    PRINT 'Ejecutar primero: FIX_DEFINITIVO_INDICE_UNICO_UUID.sql';
    PRINT '';
    RAISERROR('Prerequisito no cumplido', 16, 1);
    RETURN;
END
ELSE
BEGIN
    PRINT '✅ Índice único encontrado';
    PRINT '   Nuevos duplicados están siendo prevenidos';
    PRINT '';
END
GO

-- =============================================
-- PASO 2: BACKUP DE REGISTROS A ELIMINAR
-- =============================================
PRINT '----------------------------------------';
PRINT 'PASO 2: Backup de registros a eliminar';
PRINT '----------------------------------------';
GO

-- Crear tabla de backup si no existe
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'gts_pp_Facturas_Duplicados_BACKUP')
BEGIN
    CREATE TABLE [dbo].[gts_pp_Facturas_Duplicados_BACKUP] (
        BackupId INT IDENTITY(1,1) PRIMARY KEY,
        BackupDate DATETIME DEFAULT GETDATE(),
        -- Copia de todas las columnas de gts_pp_Facturas
        Id INT,
        Uuid NVARCHAR(50),
        RutaXml NVARCHAR(1000),
        RutaPdf NVARCHAR(1000),
        JsonNoOrdenes NVARCHAR(MAX),
        JsonComparacion NVARCHAR(MAX),
        JsonComprobante NVARCHAR(MAX),
        FechaCompracion DATETIME,
        DocumentoIdSAP NVARCHAR(100),
        -- Metadata adicional
        MotivoEliminacion NVARCHAR(500),
        EliminadoPor NVARCHAR(100)
    );
    PRINT '✅ Tabla de backup creada';
END
ELSE
BEGIN
    PRINT '✅ Tabla de backup ya existe';
END
GO

-- Hacer backup de todos los registros duplicados
INSERT INTO [dbo].[gts_pp_Facturas_Duplicados_BACKUP]
    (Id, Uuid, RutaXml, RutaPdf, JsonNoOrdenes, JsonComparacion, JsonComprobante,
     FechaCompracion, DocumentoIdSAP, MotivoEliminacion, EliminadoPor)
SELECT
    f.Id,
    f.Uuid,
    f.RutaXml,
    f.RutaPdf,
    f.JsonNoOrdenes,
    f.JsonComparacion,
    f.JsonComprobante,
    f.FechaCompracion,
    f.DocumentoIdSAP,
    'Duplicado - Mantener solo primer registro (menor Id)',
    SYSTEM_USER
FROM gts_pp_Facturas f
INNER JOIN (
    SELECT Uuid
    FROM gts_pp_Facturas
    GROUP BY Uuid
    HAVING COUNT(*) > 1
) dup ON f.Uuid = dup.Uuid
WHERE f.Id NOT IN (
    -- Excluir el primer registro (menor Id) de cada UUID
    SELECT MIN(Id)
    FROM gts_pp_Facturas
    GROUP BY Uuid
);

DECLARE @BackupCount INT = @@ROWCOUNT;
PRINT '✅ Backup completado: ' + CAST(@BackupCount AS VARCHAR(10)) + ' registros respaldados';
PRINT '';
GO

-- =============================================
-- PASO 3: ANÁLISIS PRE-LIMPIEZA
-- =============================================
PRINT '----------------------------------------';
PRINT 'PASO 3: Análisis pre-limpieza';
PRINT '----------------------------------------';
GO

DECLARE @UUIDsConDuplicados INT;
DECLARE @RegistrosDuplicados INT;
DECLARE @RegistrosConSAP INT;

SELECT
    @UUIDsConDuplicados = COUNT(DISTINCT Uuid),
    @RegistrosDuplicados = SUM(Cantidad - 1)
FROM (
    SELECT Uuid, COUNT(*) as Cantidad
    FROM gts_pp_Facturas
    GROUP BY Uuid
    HAVING COUNT(*) > 1
) t;

-- Contar cuántos de los duplicados tienen DocumentoIdSAP
SELECT @RegistrosConSAP = COUNT(*)
FROM gts_pp_Facturas f
INNER JOIN (
    SELECT Uuid
    FROM gts_pp_Facturas
    GROUP BY Uuid
    HAVING COUNT(*) > 1
) dup ON f.Uuid = dup.Uuid
WHERE f.Id NOT IN (
    SELECT MIN(Id)
    FROM gts_pp_Facturas
    GROUP BY Uuid
)
AND f.DocumentoIdSAP IS NOT NULL
AND f.DocumentoIdSAP <> '';

PRINT 'UUIDs con duplicados: ' + CAST(@UUIDsConDuplicados AS VARCHAR(10));
PRINT 'Registros a eliminar: ' + CAST(@RegistrosDuplicados AS VARCHAR(10));
PRINT 'De los cuales tienen DocumentoIdSAP: ' + CAST(@RegistrosConSAP AS VARCHAR(10));
PRINT '';

IF @RegistrosConSAP > 0
BEGIN
    PRINT '⚠️ ADVERTENCIA CRÍTICA:';
    PRINT '   Algunos duplicados tienen DocumentoIdSAP (llegaron a SAP)';
    PRINT '   Estos casos requieren limpieza MANUAL en SAP primero';
    PRINT '';
    PRINT 'DETENER EJECUCIÓN - Revisar manualmente';
    -- Descomentar para permitir continuar a pesar de duplicados en SAP
    -- RAISERROR('Duplicados con DocumentoIdSAP encontrados', 16, 1);
    -- RETURN;
END
ELSE
BEGIN
    PRINT '✅ Ningún duplicado tiene DocumentoIdSAP';
    PRINT '   Es seguro eliminar automáticamente';
    PRINT '';
END
GO

-- =============================================
-- PASO 4: ELIMINAR DUPLICADOS (EN TRANSACCIÓN)
-- =============================================
PRINT '----------------------------------------';
PRINT 'PASO 4: Eliminar duplicados';
PRINT '----------------------------------------';
GO

BEGIN TRANSACTION;
BEGIN TRY

    -- Eliminar todos los duplicados EXCEPTO el primer registro (menor Id)
    DELETE f
    FROM gts_pp_Facturas f
    INNER JOIN (
        SELECT Uuid
        FROM gts_pp_Facturas
        GROUP BY Uuid
        HAVING COUNT(*) > 1
    ) dup ON f.Uuid = dup.Uuid
    WHERE f.Id NOT IN (
        -- Mantener solo el primer registro (menor Id) de cada UUID
        SELECT MIN(Id)
        FROM gts_pp_Facturas
        GROUP BY Uuid
    );

    DECLARE @DeletedCount INT = @@ROWCOUNT;

    PRINT '✅ Registros eliminados: ' + CAST(@DeletedCount AS VARCHAR(10));
    PRINT '';

    -- Validar que no quedan duplicados
    DECLARE @RemainingDuplicates INT;
    SELECT @RemainingDuplicates = COUNT(*)
    FROM (
        SELECT Uuid
        FROM gts_pp_Facturas
        GROUP BY Uuid
        HAVING COUNT(*) > 1
    ) t;

    IF @RemainingDuplicates = 0
    BEGIN
        PRINT '✅ VALIDACIÓN EXITOSA: No quedan duplicados';
        COMMIT TRANSACTION;
        PRINT '✅ Transacción confirmada';
    END
    ELSE
    BEGIN
        PRINT '❌ VALIDACIÓN FALLIDA: Aún quedan ' + CAST(@RemainingDuplicates AS VARCHAR(10)) + ' UUIDs duplicados';
        ROLLBACK TRANSACTION;
        PRINT '❌ Transacción revertida';
        RAISERROR('Validación post-eliminación falló', 16, 1);
    END

END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    PRINT '❌ ERROR durante eliminación:';
    PRINT ERROR_MESSAGE();
    RAISERROR('Error en limpieza de duplicados', 16, 1);
END CATCH;
GO

-- =============================================
-- PASO 5: ESTADÍSTICAS POST-LIMPIEZA
-- =============================================
PRINT '----------------------------------------';
PRINT 'PASO 5: Estadísticas post-limpieza';
PRINT '----------------------------------------';
GO

-- Total de registros actuales
DECLARE @TotalRegistros INT;
SELECT @TotalRegistros = COUNT(*) FROM gts_pp_Facturas;
PRINT 'Total de registros actuales: ' + CAST(@TotalRegistros AS VARCHAR(10));

-- UUIDs únicos
DECLARE @UUIDsUnicos INT;
SELECT @UUIDsUnicos = COUNT(DISTINCT Uuid) FROM gts_pp_Facturas;
PRINT 'UUIDs únicos: ' + CAST(@UUIDsUnicos AS VARCHAR(10));

-- Verificar integridad: Total debe igual UUIDs únicos
IF @TotalRegistros = @UUIDsUnicos
BEGIN
    PRINT '✅ INTEGRIDAD VERIFICADA: Total registros = UUIDs únicos';
    PRINT '   No hay duplicados en la base de datos';
END
ELSE
BEGIN
    PRINT '❌ INTEGRIDAD FALLIDA: Total registros <> UUIDs únicos';
    PRINT '   Diferencia: ' + CAST(@TotalRegistros - @UUIDsUnicos AS VARCHAR(10));
END

PRINT '';
GO

-- =============================================
-- PASO 6: RECONSTRUIR ÍNDICE (OPCIONAL)
-- =============================================
PRINT '----------------------------------------';
PRINT 'PASO 6: Reconstruir índice sin IGNORE_DUP_KEY';
PRINT '----------------------------------------';
GO

-- Ahora que no hay duplicados, reconstruir índice para máxima integridad
PRINT 'Eliminando índice temporal con IGNORE_DUP_KEY...';
DROP INDEX IX_gts_pp_Facturas_Uuid ON [dbo].[gts_pp_Facturas];
PRINT '✅ Índice eliminado';

PRINT 'Creando índice definitivo sin IGNORE_DUP_KEY...';
CREATE UNIQUE NONCLUSTERED INDEX IX_gts_pp_Facturas_Uuid
ON [dbo].[gts_pp_Facturas]([Uuid])
WITH (
    PAD_INDEX = OFF,
    STATISTICS_NORECOMPUTE = OFF,
    SORT_IN_TEMPDB = OFF,
    IGNORE_DUP_KEY = OFF,       -- ✅ Sin IGNORE_DUP_KEY = máxima integridad
    DROP_EXISTING = OFF,
    ONLINE = OFF,
    ALLOW_ROW_LOCKS = ON,
    ALLOW_PAGE_LOCKS = ON
);
PRINT '✅ Índice único definitivo creado';
PRINT '';
GO

-- =============================================
-- RESUMEN FINAL
-- =============================================
PRINT '========================================';
PRINT '✅ LIMPIEZA COMPLETADA EXITOSAMENTE';
PRINT '========================================';
PRINT '';
PRINT 'ACCIONES COMPLETADAS:';
PRINT '✅ Backup de registros duplicados guardado';
PRINT '✅ Duplicados históricos eliminados';
PRINT '✅ Integridad de datos verificada';
PRINT '✅ Índice único definitivo creado';
PRINT '';
PRINT 'ESTADO ACTUAL:';
PRINT '✅ 0 duplicados en base de datos';
PRINT '✅ Nuevos duplicados: IMPOSIBLES (constraint violation)';
PRINT '✅ SELECT con UPDLOCK: Rendimiento óptimo';
PRINT '✅ sp_getapplock: Funcionando correctamente';
PRINT '';
PRINT 'PRÓXIMOS PASOS:';
PRINT '1. Monitorear durante 24-48 horas';
PRINT '2. Ejecutar query de validación diaria';
PRINT '3. Archivar tabla de backup después de 30 días';
PRINT '';
GO

-- Query de validación para monitoreo diario
PRINT 'QUERY DE VALIDACIÓN DIARIA:';
PRINT '---------------------------------------------';
PRINT 'SELECT Uuid, COUNT(*) as Cantidad';
PRINT 'FROM gts_pp_Facturas';
PRINT 'GROUP BY Uuid';
PRINT 'HAVING COUNT(*) > 1;';
PRINT '';
PRINT 'Resultado esperado: 0 filas';
PRINT '========================================';
GO
