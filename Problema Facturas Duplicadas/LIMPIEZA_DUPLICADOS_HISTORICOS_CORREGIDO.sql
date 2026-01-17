-- =============================================
-- LIMPIEZA DE DUPLICADOS HISTÓRICOS (LÓGICA CORREGIDA)
-- =============================================
-- Base de datos: GTS (PRODUCCIÓN)
-- Fecha: 2025-10-30
-- Versión: 2.0 (CORREGIDA)
--
-- CAMBIO CRÍTICO:
-- ✅ ANTES: Mantener MIN(Id) - INCORRECTO cuando hay DocumentoIdSAP
-- ✅ AHORA: Mantener el que tiene DocumentoIdSAP, si existe
--
-- PREREQUISITO:
-- ✅ Ejecutar primero: FIX_DEFINITIVO_INDICE_UNICO_UUID.sql
--
-- LÓGICA CORRECTA:
-- 1. Si UN registro tiene DocumentoIdSAP → MANTENER ese (llegó a SAP)
-- 2. Si MÚLTIPLES tienen DocumentoIdSAP → REQUIERE ANÁLISIS MANUAL
-- 3. Si NINGUNO tiene DocumentoIdSAP → MANTENER MIN(Id)
-- =============================================

USE [GTS]
GO

PRINT '========================================';
PRINT 'LIMPIEZA DE DUPLICADOS HISTÓRICOS';
PRINT 'Versión 2.0 - Lógica Corregida';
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
-- PASO 1.5: ANÁLISIS PREVIO (NUEVA SECCIÓN)
-- =============================================
PRINT '----------------------------------------';
PRINT 'PASO 1.5: Análisis previo - Detectar casos críticos';
PRINT '----------------------------------------';
GO

-- Detectar UUIDs con MÚLTIPLES registros que tienen DocumentoIdSAP
DECLARE @CasosCriticos INT;

SELECT @CasosCriticos = COUNT(*)
FROM (
    SELECT Uuid
    FROM gts_pp_Facturas
    WHERE Uuid IN (
        SELECT Uuid
        FROM gts_pp_Facturas
        GROUP BY Uuid
        HAVING COUNT(*) > 1
    )
    GROUP BY Uuid
    HAVING COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 END) > 1
) t;

