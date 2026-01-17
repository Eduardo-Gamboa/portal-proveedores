import pandas as pd
import json

# Leer el Excel con los casos críticos
df = pd.read_excel('ANALISIS_DUPLICADOS_DETALLADO.xlsx', sheet_name='CRITICOS_Multiples_SAP')

print("="*80)
print("CASOS CRITICOS - MULTIPLES DOCUMENTOS EN SAP")
print("="*80)
print(f"\nTotal de casos criticos: {len(df)}\n")

for idx, row in df.iterrows():
    print(f"\nCASO #{idx+1}:")
    print(f"  UUID: {row['Uuid']}")
    print(f"  Total Duplicados: {int(row['TotalDuplicados'])}")
    print(f"  Con SAP: {int(row['ConDocumentoSAP'])}")
    sin_sap = int(row['TotalDuplicados']) - int(row['ConDocumentoSAP'])
    print(f"  Sin SAP: {sin_sap}")

    # Extraer órdenes de compra del JSON
    if pd.notna(row['PrimerJSON']):
        try:
            ordenes = json.loads(row['PrimerJSON'])
            if isinstance(ordenes, list):
                ocs = [o.get('NoOrden', 'N/A') for o in ordenes]
                print(f"  ORDENES DE COMPRA: {', '.join(ocs)}")
            else:
                print(f"  ORDENES: {ordenes}")
        except Exception as e:
            print(f"  Ordenes: Error parseando JSON - {str(e)}")
    else:
        print(f"  Ordenes: No disponible")

    # Información adicional
    print(f"  IDs Registros: {row['ListaIds']}")
    print(f"  Rutas Distintas: {int(row['RutasDistintas'])}")
    print(f"  Diferencia Tiempo: {row['DiferenciaSegundos']} segundos")
    print(f"  Primera Fecha: {row['PrimeraFecha']}")
    print(f"  Ultima Fecha: {row['UltimaFecha']}")
    print("-"*80)

print("\n" + "="*80)
print("RESUMEN DE ORDENES DE COMPRA AFECTADAS")
print("="*80)

# Recolectar todas las OCs únicas
todas_ocs = set()
for idx, row in df.iterrows():
    if pd.notna(row['PrimerJSON']):
        try:
            ordenes = json.loads(row['PrimerJSON'])
            if isinstance(ordenes, list):
                for o in ordenes:
                    if 'NoOrden' in o:
                        todas_ocs.add(o['NoOrden'])
        except:
            pass

print(f"\nTotal OCs únicas afectadas: {len(todas_ocs)}")
print(f"\nListado de OCs:")
for oc in sorted(todas_ocs):
    print(f"  - {oc}")
