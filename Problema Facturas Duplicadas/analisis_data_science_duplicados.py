#!/usr/bin/env python3
"""
Análisis Profundo de Duplicados - Data Science
Fecha: 2025-10-30
Objetivo: Análisis exhaustivo de duplicados como Data Scientist
"""

import pandas as pd
import numpy as np
from datetime import datetime, timedelta
import json

# Configuración
EXCEL_FILE = r"C:\Users\Cristhian\Documents\Programacion\Portal de Proveedores 3\Problema Facturas Duplicadas\Duplicados.xlsx"
OUTPUT_DIR = r"C:\Users\Cristhian\Documents\Programacion\Portal de Proveedores 3\Problema Facturas Duplicadas"

def print_section(title):
    """Imprime sección con formato"""
    print("\n" + "=" * 100)
    print(f"  {title}")
    print("=" * 100)

def print_subsection(title):
    """Imprime subsección con formato"""
    print(f"\n--- {title} ---")

def main():
    print_section("ANÁLISIS PROFUNDO DE DUPLICADOS - DATA SCIENCE")
    print(f"\nFecha: {datetime.now()}")
    print(f"Archivo: {EXCEL_FILE}")

    # =============================================
    # CARGA DE DATOS
    # =============================================
    print_section("1. CARGA Y EXPLORACIÓN INICIAL DE DATOS")

    df = pd.read_excel(EXCEL_FILE)
    print(f"\n[OK] Dataset cargado: {len(df)} registros, {len(df.columns)} columnas")

    print_subsection("1.1 Estructura del Dataset")
    print(f"\nColumnas disponibles:")
    for i, col in enumerate(df.columns, 1):
        dtype = df[col].dtype
        nulls = df[col].isnull().sum()
        print(f"  {i:2d}. {col:30s} | Tipo: {str(dtype):10s} | Nulls: {nulls:5d}")

    print_subsection("1.2 Primeras 5 Filas (Muestra)")
    print(df.head())

    print_subsection("1.3 Estadísticas Descriptivas Básicas")
    print(df.describe(include='all'))

    # =============================================
    # ANÁLISIS DE DUPLICADOS POR UUID
    # =============================================
    print_section("2. ANÁLISIS DE DUPLICADOS POR UUID")

    # Agrupar por UUID
    uuid_stats = df.groupby('Uuid').agg({
        'Id': ['count', 'min', 'max', list],
        'DocumentoIdSAP': lambda x: x.notna().sum(),
        'FechaCompracion': ['min', 'max'],
        'JsonNoOrdenes': 'first',
        'RutaXml': 'nunique'
    }).reset_index()

    uuid_stats.columns = ['Uuid', 'TotalDuplicados', 'IdMin', 'IdMax', 'ListaIds',
                          'ConDocumentoSAP', 'PrimeraFecha', 'UltimaFecha',
                          'PrimerJSON', 'RutasDistintas']

    # Calcular diferencia de tiempo
    uuid_stats['DiferenciaSegundos'] = (
        pd.to_datetime(uuid_stats['UltimaFecha']) -
        pd.to_datetime(uuid_stats['PrimeraFecha'])
    ).dt.total_seconds()

    print_subsection("2.1 Distribución de Duplicados")
    duplicados_dist = uuid_stats['TotalDuplicados'].value_counts().sort_index()
    print(f"\nUUIDs por cantidad de duplicados:")
    for num_dup, cantidad in duplicados_dist.items():
        total_registros = num_dup * cantidad
        print(f"  {num_dup:3d} duplicados: {cantidad:4d} UUIDs ({total_registros:5d} registros totales)")

    print(f"\nTotal UUIDs únicos con duplicados: {len(uuid_stats)}")
    print(f"Total registros duplicados: {len(df)}")

    print_subsection("2.2 Top 10 UUIDs con Más Duplicados")
    top_duplicados = uuid_stats.nlargest(10, 'TotalDuplicados')
    for idx, row in top_duplicados.iterrows():
        print(f"\n  UUID: {row['Uuid']}")
        print(f"    Duplicados: {row['TotalDuplicados']}")
        print(f"    IDs: {row['ListaIds']}")
        print(f"    Diferencia: {row['DiferenciaSegundos']:.2f} segundos")
        print(f"    Con SAP: {row['ConDocumentoSAP']}/{row['TotalDuplicados']}")
        print(f"    Rutas distintas: {row['RutasDistintas']}")

    # =============================================
    # ANÁLISIS CRÍTICO: DOCUMENTOS QUE LLEGARON A SAP
    # =============================================
    print_section("3. ANÁLISIS CRÍTICO: DUPLICADOS QUE LLEGARON A SAP")

    # Identificar UUIDs donde al menos 1 tiene DocumentoIdSAP
    uuid_con_sap = uuid_stats[uuid_stats['ConDocumentoSAP'] > 0]

    print_subsection("3.1 UUIDs con Documentos en SAP")
    print(f"\nTotal UUIDs con al menos 1 documento en SAP: {len(uuid_con_sap)}")
    print(f"Porcentaje: {len(uuid_con_sap)/len(uuid_stats)*100:.2f}%")

    # Casos críticos: Múltiples documentos SAP del mismo UUID
    uuid_multiples_sap = uuid_con_sap[uuid_con_sap['ConDocumentoSAP'] > 1]

    print_subsection("3.2 CASOS CRÍTICOS: Múltiples Documentos SAP del Mismo UUID")
    print(f"\nUUIDs con 2+ documentos en SAP: {len(uuid_multiples_sap)}")

    if len(uuid_multiples_sap) > 0:
        print("\nDETALLE DE CASOS CRÍTICOS:")
        for idx, row in uuid_multiples_sap.iterrows():
            print(f"\n  [CRÍTICO] UUID: {row['Uuid']}")
            print(f"    Total duplicados: {row['TotalDuplicados']}")
            print(f"    Con SAP: {row['ConDocumentoSAP']} (¡MÚLTIPLES DOCUMENTOS EN SAP!)")
            print(f"    Sin SAP: {row['TotalDuplicados'] - row['ConDocumentoSAP']}")
            print(f"    IDs: {row['ListaIds']}")

            # Obtener detalles de documentos SAP
            uuid_records = df[df['Uuid'] == row['Uuid']]
            sap_docs = uuid_records[uuid_records['DocumentoIdSAP'].notna()]
            print(f"    Documentos SAP:")
            for _, rec in sap_docs.iterrows():
                print(f"      - Id: {rec['Id']} | SAP: {rec['DocumentoIdSAP']} | Fecha: {rec['FechaCompracion']}")
    else:
        print("\n  [OK] No hay UUIDs con múltiples documentos SAP")

    # UUIDs donde solo 1 llegó a SAP (esperado)
    uuid_uno_sap = uuid_con_sap[uuid_con_sap['ConDocumentoSAP'] == 1]
    print_subsection("3.3 UUIDs donde Solo 1 Llegó a SAP (Comportamiento Esperado)")
    print(f"\nTotal: {len(uuid_uno_sap)} UUIDs")
    print(f"Promedio de duplicados por UUID: {uuid_uno_sap['TotalDuplicados'].mean():.2f}")

    # =============================================
    # ANÁLISIS TEMPORAL
    # =============================================
    print_section("4. ANÁLISIS TEMPORAL DE DUPLICADOS")

    # Convertir fechas
    df['FechaCompracion'] = pd.to_datetime(df['FechaCompracion'])
    df['Fecha'] = df['FechaCompracion'].dt.date
    df['Hora'] = df['FechaCompracion'].dt.hour
    df['DiaSemana'] = df['FechaCompracion'].dt.day_name()
    df['Mes'] = df['FechaCompracion'].dt.to_period('M')

    print_subsection("4.1 Duplicados por Día")
    duplicados_por_dia = df.groupby('Fecha').agg({
        'Uuid': 'nunique',
        'Id': 'count'
    }).rename(columns={'Uuid': 'UUIDs_Unicos', 'Id': 'Total_Registros'})
    duplicados_por_dia['Promedio_Dup_Por_UUID'] = (
        duplicados_por_dia['Total_Registros'] / duplicados_por_dia['UUIDs_Unicos']
    )

    print("\nTop 10 días con más duplicados:")
    top_dias = duplicados_por_dia.nlargest(10, 'Total_Registros')
    for fecha, row in top_dias.iterrows():
        print(f"  {fecha}: {int(row['Total_Registros']):4d} registros | "
              f"{int(row['UUIDs_Unicos']):3d} UUIDs | "
              f"Promedio: {row['Promedio_Dup_Por_UUID']:.2f} dup/UUID")

    print_subsection("4.2 Duplicados por Hora del Día")
    duplicados_por_hora = df.groupby('Hora').size().sort_index()
    print("\nDistribución por hora:")
    for hora, count in duplicados_por_hora.items():
        bar = '#' * int(count / 20)
        print(f"  {int(hora):02d}:00 - {int(hora):02d}:59 | {count:4d} registros | {bar}")

    print_subsection("4.3 Duplicados por Día de la Semana")
    duplicados_por_dia_semana = df.groupby('DiaSemana').size()
    orden_dias = ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday']
    dias_es = ['Lunes', 'Martes', 'Miércoles', 'Jueves', 'Viernes', 'Sábado', 'Domingo']

    print("\nDistribución por día de la semana:")
    for dia_en, dia_es in zip(orden_dias, dias_es):
        if dia_en in duplicados_por_dia_semana.index:
            count = duplicados_por_dia_semana[dia_en]
            pct = count / len(df) * 100
            bar = '#' * int(count / 30)
            print(f"  {dia_es:12s} | {count:4d} registros ({pct:5.2f}%) | {bar}")

    print_subsection("4.4 Duplicados por Mes")
    duplicados_por_mes = df.groupby('Mes').size().sort_index()
    print("\nDistribución por mes:")
    for mes, count in duplicados_por_mes.items():
        print(f"  {mes}: {count:4d} registros")

    # =============================================
    # ANÁLISIS DE TIEMPO ENTRE DUPLICADOS
    # =============================================
    print_section("5. ANÁLISIS DE TIEMPO ENTRE DUPLICADOS")

    print_subsection("5.1 Clasificación por Diferencia de Tiempo")

    # Clasificar por tiempo
    def clasificar_tiempo(segundos):
        if segundos == 0:
            return '0seg (Simultáneo)'
        elif segundos < 5:
            return '1-4seg (Muy Rápido)'
        elif segundos < 60:
            return '5-59seg (Rápido)'
        elif segundos < 3600:
            return '1-59min (Normal)'
        elif segundos < 86400:
            return '1-23hrs (Largo)'
        else:
            return '1+ días (Muy Largo)'

    uuid_stats['Clasificacion'] = uuid_stats['DiferenciaSegundos'].apply(clasificar_tiempo)

    clasificacion_dist = uuid_stats['Clasificacion'].value_counts()
    print("\nUUIDs por clasificación temporal:")
    for clase, count in clasificacion_dist.items():
        pct = count / len(uuid_stats) * 100
        print(f"  {clase:25s}: {count:4d} UUIDs ({pct:5.2f}%)")

    # Race conditions (0 segundos)
    race_conditions = uuid_stats[uuid_stats['DiferenciaSegundos'] == 0]
    print_subsection("5.2 Race Conditions (0 segundos de diferencia)")
    print(f"\nTotal UUIDs con race condition: {len(race_conditions)}")
    print(f"Porcentaje: {len(race_conditions)/len(uuid_stats)*100:.2f}%")

    if len(race_conditions) > 0:
        print("\nDetalle de race conditions:")
        for idx, row in race_conditions.iterrows():
            print(f"  UUID: {row['Uuid']}")
            print(f"    Duplicados: {row['TotalDuplicados']}")
            print(f"    Con SAP: {row['ConDocumentoSAP']}")
            print(f"    Rutas distintas: {row['RutasDistintas']}")

    # =============================================
    # ANÁLISIS DE PROVEEDORES
    # =============================================
    print_section("6. ANÁLISIS POR PROVEEDOR")

    print_subsection("6.1 Extracción de Proveedores del JSON")

    # Función para extraer proveedor del JSON
    def extraer_proveedor(json_str):
        try:
            if pd.isna(json_str):
                return 'N/A'
            data = json.loads(json_str)
            if isinstance(data, list) and len(data) > 0:
                return data[0].get('Proveedor', 'N/A')
            elif isinstance(data, dict):
                return data.get('Proveedor', 'N/A')
            return 'N/A'
        except:
            return 'ERROR'

    df['Proveedor'] = df['JsonNoOrdenes'].apply(extraer_proveedor)

    print_subsection("6.2 Top 20 Proveedores con Más Duplicados")
    proveedores_dup = df.groupby('Proveedor').agg({
        'Uuid': 'nunique',
        'Id': 'count',
        'DocumentoIdSAP': lambda x: x.notna().sum()
    }).rename(columns={
        'Uuid': 'UUIDs_Unicos',
        'Id': 'Total_Registros',
        'DocumentoIdSAP': 'Con_SAP'
    })
    proveedores_dup['Promedio_Dup'] = (
        proveedores_dup['Total_Registros'] / proveedores_dup['UUIDs_Unicos']
    )

    top_proveedores = proveedores_dup.nlargest(20, 'Total_Registros')
    print("\nTop 20 proveedores:")
    print(f"\n{'Proveedor':30s} | {'Registros':9s} | {'UUIDs':6s} | {'Con SAP':7s} | {'Prom Dup':8s}")
    print("-" * 80)
    for proveedor, row in top_proveedores.iterrows():
        print(f"{str(proveedor)[:30]:30s} | {int(row['Total_Registros']):9d} | "
              f"{int(row['UUIDs_Unicos']):6d} | {int(row['Con_SAP']):7d} | "
              f"{row['Promedio_Dup']:8.2f}")

    # =============================================
    # ANÁLISIS DE ÓRDENES DE COMPRA
    # =============================================
    print_section("7. ANÁLISIS DE ÓRDENES DE COMPRA")

    print_subsection("7.1 Extracción de Órdenes del JSON")

    # Función para extraer órdenes
    def extraer_ordenes(json_str):
        try:
            if pd.isna(json_str):
                return []
            data = json.loads(json_str)
            if isinstance(data, list):
                return [item.get('NoOrden', 'N/A') for item in data]
            return []
        except:
            return []

    df['Ordenes'] = df['JsonNoOrdenes'].apply(extraer_ordenes)
    df['NumeroOrdenes'] = df['Ordenes'].apply(len)

    print("\nDistribución por número de órdenes:")
    orden_dist = df['NumeroOrdenes'].value_counts().sort_index()
    for num, count in orden_dist.items():
        pct = count / len(df) * 100
        print(f"  {num} orden(es): {count:4d} registros ({pct:5.2f}%)")

    # Top órdenes con más duplicados
    all_orders = []
    for idx, row in df.iterrows():
        for orden in row['Ordenes']:
            all_orders.append({
                'Orden': orden,
                'Uuid': row['Uuid'],
                'Id': row['Id'],
                'Proveedor': row['Proveedor']
            })

    df_ordenes = pd.DataFrame(all_orders)
    ordenes_dup = df_ordenes.groupby('Orden').agg({
        'Uuid': 'nunique',
        'Id': 'count'
    }).rename(columns={'Uuid': 'UUIDs_Unicos', 'Id': 'Total_Registros'})

    print_subsection("7.2 Top 15 Órdenes con Más Duplicados")
    top_ordenes = ordenes_dup.nlargest(15, 'Total_Registros')
    print("\nTop 15 órdenes:")
    for orden, row in top_ordenes.iterrows():
        print(f"  {orden}: {int(row['Total_Registros']):4d} registros | {int(row['UUIDs_Unicos']):3d} UUIDs únicos")

    # =============================================
    # ANÁLISIS DE RUTAS DE ARCHIVOS
    # =============================================
    print_section("8. ANÁLISIS DE RUTAS DE ARCHIVOS")

    print_subsection("8.1 Archivos con Mismo Nombre (Mismo XML Cargado Múltiples Veces)")

    # Extraer nombre de archivo
    df['NombreArchivo'] = df['RutaXml'].str.split('\\').str[-1]

    archivos_dup = df.groupby('NombreArchivo').agg({
        'Uuid': 'nunique',
        'Id': 'count'
    }).rename(columns={'Uuid': 'UUIDs_Unicos', 'Id': 'Total_Registros'})

    # Archivos cargados múltiples veces
    archivos_multiples = archivos_dup[archivos_dup['Total_Registros'] > 1]

    print(f"\nTotal archivos únicos: {len(archivos_dup)}")
    print(f"Archivos cargados múltiples veces: {len(archivos_multiples)}")

    print("\nTop 10 archivos más duplicados:")
    top_archivos = archivos_multiples.nlargest(10, 'Total_Registros')
    for archivo, row in top_archivos.iterrows():
        print(f"  {archivo}: {int(row['Total_Registros']):3d} registros | {int(row['UUIDs_Unicos']):3d} UUIDs")

    # =============================================
    # PATRONES Y CORRELACIONES
    # =============================================
    print_section("9. PATRONES Y CORRELACIONES")

    print_subsection("9.1 Correlación: Tiempo vs Rutas Distintas")

    # Agrupar por clasificación de tiempo
    tiempo_rutas = uuid_stats.groupby('Clasificacion').agg({
        'RutasDistintas': 'mean',
        'Uuid': 'count'
    }).rename(columns={'Uuid': 'Cantidad'})

    print("\nPromedio de rutas distintas por clasificación temporal:")
    for clase, row in tiempo_rutas.iterrows():
        print(f"  {clase:25s}: {row['RutasDistintas']:.2f} rutas distintas (n={row['Cantidad']})")

    print_subsection("9.2 Correlación: Proveedor vs Tipo de Duplicado")

    # Merge para obtener clasificación por registro
    df_merged = df.merge(
        uuid_stats[['Uuid', 'Clasificacion', 'TotalDuplicados']],
        on='Uuid',
        how='left'
    )

    proveedor_tiempo = df_merged.groupby(['Proveedor', 'Clasificacion']).size().unstack(fill_value=0)

    print("\nTop 5 proveedores - Distribución por tipo de duplicado:")
    top_5_prov = proveedores_dup.nlargest(5, 'Total_Registros').index

    if len(proveedor_tiempo) > 0:
        for prov in top_5_prov:
            if prov in proveedor_tiempo.index:
                print(f"\n  {prov}:")
                total = proveedor_tiempo.loc[prov].sum()
                for clase, count in proveedor_tiempo.loc[prov].items():
                    if count > 0:
                        pct = count / total * 100
                        print(f"    {clase:25s}: {count:4d} ({pct:5.2f}%)")

    # =============================================
    # IDENTIFICAR CASOS ÚNICOS
    # =============================================
    print_section("10. IDENTIFICACIÓN DE CASOS ÚNICOS")

    print_subsection("10.1 Casos por Tipo")

    # Definir casos
    casos = []

    for idx, row in uuid_stats.iterrows():
        caso_tipo = []

        # Race condition
        if row['DiferenciaSegundos'] == 0:
            caso_tipo.append('Race Condition')

        # Mismo archivo
        if row['RutasDistintas'] == 1:
            caso_tipo.append('Mismo Archivo')
        else:
            caso_tipo.append('Archivos Diferentes')

        # Llegó a SAP
        if row['ConDocumentoSAP'] > 0:
            if row['ConDocumentoSAP'] > 1:
                caso_tipo.append('CRÍTICO: Múltiples en SAP')
            else:
                caso_tipo.append('Uno en SAP')
        else:
            caso_tipo.append('Ninguno en SAP')

        # Tipo de diferencia temporal
        if row['DiferenciaSegundos'] < 5:
            tipo_temporal = 'Simultáneo/Muy Rápido'
        elif row['DiferenciaSegundos'] < 60:
            tipo_temporal = 'Rápido (<1min)'
        elif row['DiferenciaSegundos'] < 3600:
            tipo_temporal = 'Normal (<1hr)'
        else:
            tipo_temporal = 'Largo (>1hr)'

        caso_tipo.append(tipo_temporal)

        casos.append(' | '.join(caso_tipo))

    uuid_stats['TipoCaso'] = casos

    # Contar tipos de casos
    tipos_casos = uuid_stats['TipoCaso'].value_counts()

    print(f"\nTotal tipos de casos únicos: {len(tipos_casos)}")
    print("\nTop 15 patrones más comunes:")
    for i, (caso, count) in enumerate(tipos_casos.head(15).items(), 1):
        pct = count / len(uuid_stats) * 100
        print(f"\n  {i:2d}. [{count:3d} UUIDs - {pct:5.2f}%]")
        print(f"      {caso}")

    # =============================================
    # RESUMEN EJECUTIVO
    # =============================================
    print_section("11. RESUMEN EJECUTIVO")

    print_subsection("11.1 Métricas Clave")

    total_registros = len(df)
    total_uuids = len(uuid_stats)
    promedio_dup = total_registros / total_uuids

    print(f"""
Registros Totales:              {total_registros:,}
UUIDs Únicos con Duplicados:    {total_uuids:,}
Promedio Duplicados por UUID:   {promedio_dup:.2f}

Race Conditions (0 seg):        {len(race_conditions):,} UUIDs ({len(race_conditions)/total_uuids*100:.2f}%)
Con Documento SAP:              {len(uuid_con_sap):,} UUIDs ({len(uuid_con_sap)/total_uuids*100:.2f}%)
Múltiples en SAP (CRÍTICO):     {len(uuid_multiples_sap):,} UUIDs ({len(uuid_multiples_sap)/total_uuids*100:.2f}%)

Proveedores Únicos:             {df['Proveedor'].nunique():,}
Órdenes Únicas:                 {df_ordenes['Orden'].nunique():,}
Archivos Únicos:                {df['NombreArchivo'].nunique():,}
    """)

    print_subsection("11.2 Principales Hallazgos")

    hallazgos = []

    # Hallazgo 1: Race conditions
    if len(race_conditions) > 0:
        pct_race = len(race_conditions) / total_uuids * 100
        hallazgos.append(
            f"[1] RACE CONDITIONS: {len(race_conditions)} UUIDs ({pct_race:.2f}%) con diferencia de 0 segundos\n"
            f"    Indica clicks simultáneos o múltiples peticiones HTTP concurrentes"
        )

    # Hallazgo 2: Múltiples en SAP
    if len(uuid_multiples_sap) > 0:
        hallazgos.append(
            f"[2] CRÍTICO - MÚLTIPLES EN SAP: {len(uuid_multiples_sap)} UUIDs llegaron a SAP múltiples veces\n"
            f"    Requiere limpieza manual en SAP para eliminar documentos duplicados"
        )

    # Hallazgo 3: Proveedor más afectado
    top_prov = top_proveedores.index[0]
    top_prov_registros = top_proveedores.iloc[0]['Total_Registros']
    pct_top_prov = top_prov_registros / total_registros * 100
    hallazgos.append(
        f"[3] PROVEEDOR MÁS AFECTADO: {top_prov}\n"
        f"    {top_prov_registros} registros ({pct_top_prov:.2f}% del total)"
    )

    # Hallazgo 4: Hora pico
    hora_pico = duplicados_por_hora.idxmax()
    registros_hora_pico = duplicados_por_hora.max()
    pct_hora_pico = registros_hora_pico / total_registros * 100
    hallazgos.append(
        f"[4] HORA PICO DE DUPLICADOS: {int(hora_pico):02d}:00 - {int(hora_pico):02d}:59\n"
        f"    {registros_hora_pico} registros ({pct_hora_pico:.2f}% del total)"
    )

    # Hallazgo 5: Mismo archivo vs diferentes
    mismo_archivo = len(uuid_stats[uuid_stats['RutasDistintas'] == 1])
    dif_archivos = len(uuid_stats[uuid_stats['RutasDistintas'] > 1])
    pct_mismo = mismo_archivo / total_uuids * 100
    pct_dif = dif_archivos / total_uuids * 100
    hallazgos.append(
        f"[5] ANÁLISIS DE ARCHIVOS:\n"
        f"    Mismo archivo: {mismo_archivo} UUIDs ({pct_mismo:.2f}%) - Probable race condition\n"
        f"    Archivos diferentes: {dif_archivos} UUIDs ({pct_dif:.2f}%) - Probable reintento manual"
    )

    print("\n")
    for hallazgo in hallazgos:
        print(hallazgo)
        print()

    print_subsection("11.3 Recomendaciones")

    recomendaciones = [
        "1. INMEDIATO: Verificar y limpiar los casos CRÍTICOS (múltiples documentos en SAP)",
        "2. TÉCNICO: El fix de sp_getapplock previene race conditions (principal causa)",
        "3. MONITOREO: Enfocar monitoreo en horario pico y proveedores más afectados",
        "4. CAPACITACIÓN: Educar a proveedores sobre no hacer múltiples clicks",
        "5. UX: Agregar feedback visual al hacer click (evitar clicks múltiples)",
        "6. LIMPIEZA: Crear script para limpiar duplicados antiguos (verificar primero si están en SAP)"
    ]

    print("\n")
    for rec in recomendaciones:
        print(f"  {rec}")

    # =============================================
    # GUARDAR RESULTADOS
    # =============================================
    print_section("12. GUARDANDO RESULTADOS DEL ANÁLISIS")

    # Guardar estadísticas por UUID
    output_file = f"{OUTPUT_DIR}\\ANALISIS_DUPLICADOS_DETALLADO.xlsx"

    with pd.ExcelWriter(output_file, engine='openpyxl') as writer:
        uuid_stats.to_excel(writer, sheet_name='Estadisticas_UUID', index=False)
        proveedores_dup.to_excel(writer, sheet_name='Proveedores')
        ordenes_dup.to_excel(writer, sheet_name='Ordenes')
        archivos_dup.to_excel(writer, sheet_name='Archivos')
        duplicados_por_dia.to_excel(writer, sheet_name='Por_Dia')

        # Casos críticos
        if len(uuid_multiples_sap) > 0:
            uuid_multiples_sap.to_excel(writer, sheet_name='CRITICOS_Multiples_SAP', index=False)

    print(f"\n[OK] Archivo guardado: {output_file}")

    # Guardar reporte de texto
    # (El output de consola ya es el reporte)

    print_section("ANÁLISIS COMPLETADO")
    print(f"\nFecha: {datetime.now()}")
    print(f"Tiempo de ejecución: Completado exitosamente")

if __name__ == "__main__":
    main()
