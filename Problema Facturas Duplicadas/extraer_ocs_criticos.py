import pandas as pd
import json

# Leer el archivo de duplicados original para obtener los casos críticos
df_original = pd.read_excel('Duplicados.xlsx')

# Filtrar casos críticos (UUIDs con múltiples documentos en SAP)
uuid_con_multiples_sap = df_original[df_original['DocumentoIdSAP'].notna()].groupby('Uuid').agg({
    'DocumentoIdSAP': 'nunique',
    'Id': 'count'
}).reset_index()

# Filtrar solo los que tienen más de 1 documento SAP distinto
uuid_criticos = uuid_con_multiples_sap[uuid_con_multiples_sap['DocumentoIdSAP'] > 1]['Uuid'].tolist()

print("="*80)
print("CASOS CRÍTICOS - MÚLTIPLES DOCUMENTOS EN SAP")
print("="*80)
print(f"\nTotal de UUIDs críticos: {len(uuid_criticos)}\n")

# Para cada UUID crítico, obtener información
todas_ocs = set()
caso_num = 1

for uuid in uuid_criticos:
    registros = df_original[df_original['Uuid'] == uuid]

    print(f"\nCASO #{caso_num}:")
    print(f"  UUID: {uuid}")
    print(f"  Total Duplicados: {len(registros)}")

    # Contar documentos SAP
    docs_sap = registros['DocumentoIdSAP'].dropna().unique()
    print(f"  Documentos SAP: {len(docs_sap)} documentos distintos")
    print(f"    > {', '.join([str(d) for d in docs_sap])}")

    # Extraer órdenes de compra del primer registro
    primer_registro = registros.iloc[0]
    if pd.notna(primer_registro['JsonNoOrdenes']):
        try:
            ordenes = json.loads(primer_registro['JsonNoOrdenes'])
            if isinstance(ordenes, list):
                ocs = [o.get('NoOrden', 'N/A') for o in ordenes]
                print(f"  ÓRDENES DE COMPRA: {', '.join(ocs)}")
                # Agregar al set de OCs únicas
                for oc in ocs:
                    if oc != 'N/A':
                        todas_ocs.add(oc)
            else:
                print(f"  ÓRDENES: JSON no es lista")
        except Exception as e:
            print(f"  Órdenes: Error parseando JSON - {str(e)[:50]}")
    else:
        print(f"  Órdenes: No disponible")

    # Información de tiempo
    if len(registros) > 1:
        primera_fecha = registros['FechaCompracion'].min()
        ultima_fecha = registros['FechaCompracion'].max()
        diferencia = (ultima_fecha - primera_fecha).total_seconds()
        print(f"  Diferencia Tiempo: {diferencia} segundos")
        print(f"  Primera Fecha: {primera_fecha}")
        print(f"  Última Fecha: {ultima_fecha}")

    print("-"*80)
    caso_num += 1

print("\n" + "="*80)
print("RESUMEN DE ÓRDENES DE COMPRA AFECTADAS")
print("="*80)
print(f"\nTotal OCs únicas afectadas: {len(todas_ocs)}")
print(f"\nListado de OCs:")
for oc in sorted(todas_ocs):
    print(f"  {oc}")

print("\n" + "="*80)
print("ACCIONES REQUERIDAS")
print("="*80)
print(f"""
1. LIMPIEZA URGENTE EN SAP:
   - {len(uuid_criticos)} UUIDs tienen múltiples documentos en SAP
   - Estimado: ~{sum(len(df_original[df_original['Uuid'] == uuid]['DocumentoIdSAP'].dropna().unique()) - 1 for uuid in uuid_criticos)} documentos duplicados a eliminar

2. VERIFICACIÓN POR OC:
   - {len(todas_ocs)} órdenes de compra únicas afectadas
   - Verificar en SAP MIRO que cada OC tenga solo 1 documento de factura

3. PRÓXIMOS PASOS:
   - Contactar al responsable de SAP
   - Preparar script de limpieza
   - Validar documentos antes de eliminar
   - Mantener solo el primer documento de cada UUID
""")
