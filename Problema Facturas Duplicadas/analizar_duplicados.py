#!/usr/bin/env python3
"""
Análisis de Facturas Duplicadas
Fecha: 2025-10-29
Objetivo: Analizar duplicados exportados desde SQL Server
"""

import pandas as pd
import os
from datetime import datetime

# Ruta del archivo Excel
EXCEL_FILE = r"C:\Users\Cristhian\Documents\Programacion\Portal de Proveedores 3\Problema Facturas Duplicadas\Duplicados.xlsx"

def main():
    print("=" * 80)
    print("ANÁLISIS DE FACTURAS DUPLICADAS")
    print("=" * 80)
    print()

    # Leer Excel
    print(f"[*] Leyendo archivo: {os.path.basename(EXCEL_FILE)}")
    df = pd.read_excel(EXCEL_FILE)
    print(f"[OK] Archivo cargado: {len(df)} registros")
    print()

    # Mostrar columnas disponibles
    print("Columnas disponibles:")
    for i, col in enumerate(df.columns, 1):
        print(f"  {i}. {col}")
    print()

    # =========================================================================
    # ANÁLISIS 1: RESUMEN GENERAL
    # =========================================================================
    print("=" * 80)
    print("ANALISIS 1: RESUMEN GENERAL")
    print("=" * 80)

    total_registros = len(df)
    total_uuids = df['Uuid'].nunique()
    registros_duplicados = total_registros - total_uuids

    print(f"Total de registros duplicados: {total_registros:,}")
    print(f"Total de UUIDs únicos: {total_uuids:,}")
    print(f"Registros sobrantes (a eliminar): {registros_duplicados:,}")
    print()

    # =========================================================================
    # ANÁLISIS 2: TOP 10 UUIDs MÁS DUPLICADOS
    # =========================================================================
    print("=" * 80)
    print("ANALISIS 2: TOP 10 UUIDs MAS DUPLICADOS")
    print("=" * 80)

    top_duplicados = df.groupby('Uuid').size().sort_values(ascending=False).head(10)

    for i, (uuid, count) in enumerate(top_duplicados.items(), 1):
        print(f"{i:2d}. UUID: {uuid}")
        print(f"    Duplicados: {count}")

        # Detalles de este UUID
        uuid_data = df[df['Uuid'] == uuid]
        con_sap = uuid_data['DocumentoIdSAP'].notna().sum()
        sin_sap = len(uuid_data) - con_sap
        diff_seg = uuid_data['DiferenciaSegundos'].iloc[0] if 'DiferenciaSegundos' in uuid_data.columns else 'N/A'

        print(f"    Con DocumentoIdSAP: {con_sap}")
        print(f"    Sin DocumentoIdSAP: {sin_sap}")
        print(f"    Diferencia de tiempo: {diff_seg} segundos")
        print()

    # =========================================================================
    # ANÁLISIS 3: DISTRIBUCIÓN POR ESTADO DE PROCESAMIENTO
    # =========================================================================
    print("=" * 80)
    print("ANALISIS 3: DISTRIBUCION POR ESTADO")
    print("=" * 80)

    if 'EstadoProcesamiento' in df.columns:
        estado_dist = df['EstadoProcesamiento'].value_counts()
        print(estado_dist)
    else:
        # Calcular manualmente
        con_sap = df['DocumentoIdSAP'].notna().sum()
        sin_sap = len(df) - con_sap
        print(f"PROCESADO EN SAP: {con_sap:,} registros ({con_sap/len(df)*100:.1f}%)")
        print(f"PENDIENTE/FALLIDO: {sin_sap:,} registros ({sin_sap/len(df)*100:.1f}%)")
    print()

    # =========================================================================
    # ANÁLISIS 4: DUPLICADOS POR DIFERENCIA DE TIEMPO
    # =========================================================================
    print("=" * 80)
    print("ANALISIS 4: ANALISIS POR DIFERENCIA DE TIEMPO")
    print("=" * 80)

    if 'DiferenciaSegundos' in df.columns:
        # Agrupar por UUID y tomar DiferenciaSegundos (es la misma para todo el grupo)
        df_unique_uuids = df.drop_duplicates(subset='Uuid')

        def categorizar_tiempo(segundos):
            if pd.isna(segundos):
                return 'Desconocido'
            if segundos == 0:
                return '0 seg (simultáneo/double-click)'
            elif segundos < 5:
                return '1-4 seg (double-click probable)'
            elif segundos < 60:
                return '5-59 seg (reintento rápido)'
            elif segundos < 3600:
                return '1-59 min (reintento normal)'
            else:
                return '1+ horas (reintento posterior)'

        df_unique_uuids['Categoria'] = df_unique_uuids['DiferenciaSegundos'].apply(categorizar_tiempo)
        categoria_dist = df_unique_uuids['Categoria'].value_counts().sort_index()

        print("Distribución de UUIDs por diferencia de tiempo:")
        for cat, count in categoria_dist.items():
            print(f"  {cat}: {count} UUIDs")
    print()

    # =========================================================================
    # ANÁLISIS 5: SUGERENCIAS DE ACCIÓN
    # =========================================================================
    print("=" * 80)
    print("ANALISIS 5: SUGERENCIAS DE ACCION")
    print("=" * 80)

    if 'AccionSugerida' in df.columns:
        accion_dist = df['AccionSugerida'].value_counts()
        print(accion_dist)
        print()

        candidatos_eliminar = len(df[df['AccionSugerida'] == 'CANDIDATO A ELIMINAR'])
        print(f"[*] Registros candidatos a eliminar: {candidatos_eliminar:,}")
    print()

    # =========================================================================
    # ANÁLISIS 6: DUPLICADOS CRÍTICOS (MÁS DE 5 COPIAS)
    # =========================================================================
    print("=" * 80)
    print("ANALISIS 6: DUPLICADOS CRITICOS (5+ COPIAS)")
    print("=" * 80)

    duplicados_criticos = df.groupby('Uuid').size()
    duplicados_criticos = duplicados_criticos[duplicados_criticos >= 5].sort_values(ascending=False)

    print(f"Total de UUIDs con 5+ duplicados: {len(duplicados_criticos)}")
    print()

    if len(duplicados_criticos) > 0:
        print("Detalles de los más críticos:")
        for uuid, count in duplicados_criticos.head(5).items():
            print(f"  UUID: {uuid} - {count} copias")
    print()

    # =========================================================================
    # ANÁLISIS 7: DUPLICADOS POR FECHA
    # =========================================================================
    print("=" * 80)
    print("ANALISIS 7: DUPLICADOS POR FECHA (ULTIMOS 30 DIAS)")
    print("=" * 80)

    if 'FechaCompracion' in df.columns:
        # Convertir a datetime si no lo es
        df['FechaCompracion'] = pd.to_datetime(df['FechaCompracion'], errors='coerce')

        # Filtrar últimos 30 días
        fecha_limite = pd.Timestamp.now() - pd.Timedelta(days=30)
        df_reciente = df[df['FechaCompracion'] >= fecha_limite]

        if len(df_reciente) > 0:
            print(f"Duplicados en últimos 30 días: {len(df_reciente):,} registros")
            print(f"UUIDs únicos recientes: {df_reciente['Uuid'].nunique():,}")

            # Agrupar por fecha
            df_reciente['Fecha'] = df_reciente['FechaCompracion'].dt.date
            duplicados_por_dia = df_reciente.groupby('Fecha').size().sort_index(ascending=False)

            print("\nÚltimos 10 días con más duplicados:")
            for fecha, count in duplicados_por_dia.head(10).items():
                print(f"  {fecha}: {count} registros")
        else:
            print("No hay duplicados en los últimos 30 días.")
    print()

    # =========================================================================
    # GUARDAR RESULTADOS
    # =========================================================================
    print("=" * 80)
    print("GUARDANDO RESULTADOS")
    print("=" * 80)

    # Crear archivo de resumen
    output_file = r"C:\Users\Cristhian\Documents\Programacion\Portal de Proveedores 3\Problema Facturas Duplicadas\REPORTE_ANALISIS_DUPLICADOS.txt"

    with open(output_file, 'w', encoding='utf-8') as f:
        f.write("=" * 80 + "\n")
        f.write("REPORTE DE ANÁLISIS DE FACTURAS DUPLICADAS\n")
        f.write(f"Fecha: {datetime.now().strftime('%Y-%m-%d %H:%M:%S')}\n")
        f.write("=" * 80 + "\n\n")

        f.write(f"Total de registros duplicados: {total_registros:,}\n")
        f.write(f"Total de UUIDs únicos: {total_uuids:,}\n")
        f.write(f"Registros sobrantes (a eliminar): {registros_duplicados:,}\n\n")

        f.write("TOP 10 UUIDs MÁS DUPLICADOS:\n")
        f.write("-" * 80 + "\n")
        for i, (uuid, count) in enumerate(top_duplicados.items(), 1):
            f.write(f"{i:2d}. {uuid} - {count} duplicados\n")

    print(f"[OK] Reporte guardado en: {os.path.basename(output_file)}")
    print()

    # =========================================================================
    # RESUMEN FINAL
    # =========================================================================
    print("=" * 80)
    print("[OK] ANALISIS COMPLETADO")
    print("=" * 80)
    print()
    print("Archivos generados:")
    print(f"  1. {os.path.basename(output_file)}")
    print()
    print("Siguiente paso recomendado:")
    print("  1. Revisar el reporte generado")
    print("  2. Decidir si proceder con limpieza de duplicados")
    print("  3. Ejecutar SCRIPT_LIMPIEZA_DUPLICADOS.sql si procede")
    print()

if __name__ == "__main__":
    main()
