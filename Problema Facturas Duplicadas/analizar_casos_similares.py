import pandas as pd
import sys

# Leer el archivo Excel
try:
    df = pd.read_excel('Casos Similares.xlsx')

    print("=" * 80)
    print("ANÁLISIS DE CASOS SIMILARES")
    print("=" * 80)
    print()

    # Mostrar información general
    print(f"Total de registros: {len(df)}")
    print(f"Columnas: {', '.join(df.columns.tolist())}")
    print()

    # Mostrar primeras filas
    print("=" * 80)
    print("PRIMERAS 20 FILAS:")
    print("=" * 80)
    print(df.head(20).to_string(index=False))
    print()

    # Estadísticas por patrón (si existe columna Patron)
    if 'Patron' in df.columns:
        print("=" * 80)
        print("DISTRIBUCIÓN POR PATRÓN:")
        print("=" * 80)
        patron_stats = df.groupby('Patron').agg({
            'Uuid': 'count',
            'TotalRegistros': 'sum',
            'ConSAP': 'sum',
            'IntentosEnProceso': 'sum',
            'ExitosArchivados': 'sum'
        }).rename(columns={'Uuid': 'CantidadUUIDs'})
        print(patron_stats.to_string())
        print()

    # Estadísticas generales
    print("=" * 80)
    print("ESTADÍSTICAS GENERALES:")
    print("=" * 80)
    print(f"Total UUIDs analizados: {len(df)}")

    if 'TotalRegistros' in df.columns:
        print(f"Total de registros duplicados: {df['TotalRegistros'].sum()}")
        print(f"Registros duplicados a eliminar: {df['TotalRegistros'].sum() - len(df)}")

    if 'ConSAP' in df.columns:
        print(f"UUIDs con al menos 1 en SAP: {(df['ConSAP'] > 0).sum()}")
        print(f"UUIDs sin ninguno en SAP: {(df['ConSAP'] == 0).sum()}")
        print(f"Total registros con DocumentoIdSAP: {df['ConSAP'].sum()}")

    if 'IntentosEnProceso' in df.columns:
        print(f"Total archivos en carpeta EnProceso: {df['IntentosEnProceso'].sum()}")

    if 'ExitosArchivados' in df.columns:
        print(f"Total archivos archivados (2025/X): {df['ExitosArchivados'].sum()}")

    print()

    # Casos específicos del patrón encontrado
    if 'Patron' in df.columns:
        patron_objetivo = df[df['Patron'].str.contains('Reintentos \+ 1 éxito', na=False)]
        if len(patron_objetivo) > 0:
            print("=" * 80)
            print("CASOS CON PATRÓN 'Reintentos + 1 éxito' (como el ejemplo):")
            print("=" * 80)
            print(f"Total UUIDs con este patrón: {len(patron_objetivo)}")
            print(f"Total registros: {patron_objetivo['TotalRegistros'].sum()}")
            print(f"Registros a eliminar: {patron_objetivo['IntentosEnProceso'].sum()}")
            print(f"Registros a mantener: {patron_objetivo['ExitosArchivados'].sum()}")
            print()
            print("Primeros 10 casos:")
            print(patron_objetivo.head(10).to_string(index=False))
            print()

    # Exportar a CSV para facilitar lectura
    csv_path = 'Casos_Similares_analisis.csv'
    df.to_csv(csv_path, index=False, encoding='utf-8-sig')
    print(f"✅ Archivo CSV exportado: {csv_path}")

except FileNotFoundError:
    print("❌ ERROR: No se encontró el archivo 'Casos Similares.xlsx'")
    print("   Verifica que el archivo esté en el directorio actual")
    sys.exit(1)
except Exception as e:
    print(f"❌ ERROR al procesar el archivo: {str(e)}")
    import traceback
    traceback.print_exc()
    sys.exit(1)