IF @CasosCriticos > 0
BEGIN
    PRINT '⚠️ ADVERTENCIA CRÍTICA:';
    PRINT '   Hay ' + CAST(@CasosCriticos AS VARCHAR(10)) + ' UUIDs con MÚLTIPLES registros que tienen DocumentoIdSAP';
    PRINT '   Estos casos requieren análisis manual antes de limpieza automática.';
    PRINT '';
    PRINT 'Ejecuta este query para ver los casos críticos:';
    PRINT 'SELECT Uuid, COUNT(*) as TotalConSAP FROM gts_pp_Facturas';
    PRINT 'WHERE Uuid IN (SELECT Uuid FROM gts_pp_Facturas GROUP BY Uuid HAVING COUNT(*) > 1)';
    PRINT '  AND DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> ''''';
    PRINT 'GROUP BY Uuid HAVING COUNT(*) > 1;';
    PRINT '';

    -- Descomentar para detener ejecución si hay casos críticos
    -- RAISERROR('Casos críticos detectados - Requieren análisis manual', 16, 1);
    -- RETURN;
END
ELSE
BEGIN
    PRINT '✅ No se detectaron casos críticos';
    PRINT '   La limpieza automática es segura';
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

-- =============================================
-- Hacer backup con LÓGICA CORRECTA
-- =============================================

-- Identificar registros a eliminar usando lógica correcta
WITH RegistrosAMantener AS (
    SELECT
        Uuid,
        CASE
            -- Caso 1: UN registro con DocumentoIdSAP → Mantener ese
            WHEN COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 END) = 1
            THEN MAX(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN Id END)

            -- Caso 2: MÚLTIPLES con DocumentoIdSAP → NULL (análisis manual)
            WHEN COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 END) > 1
            THEN NULL

            -- Caso 3: NINGUNO con DocumentoIdSAP → Mantener MIN(Id)
            ELSE MIN(Id)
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
    CASE
        WHEN r.IdAMantener IS NULL
        THEN 'Duplicado - Requiere análisis manual (múltiples con SAP)'
        WHEN f.DocumentoIdSAP IS NOT NULL AND f.DocumentoIdSAP <> ''
        THEN 'Duplicado - Tiene DocumentoIdSAP pero no es el seleccionado'
        ELSE 'Duplicado - Sin DocumentoIdSAP (intento fallido)'
    END,
    SYSTEM_USER
FROM gts_pp_Facturas f
INNER JOIN RegistrosAMantener r ON f.Uuid = r.Uuid
WHERE (r.IdAMantener IS NOT NULL AND f.Id <> r.IdAMantener)  -- Eliminar duplicados
   OR r.IdAMantener IS NULL;  -- Casos críticos (para backup, pero no se eliminarán)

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

-- Estadísticas con lógica correcta
WITH RegistrosAMantener AS (
    SELECT
        Uuid,
        CASE
            WHEN COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 END) = 1
            THEN MAX(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN Id END)
            WHEN COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 END) = 0
            THEN MIN(Id)
            ELSE NULL
        END as IdAMantener,
        COUNT(*) as TotalRegistros,
        COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 END) as ConSAP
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
    CASE
        WHEN ConSAP = 1 THEN 'Caso-A: Un registro con SAP'
        WHEN ConSAP > 1 THEN 'Caso-B: CRÍTICO - Múltiples con SAP'
        ELSE 'Caso-C: Ninguno con SAP'
    END as TipoCaso,
    COUNT(*) as CantidadUUIDs,
    SUM(CASE WHEN IdAMantener IS NOT NULL THEN TotalRegistros - 1 ELSE 0 END) as RegistrosAEliminar,
    SUM(CASE WHEN IdAMantener IS NULL THEN TotalRegistros ELSE 0 END) as RequiereAnalisisManual
FROM RegistrosAMantener
GROUP BY
    CASE
        WHEN ConSAP = 1 THEN 'Caso-A: Un registro con SAP'
        WHEN ConSAP > 1 THEN 'Caso-B: CRÍTICO - Múltiples con SAP'
        ELSE 'Caso-C: Ninguno con SAP'
    END
ORDER BY TipoCaso;

PRINT '';
GO

-- =============================================
-- PASO 4: ELIMINAR DUPLICADOS (LÓGICA CORREGIDA)
-- =============================================
PRINT '----------------------------------------';
PRINT 'PASO 4: Eliminar duplicados (lógica corregida)';
PRINT '----------------------------------------';
GO

BEGIN TRANSACTION;
BEGIN TRY

    -- Eliminar duplicados usando LÓGICA CORRECTA
    WITH RegistrosAMantener AS (
        SELECT
            Uuid,
            CASE
                -- Caso 1: UN registro con DocumentoIdSAP → Mantener ese
                WHEN COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 END) = 1
                THEN MAX(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN Id END)

                -- Caso 2: MÚLTIPLES con DocumentoIdSAP → NULL (no eliminar automáticamente)
                WHEN COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 END) > 1
                THEN NULL

                -- Caso 3: NINGUNO con DocumentoIdSAP → Mantener MIN(Id)
                ELSE MIN(Id)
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
    DELETE f
    FROM gts_pp_Facturas f
    INNER JOIN RegistrosAMantener r ON f.Uuid = r.Uuid
    WHERE r.IdAMantener IS NOT NULL  -- Solo limpieza automática
      AND f.Id <> r.IdAMantener;     -- Eliminar todos excepto el que se debe mantener

    DECLARE @DeletedCount INT = @@ROWCOUNT;

    PRINT '✅ Registros eliminados: ' + CAST(@DeletedCount AS VARCHAR(10));
    PRINT '';

    -- Validar que no quedan duplicados automáticos
    DECLARE @RemainingDuplicates INT;

    WITH RegistrosAMantener AS (
        SELECT Uuid
        FROM gts_pp_Facturas
        WHERE Uuid IN (
            SELECT Uuid
            FROM gts_pp_Facturas
            GROUP BY Uuid
            HAVING COUNT(*) > 1
        )
        GROUP BY Uuid
        -- Solo contar casos que DEBERÍAN haberse limpiado automáticamente
        HAVING COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 END) <= 1
    )
    SELECT @RemainingDuplicates = COUNT(*) FROM RegistrosAMantener;

    IF @RemainingDuplicates = 0
    BEGIN
        PRINT '✅ VALIDACIÓN EXITOSA: No quedan duplicados automáticos';

        -- Verificar si quedan casos críticos
        DECLARE @CasosCriticosRestantes INT;
        SELECT @CasosCriticosRestantes = COUNT(*)
        FROM gts_pp_Facturas
        WHERE Uuid IN (
            SELECT Uuid
            FROM gts_pp_Facturas
            GROUP BY Uuid
            HAVING COUNT(*) > 1
        )
        GROUP BY Uuid
        HAVING COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 END) > 1;

        IF @CasosCriticosRestantes > 0
        BEGIN
            PRINT '⚠️ NOTA: Quedan ' + CAST(@CasosCriticosRestantes AS VARCHAR(10)) + ' UUIDs con casos críticos';
            PRINT '   Estos requieren análisis manual (múltiples registros con SAP)';
        END

        COMMIT TRANSACTION;
        PRINT '✅ Transacción confirmada';
    END
    ELSE
    BEGIN
        PRINT '❌ VALIDACIÓN FALLIDA: Aún quedan ' + CAST(@RemainingDuplicates AS VARCHAR(10)) + ' UUIDs duplicados automáticos';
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

-- Duplicados restantes (solo casos críticos)
DECLARE @DuplicadosRestantes INT;
SELECT @DuplicadosRestantes = COUNT(*)
FROM (
    SELECT Uuid
    FROM gts_pp_Facturas
    GROUP BY Uuid
    HAVING COUNT(*) > 1
) t;
PRINT 'UUIDs con duplicados restantes: ' + CAST(@DuplicadosRestantes AS VARCHAR(10));

-- Verificar integridad
IF @DuplicadosRestantes = 0
BEGIN
    PRINT '✅ INTEGRIDAD PERFECTA: Total registros = UUIDs únicos';
    PRINT '   No hay duplicados en la base de datos';
END
ELSE
BEGIN
    PRINT '⚠️ DUPLICADOS RESTANTES: Requieren análisis manual';
    PRINT '';
    PRINT 'Ejecuta este query para ver los casos pendientes:';
    PRINT '';
    PRINT 'SELECT Uuid, COUNT(*) as Total,';
    PRINT '       COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL THEN 1 END) as ConSAP';
    PRINT 'FROM gts_pp_Facturas';
    PRINT 'GROUP BY Uuid HAVING COUNT(*) > 1;';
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

-- Solo reconstruir si no quedan duplicados
DECLARE @TieneDuplicados INT;
SELECT @TieneDuplicados = COUNT(*)
FROM (SELECT Uuid FROM gts_pp_Facturas GROUP BY Uuid HAVING COUNT(*) > 1) t;

IF @TieneDuplicados = 0
BEGIN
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
END
ELSE
BEGIN
    PRINT '⚠️ ADVERTENCIA: Aún hay duplicados, no se puede reconstruir índice';
    PRINT '   El índice con IGNORE_DUP_KEY se mantiene activo';
    PRINT '   Elimina manualmente los casos críticos antes de reconstruir';
END

PRINT '';
GO

-- =============================================
-- RESUMEN FINAL
-- =============================================
PRINT '========================================';
PRINT '✅ LIMPIEZA COMPLETADA';
PRINT '========================================';
PRINT '';
PRINT 'LÓGICA UTILIZADA:';
PRINT '1. Si UN registro tiene DocumentoIdSAP → MANTENER ese';
PRINT '2. Si MÚLTIPLES tienen DocumentoIdSAP → NO ELIMINAR (análisis manual)';
PRINT '3. Si NINGUNO tiene DocumentoIdSAP → MANTENER MIN(Id)';
PRINT '';
PRINT 'ACCIONES COMPLETADAS:';
PRINT '✅ Backup de registros duplicados guardado';
PRINT '✅ Duplicados automáticos eliminados';
PRINT '✅ Casos críticos detectados (si existen)';
PRINT '';
PRINT 'PRÓXIMOS PASOS:';
PRINT '1. Revisar casos críticos (si existen)';
PRINT '2. Monitorear durante 24-48 horas';
PRINT '3. Ejecutar query de validación diaria';
PRINT '';
GO

-- Query de validación para monitoreo diario
PRINT 'QUERY DE VALIDACIÓN DIARIA:';
PRINT '---------------------------------------------';
PRINT 'SELECT Uuid, COUNT(*) as Cantidad,';
PRINT '       COUNT(CASE WHEN DocumentoIdSAP IS NOT NULL THEN 1 END) as ConSAP';
PRINT 'FROM gts_pp_Facturas';
PRINT 'GROUP BY Uuid';
PRINT 'HAVING COUNT(*) > 1;';
PRINT '';
PRINT 'Resultado esperado: Solo casos críticos (si existen)';
PRINT '========================================'  ;
GO
