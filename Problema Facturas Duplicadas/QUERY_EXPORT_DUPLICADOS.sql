-- =============================================
-- EXPORTAR TODOS LOS DUPLICADOS EN UNA SOLA TABLA
-- =============================================
-- Base de datos: GTS (PRODUCCIÓN)
-- Fecha: 2025-10-29
-- Uso: Copiar resultados a Excel para análisis externo
-- =============================================

USE [GTS]
GO

-- =============================================
-- QUERY ÚNICO: TODOS LOS DUPLICADOS
-- =============================================

SELECT
    f.Id,
    f.Uuid,
    f.DocumentoIdSAP,
    f.FechaCompracion,
    f.RutaXml,
    f.RutaPdf,
    f.JsonNoOrdenes,
    -- Columnas calculadas para análisis
    dup.TotalDuplicados,
    dup.PrimeraOcurrencia,
    dup.UltimaOcurrencia,
    dup.DiferenciaSegundos,
    dup.ConDocumentoSAP,
    dup.SinDocumentoSAP,
    -- Estado del registro
    CASE
        WHEN f.DocumentoIdSAP IS NOT NULL AND f.DocumentoIdSAP <> ''
        THEN 'PROCESADO EN SAP'
        ELSE 'PENDIENTE/FALLIDO'
    END as EstadoProcesamiento,
    -- Sugerencia de acción (basado en lógica simple)
    CASE
        WHEN f.DocumentoIdSAP IS NOT NULL AND f.DocumentoIdSAP <> ''
            AND f.FechaCompracion = dup.UltimaOcurrenciaConSAP
        THEN 'MANTENER (Último con SAP)'
        WHEN (f.DocumentoIdSAP IS NULL OR f.DocumentoIdSAP = '')
            AND dup.ConDocumentoSAP = 0
            AND f.FechaCompracion = dup.UltimaOcurrencia
        THEN 'MANTENER (Último sin SAP)'
        ELSE 'CANDIDATO A ELIMINAR'
    END as AccionSugerida
FROM [dbo].[gts_pp_Facturas] f
INNER JOIN (
    -- Subquery: Estadísticas de cada UUID duplicado
    SELECT
        UUID,
        COUNT(*) as TotalDuplicados,
        MIN(FechaCompracion) as PrimeraOcurrencia,
        MAX(FechaCompracion) as UltimaOcurrencia,
        DATEDIFF(SECOND, MIN(FechaCompracion), MAX(FechaCompracion)) as DiferenciaSegundos,
        SUM(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN 1 ELSE 0 END) as ConDocumentoSAP,
        SUM(CASE WHEN DocumentoIdSAP IS NULL OR DocumentoIdSAP = '' THEN 1 ELSE 0 END) as SinDocumentoSAP,
        MAX(CASE WHEN DocumentoIdSAP IS NOT NULL AND DocumentoIdSAP <> '' THEN FechaCompracion ELSE NULL END) as UltimaOcurrenciaConSAP
    FROM [dbo].[gts_pp_Facturas]
    GROUP BY UUID
    HAVING COUNT(*) > 1
) dup ON f.Uuid = dup.UUID
ORDER BY
    dup.TotalDuplicados DESC,  -- UUIDs con más duplicados primero
    f.Uuid,                    -- Agrupar por UUID
    f.FechaCompracion ASC;     -- Orden cronológico

-- =============================================
-- INSTRUCCIONES DE USO:
-- =============================================
-- 1. Ejecutar el query
-- 2. Clic derecho en resultados → "Copy with Headers"
-- 3. Pegar en Excel
-- 4. Aplicar filtros en Excel para analizar
-- 5. Ordenar por "TotalDuplicados" DESC para ver los peores casos
-- =============================================
