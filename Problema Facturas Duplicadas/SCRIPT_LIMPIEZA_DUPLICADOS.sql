-- =============================================
-- SCRIPT DE LIMPIEZA DE DUPLICADOS
-- =============================================
-- Base de datos: GTS (PRODUCCIÓN)
-- Fecha: 2025-10-29
-- Objetivo: Eliminar registros duplicados manteniendo el correcto
--
-- ⚠️⚠️⚠️ IMPORTANTE ⚠️⚠️⚠️
-- 1. HACER BACKUP COMPLETO DE LA TABLA ANTES DE EJECUTAR
-- 2. REVISAR RESULTADOS DE QUERY_ANALISIS_DUPLICADOS_PRODUCCION.sql
-- 3. EJECUTAR EN HORARIO DE BAJO TRÁFICO
-- 4. VALIDAR RESULTADO DESPUÉS DE EJECUTAR
-- =============================================

USE [GTS]
GO

-- =============================================
-- PASO 0: VERIFICACIÓN PREVIA
-- =============================================
PRINT '╔════════════════════════════════════════════════════════╗';
PRINT '║        VERIFICACIÓN PREVIA - LIMPIEZA DUPLICADOS       ║';
PRINT '╚════════════════════════════════════════════════════════╝';
PRINT '';

DECLARE @TotalDuplicados INT;

SELECT @TotalDuplicados = COUNT(*)
FROM [dbo].[gts_pp_Facturas]
WHERE UUID IN (
    SELECT UUID
    FROM [dbo].[gts_pp_Facturas]
    GROUP BY UUID
    HAVING COUNT(*) > 1
);

PRINT 'Total de registros duplicados a procesar: ' + CAST(@TotalDuplicados AS VARCHAR(10));
PRINT '';

-- Detener si no hay backup reciente
IF NOT EXISTS (
    SELECT 1
    FROM sys.tables
    WHERE name = 'gts_pp_Facturas_BACKUP_DUPLICADOS'
    AND create_date > DATEADD(HOUR, -24, GETDATE())
)
BEGIN
    PRINT '⚠️⚠️⚠️ ADVERTENCIA ⚠️⚠️⚠️';
    PRINT 'No se detectó backup reciente de la tabla.';
    PRINT '';
    PRINT 'EJECUTA PRIMERO:';
    PRINT '  SELECT * INTO gts_pp_Facturas_BACKUP_DUPLICADOS FROM [dbo].[gts_pp_Facturas];';
    PRINT '';
    PRINT 'Después de hacer backup, vuelve a ejecutar este script.';
    PRINT '';
    RAISERROR('Backup requerido antes de continuar', 16, 1);
    RETURN;
END

PRINT '✅ Backup detectado, procediendo...';
PRINT '';

-- =============================================
-- PASO 1: CREAR TABLA DE BACKUP (SI NO EXISTE)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'gts_pp_Facturas_BACKUP_DUPLICADOS')
BEGIN
    PRINT 'Creando backup completo de la tabla...';

    SELECT *
    INTO gts_pp_Facturas_BACKUP_DUPLICADOS
    FROM [dbo].[gts_pp_Facturas];

    PRINT '✅ Backup creado: gts_pp_Facturas_BACKUP_DUPLICADOS';
    PRINT '   Total de registros en backup: ' + CAST(@@ROWCOUNT AS VARCHAR(10));
    PRINT '';
END
ELSE
BEGIN
    PRINT '✅ Tabla de backup ya existe: gts_pp_Facturas_BACKUP_DUPLICADOS';
    PRINT '';
END

-- =============================================
-- PASO 2: IDENTIFICAR REGISTROS A ELIMINAR
-- =============================================
PRINT '========================================';
PRINT 'PASO 2: Identificando registros a eliminar';
PRINT '========================================';
PRINT '';

-- Crear tabla temporal con los IDs a eliminar
CREATE TABLE #RegistrosAEliminar (
    Id INT PRIMARY KEY,
    Uuid NVARCHAR(50),
    DocumentoIdSAP NVARCHAR(100),
    FechaCompracion DATETIME,
    Razon NVARCHAR(200)
);

-- Insertar los IDs de registros duplicados que deben eliminarse
-- LÓGICA DE DECISIÓN:
-- 1. Si hay registros con DocumentoIdSAP, mantener el más reciente con SAP
-- 2. Si todos sin DocumentoIdSAP, mantener el más reciente
-- 3. Eliminar el resto
INSERT INTO #RegistrosAEliminar (Id, Uuid, DocumentoIdSAP, FechaCompracion, Razon)
SELECT
    Id,
    Uuid,
    DocumentoIdSAP,
    FechaCompracion,
    CASE
        WHEN Prioridad > 1 AND TieneDocumentoSAP = 1
        THEN 'Duplicado con SAP (mantener solo el más reciente con SAP)'
        WHEN Prioridad > 1 AND TieneDocumentoSAP = 0
        THEN 'Duplicado sin SAP (mantener solo el más reciente)'
        ELSE 'Desconocido'
    END as Razon
