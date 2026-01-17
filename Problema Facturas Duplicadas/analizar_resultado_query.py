#!/usr/bin/env python3
"""
Análisis de Resultado Query Post-Implementación
Fecha: 2025-10-30
Objetivo: Diagnosticar la naturaleza de los duplicados (race condition vs reintentos)
"""

import pandas as pd
import os

# Ruta del archivo Excel
EXCEL_FILE = r"C:\Users\Cristhian\Documents\Programacion\Portal de Proveedores 3\Problema Facturas Duplicadas\Resultado Query post implementacion.xlsx"

def main():
    print("=" * 80)
    print("DIAGNOSTICO: DUPLICADOS POST-DEPLOYMENT")
    print("=" * 80)
    print()

    # Leer todas las hojas del Excel
    print("[*] Leyendo archivo Excel...")
    excel_file = pd.ExcelFile(EXCEL_FILE)
    print(f"[OK] Hojas encontradas: {excel_file.sheet_names}")
    print()

    # =========================================================================
    # ANÁLISIS 1: Duplicados con Órdenes de Compra (Hoja 1)
    # =========================================================================
    print("=" * 80)
    print("ANALISIS 1: DUPLICADOS CON ORDENES DE COMPRA")
    print("=" * 80)
    print()

    df1 = pd.read_excel(EXCEL_FILE, sheet_name=0)
    print(f"Total de registros: {len(df1)}")
    print()

    # Mostrar columnas disponibles
    print("Columnas disponibles:")
    for col in df1.columns:
        print(f"  - {col}")
    print()

    # Analizar por UUID
    if 'Uuid' in df1.columns:
        print("Registros por UUID:")
        for uuid in df1['Uuid'].unique():
            uuid_data = df1[df1['Uuid'] == uuid]
            print(f"\nUUID: {uuid}")
            print(f"  Total de duplicados: {len(uuid_data)}")

            if 'MilisegundosDesdeAnterior' in df1.columns:
                miliseg_min = uuid_data['MilisegundosDesdeAnterior'].min()
                miliseg_max = uuid_data['MilisegundosDesdeAnterior'].max()
                print(f"  Diferencia minima: {miliseg_min} ms")
                print(f"  Diferencia maxima: {miliseg_max} ms")

            if 'ComparacionJSON' in df1.columns:
                json_comparacion = uuid_data['ComparacionJSON'].value_counts()
                print(f"  Comparacion JSON:")
                for valor, count in json_comparacion.items():
                    print(f"    - {valor}: {count} registros")

            if 'ComparacionRuta' in df1.columns:
                ruta_comparacion = uuid_data['ComparacionRuta'].value_counts()
                print(f"  Comparacion Ruta:")
                for valor, count in ruta_comparacion.items():
                    print(f"    - {valor}: {count} registros")
    print()

    # =========================================================================
    # ANÁLISIS 2: Órdenes extraídas (Hoja 2)
    # =========================================================================
    print("=" * 80)
    print("ANALISIS 2: ORDENES EXTRAIDAS DEL JSON")
    print("=" * 80)
    print()

    df2 = pd.read_excel(EXCEL_FILE, sheet_name=1)
    print(f"Total de registros: {len(df2)}")
    print()

    if 'Uuid' in df2.columns and 'PrimeraOrden' in df2.columns:
        print("Ordenes de Compra por UUID:")
        for uuid in df2['Uuid'].unique():
            uuid_data = df2[df2['Uuid'] == uuid]
            ordenes_unicas = uuid_data['PrimeraOrden'].unique()
            print(f"\nUUID: {uuid}")
            print(f"  Ordenes de Compra: {list(ordenes_unicas)}")
            print(f"  Total de registros: {len(uuid_data)}")
    print()

    # =========================================================================
    # ANÁLISIS 3: RESUMEN POR UUID (LA MÁS IMPORTANTE)
    # =========================================================================
    print("=" * 80)
    print("ANALISIS 3: RESUMEN POR UUID [DIAGNOSTICO CRITICO]")
    print("=" * 80)
    print()

    df3 = pd.read_excel(EXCEL_FILE, sheet_name=2)
    print(f"Total de UUIDs duplicados: {len(df3)}")
    print()

    # Mostrar todas las columnas y valores
    for idx, row in df3.iterrows():
        print(f"\n{'='*80}")
        print(f"UUID {idx+1}: {row['Uuid']}")
        print(f"{'='*80}")

        for col in df3.columns:
            if col != 'Uuid':
                valor = row[col]
                print(f"  {col}: {valor}")

        # DIAGNÓSTICO CRÍTICO
        if 'Diagnostico' in df3.columns:
            print(f"\n  >> DIAGNOSTICO: {row['Diagnostico']}")

        # Análisis adicional
        if 'DiferenciaMilisegundos' in df3.columns:
            ms = row['DiferenciaMilisegundos']
            if ms < 100:
                print(f"  >> TIPO: RACE CONDITION (< 100ms)")
            elif row.get('DiferenciaSegundos', 0) > 5:
                print(f"  >> TIPO: REINTENTOS (> 5 segundos)")
            else:
                print(f"  >> TIPO: INDETERMINADO")

        # Verificar si son archivos iguales o diferentes
        if 'RutasDistintas' in df3.columns:
            if row['RutasDistintas'] == 1:
                print(f"  >> ARCHIVOS: MISMO ARCHIVO ({row['RutasDistintas']} ruta)")
            else:
                print(f"  >> ARCHIVOS: ARCHIVOS DIFERENTES ({row['RutasDistintas']} rutas)")

        if 'JSONsDistintos' in df3.columns:
            if row['JSONsDistintos'] == 1:
                print(f"  >> JSON: MISMO JSON ({row['JSONsDistintos']} version)")
            else:
                print(f"  >> JSON: JSONS DIFERENTES ({row['JSONsDistintos']} versiones)")

    print()

    # =========================================================================
    # ANÁLISIS 4: Comparación de archivos (Hoja 4)
    # =========================================================================
    print("=" * 80)
    print("ANALISIS 4: COMPARACION DE ARCHIVOS")
    print("=" * 80)
    print()

    df4 = pd.read_excel(EXCEL_FILE, sheet_name=3)
    print(f"Total de registros: {len(df4)}")
    print()

    if 'Uuid' in df4.columns:
        print("Comparacion de archivos por UUID:")
        for uuid in df4['Uuid'].unique():
            uuid_data = df4[df4['Uuid'] == uuid]
            print(f"\nUUID: {uuid}")

            if 'ComparacionArchivo' in df4.columns:
                archivo_comp = uuid_data['ComparacionArchivo'].value_counts()
                print(f"  Comparacion de archivos:")
                for valor, count in archivo_comp.items():
                    print(f"    - {valor}: {count} registros")

            if 'NombreArchivoXML' in df4.columns:
                archivos_unicos = uuid_data['NombreArchivoXML'].unique()
                print(f"  Archivos unicos: {len(archivos_unicos)}")
                for i, archivo in enumerate(archivos_unicos[:3], 1):  # Mostrar max 3
                    print(f"    {i}. {archivo}")
    print()

    # =========================================================================
    # DIAGNÓSTICO CONSOLIDADO
    # =========================================================================
    print("=" * 80)
    print("DIAGNOSTICO CONSOLIDADO")
    print("=" * 80)
    print()

    # Contar escenarios
    race_conditions = 0
    reintentos = 0
    indeterminados = 0

    if 'Diagnostico' in df3.columns:
        for diag in df3['Diagnostico']:
            if 'CONCURRENCIA' in str(diag):
                race_conditions += 1
            elif 'REINTENTOS' in str(diag):
                reintentos += 1
            else:
                indeterminados += 1

    print(f"RACE CONDITIONS (< 100ms): {race_conditions} UUIDs")
    print(f"REINTENTOS LEGITIMOS (> 5s): {reintentos} UUIDs")
    print(f"INDETERMINADOS: {indeterminados} UUIDs")
    print()

    # Conclusión
    print("=" * 80)
    print("CONCLUSION")
    print("=" * 80)
    print()

    if race_conditions > reintentos:
        print("TIPO PREDOMINANTE: RACE CONDITION (Concurrencia)")
        print("CAUSA: Múltiples clicks simultáneos del mismo usuario")
        print("SOLUCION: sp_getapplock es la solución correcta")
        print()
        print("ACCION RECOMENDADA:")
        print("  1. Ejecutar DEPLOYMENT_FIX_APPLOCK.sql en producción")
        print("  2. Esto prevendrá futuros duplicados por race condition")
    elif reintentos > race_conditions:
        print("TIPO PREDOMINANTE: REINTENTOS LEGITIMOS")
        print("CAUSA: Usuario reintenta tras error de SAP")
        print("PROBLEMA: SP UPSERT debería hacer UPDATE pero está haciendo INSERT")
        print()
        print("ACCION RECOMENDADA:")
        print("  1. Investigar por qué UPSERT no detecta UUID existente")
        print("  2. Revisar la lógica de verificación del UUID")
        print("  3. sp_getapplock ayudaría pero no resuelve el problema raíz")
    else:
        print("TIPO: MIXTO O INDETERMINADO")
        print("ACCION RECOMENDADA:")
        print("  1. Ejecutar sp_getapplock para prevenir race conditions")
        print("  2. Monitorear si continúan duplicados después del fix")
        print("  3. Investigar casos de reintentos si persisten")

    print()

    # Guardar resumen
    output_file = r"C:\Users\Cristhian\Documents\Programacion\Portal de Proveedores 3\Problema Facturas Duplicadas\DIAGNOSTICO_DUPLICADOS.txt"
    with open(output_file, 'w', encoding='utf-8') as f:
        f.write("=" * 80 + "\n")
        f.write("DIAGNOSTICO DE DUPLICADOS POST-DEPLOYMENT\n")
        f.write("=" * 80 + "\n\n")

        f.write(f"Race conditions: {race_conditions} UUIDs\n")
        f.write(f"Reintentos legitimos: {reintentos} UUIDs\n")
        f.write(f"Indeterminados: {indeterminados} UUIDs\n\n")

        if race_conditions > reintentos:
            f.write("TIPO PREDOMINANTE: RACE CONDITION\n")
            f.write("SOLUCION: sp_getapplock\n")
        elif reintentos > race_conditions:
            f.write("TIPO PREDOMINANTE: REINTENTOS LEGITIMOS\n")
            f.write("SOLUCION: Investigar por qué UPSERT no funciona\n")

    print(f"[OK] Diagnostico guardado en: {os.path.basename(output_file)}")
    print()

if __name__ == "__main__":
    main()
