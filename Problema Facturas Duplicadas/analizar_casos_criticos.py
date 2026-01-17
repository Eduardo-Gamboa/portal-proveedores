import pandas as pd
import json

# Leer el Excel
df = pd.read_excel('Casos criticos.xlsx')

# Convertir DocsDistintos a numérico
df['DocsDistintos'] = pd.to_numeric(df['DocsDistintos'], errors='coerce')

print("="*80)
print("ANÁLISIS DE CASOS CRÍTICOS - MÚLTIPLES DOCUMENTOS EN SAP")
print("="*80)

# Filtrar solo los casos críticos (DocsDistintos > 1)
df_criticos = df[df['DocsDistintos'] > 1].copy()

print(f"\nTotal de UUIDs en el archivo: {len(df)}")
print(f"UUIDs con MÚLTIPLES documentos en SAP: {len(df_criticos)}")
print(f"Porcentaje de casos críticos: {len(df_criticos)/len(df)*100:.2f}%")

if len(df_criticos) == 0:
    print("\n[OK] EXCELENTE! No hay casos criticos con multiples documentos en SAP")
    print("Todos los UUIDs tienen solo 1 documento en SAP como deberia ser.")
else:
    print("\n" + "="*80)
    print("CASOS CRÍTICOS IDENTIFICADOS")
    print("="*80)

    # Ordenar por cantidad de documentos
    df_criticos = df_criticos.sort_values('DocsDistintos', ascending=False)

    # Recolectar todas las OCs
    todas_ocs = set()

    for idx, row in df_criticos.iterrows():
        print(f"\n{'='*80}")
        print(f"CASO #{idx+1}")
        print(f"{'='*80}")
        print(f"UUID: {row['Uuid']}")
        print(f"Documentos SAP DISTINTOS: {int(row['DocsDistintos'])} [CRITICO]")
        print(f"Lista DocumentoIdSAP: {row['ListaDocsSAP']}")
        print(f"Archivo XML: {row['RutaXml']}")

        # Extraer órdenes de compra
        if pd.notna(row['JsonNoOrdenes']):
            try:
                ordenes = json.loads(row['JsonNoOrdenes'])
                if isinstance(ordenes, list) and len(ordenes) > 0:
                    ocs = [o.get('NoOrden', 'N/A') for o in ordenes]
                    print(f"\nÓRDENES DE COMPRA: {', '.join(ocs)}")

                    # Agregar al set de OCs únicas
                    for oc in ocs:
                        if oc != 'N/A':
                            todas_ocs.add(oc)
                else:
                    print(f"\nÓRDENES DE COMPRA: [JSON vacío o inválido]")
            except Exception as e:
                print(f"\nÓRDENES DE COMPRA: Error parseando - {str(e)[:80]}")
        else:
            print(f"\nÓRDENES DE COMPRA: No disponible")

        # Calcular documentos a eliminar
        docs_a_eliminar = int(row['DocsDistintos']) - 1
        print(f"\n[!] ACCION REQUERIDA:")
        print(f"   - Mantener: 1 documento (el primero)")
        print(f"   - ELIMINAR: {docs_a_eliminar} documento(s) en SAP MIRO")

    # Resumen final
    print("\n" + "="*80)
    print("RESUMEN DE LIMPIEZA REQUERIDA")
    print("="*80)

    total_docs_eliminar = df_criticos['DocsDistintos'].sum() - len(df_criticos)

    print(f"\nTotal UUIDs afectados: {len(df_criticos)}")
    print(f"Total documentos a ELIMINAR en SAP: {total_docs_eliminar}")
    print(f"\nDistribución de casos:")
    dist = df_criticos['DocsDistintos'].value_counts().sort_index()
    for num_docs, count in dist.items():
        print(f"  {num_docs} documentos: {count} UUIDs ({count * (num_docs-1)} docs a eliminar)")

    print("\n" + "="*80)
    print("ÓRDENES DE COMPRA AFECTADAS")
    print("="*80)
    print(f"\nTotal de OCs únicas: {len(todas_ocs)}")
    if len(todas_ocs) > 0:
        print(f"\nListado de OCs:")
        for oc in sorted(todas_ocs):
            print(f"  • {oc}")

    # Guardar resultados
    print("\n" + "="*80)
    print("EXPORTANDO RESULTADOS")
    print("="*80)

    # Crear Excel con los casos críticos
    output_file = 'CASOS_CRITICOS_DETALLADO.xlsx'

    with pd.ExcelWriter(output_file, engine='openpyxl') as writer:
        df_criticos.to_excel(writer, sheet_name='Casos_Criticos', index=False)

        # Crear hoja de resumen
        resumen = pd.DataFrame({
            'Métrica': [
                'Total UUIDs en archivo',
                'UUIDs con múltiples docs SAP',
                'Total documentos a eliminar',
                'OCs únicas afectadas'
            ],
            'Valor': [
                len(df),
                len(df_criticos),
                total_docs_eliminar,
                len(todas_ocs)
            ]
        })
        resumen.to_excel(writer, sheet_name='Resumen', index=False)

        # Crear hoja de OCs
        if len(todas_ocs) > 0:
            ocs_df = pd.DataFrame({
                'Orden_de_Compra': sorted(todas_ocs)
            })
            ocs_df.to_excel(writer, sheet_name='Ordenes_Afectadas', index=False)

    print(f"\n[OK] Archivo exportado: {output_file}")
    print(f"   - Hoja 'Casos_Criticos': {len(df_criticos)} UUIDs")
    print(f"   - Hoja 'Resumen': Metricas clave")
    print(f"   - Hoja 'Ordenes_Afectadas': {len(todas_ocs)} OCs")

print("\n" + "="*80)
print("ANÁLISIS COMPLETADO")
print("="*80)