FROM (
    SELECT
        f.Id,
        f.Uuid,
        f.DocumentoIdSAP,
        f.FechaCompracion,
        ROW_NUMBER() OVER (
            PARTITION BY f.Uuid
            ORDER BY
                CASE
                    WHEN f.DocumentoIdSAP IS NOT NULL AND f.DocumentoIdSAP <> ''
                    THEN 0  -- Prioridad 1: Con DocumentoIdSAP
                    ELSE 1  -- Prioridad 2: Sin DocumentoIdSAP
                END,
                f.FechaCompracion DESC  -- Más reciente primero
        ) as Prioridad,
        CASE
            WHEN f.DocumentoIdSAP IS NOT NULL AND f.DocumentoIdSAP <> ''
            THEN 1 ELSE 0
        END as TieneDocumentoSAP
    FROM [dbo].[gts_pp_Facturas] f
    WHERE f.Uuid IN (
        SELECT Uuid
        FROM [dbo].[gts_pp_Facturas]
        GROUP BY Uuid
        HAVING COUNT(*) > 1
    )
) AS Analisis
WHERE Prioridad > 1;  -- Todos excepto el primero (el que se mantiene)

DECLARE @TotalAEliminar INT;
SELECT @TotalAEliminar = COUNT(*) FROM #RegistrosAEliminar;

PRINT 'Registros identificados para eliminar: ' + CAST(@TotalAEliminar AS VARCHAR(10));
PRINT '';

-- Mostrar preview de lo que se eliminará
PRINT 'Preview de registros a eliminar (primeros 20):';
SELECT TOP 20
    Id,
    Uuid,
    DocumentoIdSAP,
    FechaCompracion,
    Razon
FROM #RegistrosAEliminar
ORDER BY Uuid, FechaCompracion;

PRINT '';

-- =============================================
-- PASO 3: CONFIRMACIÓN INTERACTIVA
-- =============================================
PRINT '========================================';
PRINT 'PASO 3: Confirmación';
PRINT '========================================';
PRINT '';
PRINT '⚠️ IMPORTANTE: Revisa los registros arriba antes de continuar.';
PRINT '';
PRINT 'Para EJECUTAR la limpieza, descomenta las líneas de DELETE abajo.';
PRINT 'Por seguridad, el DELETE está comentado por defecto.';
PRINT '';

-- =============================================
-- PASO 4: ELIMINACIÓN (COMENTADO POR SEGURIDAD)
-- =============================================
/*
BEGIN TRANSACTION

BEGIN TRY
    PRINT 'Eliminando registros duplicados...';

    DELETE f
    FROM [dbo].[gts_pp_Facturas] f
    INNER JOIN #RegistrosAEliminar r ON f.Id = r.Id;

    DECLARE @RegistrosEliminados INT = @@ROWCOUNT;

    PRINT '✅ Registros eliminados: ' + CAST(@RegistrosEliminados AS VARCHAR(10));

    -- Verificar que no quedan duplicados
    DECLARE @DuplicadosRestantes INT;
    SELECT @DuplicadosRestantes = COUNT(*)
    FROM (
        SELECT UUID
        FROM [dbo].[gts_pp_Facturas]
        GROUP BY UUID
        HAVING COUNT(*) > 1
    ) AS Restantes;

    IF @DuplicadosRestantes = 0
    BEGIN
        PRINT '✅ No quedan duplicados en la tabla';
        PRINT '';
        PRINT 'COMMIT TRANSACTION para aplicar cambios o';
        PRINT 'ROLLBACK TRANSACTION para revertir';

        -- Descomentar UNA de las siguientes líneas:
        -- COMMIT TRANSACTION;  -- Para aplicar cambios
        -- ROLLBACK TRANSACTION;  -- Para revertir

    END
    ELSE
    BEGIN
        PRINT '⚠️ ADVERTENCIA: Aún quedan ' + CAST(@DuplicadosRestantes AS VARCHAR(10)) + ' UUIDs duplicados';
        PRINT 'Ejecutando ROLLBACK por seguridad...';
        ROLLBACK TRANSACTION;
    END

END TRY
BEGIN CATCH
    PRINT '❌ ERROR durante eliminación: ' + ERROR_MESSAGE();
    PRINT 'Ejecutando ROLLBACK...';

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    PRINT 'Cambios revertidos.';
END CATCH
*/

PRINT '';
PRINT '========================================';
PRINT 'INSTRUCCIONES DE USO';
PRINT '========================================';
PRINT '';
PRINT '1. Revisa el análisis de duplicados arriba';
PRINT '2. Verifica que el backup existe';
PRINT '3. Descomenta el bloque BEGIN TRANSACTION ... END CATCH';
PRINT '4. Descomenta COMMIT TRANSACTION o ROLLBACK TRANSACTION según desees';
PRINT '5. Ejecuta el script completo';
PRINT '';

-- Limpiar tabla temporal
DROP TABLE #RegistrosAEliminar;

GO

-- =============================================
-- QUERY DE ROLLBACK (SI ALGO SALE MAL)
-- =============================================
/*
-- SOLO EJECUTAR SI NECESITAS RESTAURAR DESDE BACKUP
-- Restaurar desde backup
TRUNCATE TABLE [dbo].[gts_pp_Facturas];

INSERT INTO [dbo].[gts_pp_Facturas]
SELECT * FROM gts_pp_Facturas_BACKUP_DUPLICADOS;

PRINT 'Tabla restaurada desde backup';
*/
