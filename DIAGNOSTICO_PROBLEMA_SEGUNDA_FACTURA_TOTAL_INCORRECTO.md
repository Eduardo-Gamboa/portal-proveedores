# 🔍 DIAGNÓSTICO: Problema con Total de OC en Segunda Factura

**Fecha**: 06/10/2025
**Branch**: `fix/estado-entregado-facturado-parcial`
**Commit relacionado**: `d3e20ea` - "fix: Habilita checkbox para estado Entregado-Facturado Parcial"

---

## 📋 RESUMEN DEL PROBLEMA

### **Síntomas**
Cuando se intenta cargar una segunda factura para una orden con estado "Entregado-Facturado Parcial":

1. ✅ El checkbox se habilita correctamente (fix ya implementado)
2. ✅ Se permite subir XML y PDF
3. ❌ **El Total de la OC muestra el valor completo de la orden** ($12,014.00 en el ejemplo)
4. ❌ El Total del XML de la segunda factura es solo $6,472.80
5. ❌ El sistema nunca habilita el botón GUARDAR debido a la diferencia de totales

### **Evidencia**
En la pantalla de Comparación de Artículos:
- **Total XML**: $6,472.80 (parte superior)
- **Total Recepción (OC)**: $12,014.00 (incluye líneas ya facturadas + pendientes)
- **Total XML (columna derecha)**: $5,580.00
- **Resultado**: Botón GUARDAR deshabilitado por validación de tolerancia

---

## 🔍 CAUSA RAÍZ IDENTIFICADA

### **Flujo del Problema**

#### 1. **Carga del XML (OrderInvoice.razor.cs:98)**
```csharp
var response = await FileServices.ValidateXmlDocument(xmlFile, Orders);
OrdersDetails = response.ReceiptDetails;
```

#### 2. **Validación del XML (FileServices.cs:287)**
```csharp
var responseDetails = await _sapServices.GetOrderDetailsComparisonData(orders, orders[0].TipoOrden);
```

#### 3. **Obtención de Recepciones (SAPService.cs:275-308)**
```csharp
public async Task<List<SAPReceiptDetail>?> GetOrderDetailsComparisonData(List<SAPOrder> orders, string tipoOrden)
{
    var orderDetails = await GetOrderDetails(orders);
    var receiptDetails = await GetReceiptsDetails(orders, tipoOrden);
    // ... JOIN entre recepciones y órdenes
}
```

#### 4. **PROBLEMA CRÍTICO (SAPService.cs:316-339)**
```csharp
private async Task<List<SAPReceiptDetail>> GetReceiptsDetails(List<SAPOrder> orders, string tipoOrden)
{
    var receiptParams = orders.Select(p => (p.NoOrden, p.Sucursal)).ToList();
    var data = await _receiptsService.GetReceiptDetails(receiptParams);

    // PROBLEMA: Trae TODAS las recepciones de la orden
    // No filtra las que ya fueron facturadas anteriormente
    return data.Data.Result
        .Where(x => x.GoodsMovementType == movementType)
        .Select(MapToReceiptDetail)
        .ToList();
}
```

**✅ CAUSA RAÍZ ENCONTRADA:**
El método `GetReceiptsDetails` trae TODAS las recepciones (goods receipts) de la orden de compra, sin distinguir entre:
- ✅ Recepciones ya facturadas (en la primera factura)
- ❌ Recepciones pendientes de facturar (para la segunda factura)

#### 5. **Cálculo del Total (OrderDetailsInvoice.razor:94)**
```csharp
Total: @String.Format(cultureInfo, formatNumeric, products.Sum(o => o.RecepcionCantidad * o.RecepcionPrecio))
```

Este total incluye TODAS las recepciones, no solo las pendientes.

#### 6. **Validación que Bloquea el Botón GUARDAR (OrderDetailsInvoice.razor.cs:351-355)**
```csharp
if (!EstaDentroToleranciaMenor(subTotalRecepcion, subTotalXML))
{
    errorMessage = $"El total de la comparación {subTotalXML} esta fuera del rango
                    de tolerancia del total de {subTotalRecepcion} de la recepción";
    return;
}
```

**Comparación incorrecta:**
- `subTotalRecepcion` = $12,014.00 (TODAS las recepciones)
- `subTotalXML` = $6,472.80 (solo líneas de segunda factura)
- **Resultado**: Fuera de tolerancia → Botón GUARDAR deshabilitado

---

## 🎯 ESCENARIOS Y ESTADOS

### **Estado "Entregado-Facturado Parcial"**
Se genera cuando una orden tiene:
1. ✅ Líneas ENTREGADAS + FACTURADAS (primera factura procesada)
2. ✅ Líneas ENTREGADAS + NO FACTURADAS (pendientes de segunda factura)
3. ⏳ Líneas NO ENTREGADAS (programadas para después)

### **Ejemplo del Problema**
**Orden de Compra Total: $12,014.00**
- Primera factura (procesada): $5,541.20
- Segunda factura (intentando cargar): $6,472.80
- **Total**: $12,014.00 ✅

**Pero el sistema compara:**
- Recepciones disponibles: $12,014.00 (TODAS, incluyendo las ya facturadas)
- XML segunda factura: $6,472.80
- **Diferencia**: $5,541.20 → Fuera de tolerancia ❌

---

## 📊 ANÁLISIS DE COMPONENTES AFECTADOS

### **1. SAPService.cs:275-339**
**Método**: `GetOrderDetailsComparisonData`
**Problema**: No filtra recepciones ya facturadas
**Impacto**: ⚠️ CRÍTICO

### **2. FileServices.cs:287**
**Método**: `ValidateXmlDocument`
**Problema**: Usa directamente los datos sin filtrado
**Impacto**: ⚠️ CRÍTICO

### **3. OrderDetailsInvoice.razor.cs:86-97**
**Método**: `LoadOrdersDetails`
**Problema**: Agrupa todas las recepciones sin filtrar facturadas
**Impacto**: ⚠️ CRÍTICO

### **4. OrderDetailsInvoice.razor.cs:351-355**
**Método**: `Save` - Validación de tolerancia
**Problema**: Compara total incorrecto vs XML
**Impacto**: ⚠️ CRÍTICO (bloquea guardado)

---

## 💡 SOLUCIONES PROPUESTAS

### **Opción 1: Filtrar Recepciones Ya Facturadas (RECOMENDADA)**

**Implementación:**
1. Consultar la tabla `gcs_Facturas` para obtener facturas previas de la misma orden
2. Del JSON guardado en `NoOrdenes`, extraer las recepciones ya facturadas
3. En `GetReceiptsDetails`, excluir las recepciones que ya están en facturas exitosas
4. Pasar solo las recepciones pendientes a la pantalla de comparación

**Ventajas:**
- ✅ Solución precisa y correcta
- ✅ Maneja múltiples facturas (2da, 3ra, 4ta, etc.)
- ✅ Evita duplicados en SAP

**Desventajas:**
- ⚠️ Requiere consulta adicional a BD local
- ⚠️ Más complejo de implementar

**Archivos a modificar:**
- `SAPService.cs` - Método `GetReceiptsDetails`
- Nuevo método en `OrderServices.cs` para consultar facturas previas
- Posible nuevo SP o query para filtrar recepciones ya facturadas

---

### **Opción 2: Validación por Línea Individual (ALTERNATIVA)**

**Implementación:**
1. En lugar de validar total vs total, validar cada línea individualmente
2. Permitir al usuario seleccionar manualmente qué recepciones facturar
3. Validar tolerancia por línea, no por total

**Ventajas:**
- ✅ Más flexible
- ✅ Usuario tiene control total

**Desventajas:**
- ⚠️ Mayor complejidad en UI
- ⚠️ Propenso a errores del usuario
- ⚠️ No resuelve el problema de raíz

---

### **Opción 3: Deshabilitar Validación de Total (NO RECOMENDADA)**

**Implementación:**
1. Eliminar o modificar la validación de tolerancia en línea 351-355
2. Confiar solo en la validación por línea individual

**Ventajas:**
- ✅ Rápido de implementar

**Desventajas:**
- ❌ Pérdida de control de calidad
- ❌ No resuelve el problema de raíz
- ❌ Puede permitir errores

---

## 📝 DATOS TÉCNICOS RELEVANTES

### **Tablas de Base de Datos**
- `gcs_Facturas` - Facturas guardadas
  - Campo `NoOrdenes` (JSON): Contiene `ReceiptDetails` de la factura
  - Campo `UUID`: UUID del CFDI
  - Campo `DocumentoIdSAP`: ID de la factura en SAP

### **Procedimientos Almacenados**
- `GTS_PRC_GuardarFactura` - Guarda factura en BD local
- `GTS_PRC_ActualizarFactura` - Actualiza factura con ID de SAP

### **Servicios SAP**
- `GetReceiptDetails` - Obtiene recepciones de SAP (NO filtra por estado de facturación)
- `SendSapInvoice` - Envía factura a SAP MIRO

### **Campos Clave en SAPReceiptDetail**
```csharp
NoOrden, Sucursal, DocumentoId, NumeroEntrada, EjercicioFiscal, NoPartida
```

Estos campos identifican únicamente una recepción y se guardan en el JSON de facturas.

---

## 🔧 PRÓXIMOS PASOS RECOMENDADOS

### **Fase 1: Investigación**
1. ✅ Confirmar estructura de tabla `gcs_Facturas`
2. ✅ Revisar procedimiento almacenado `GTS_PRC_GuardarFactura`
3. ✅ Verificar si SAP proporciona campo de estado de facturación en recepciones

### **Fase 2: Implementación (Opción 1)**
1. Crear método en `OrderServices.cs`:
   ```csharp
   Task<List<SAPReceiptDetail>> GetPreviouslyInvoicedReceipts(string noOrden, string sucursal)
   ```
2. Modificar `GetReceiptsDetails` en `SAPService.cs` para filtrar recepciones ya facturadas
3. Agregar logs para debugging

### **Fase 3: Testing**
1. Probar con orden que tenga 1 factura previa
2. Probar con orden que tenga múltiples facturas previas
3. Probar con orden sin facturas previas (primera factura)
4. Validar que totales coincidan correctamente

### **Fase 4: Documentación**
1. Actualizar `CLAUDE.md` con el fix
2. Crear commit descriptivo
3. Preparar PR con explicación completa

---

## 🚨 RIESGOS Y CONSIDERACIONES

### **Riesgos de No Solucionar**
- ❌ Imposible cargar segunda factura para órdenes parcialmente facturadas
- ❌ Proveedores bloqueados sin poder facturar
- ❌ Acumulación de cuentas por cobrar
- ❌ Impacto negativo en flujo de caja de proveedores

### **Riesgos de Implementación Incorrecta**
- ⚠️ Facturar dos veces la misma recepción
- ⚠️ Permitir facturas que excedan el total de la OC
- ⚠️ Crear duplicados en SAP

### **Validaciones Necesarias**
1. Suma de todas las facturas ≤ Total de la OC
2. Cada recepción se factura solo una vez
3. UUID único por factura
4. Trazabilidad completa (qué recepciones en qué factura)

---

## 📚 REFERENCIAS

### **Archivos Clave**
- `SupplierPortal/Components/Pages/OrderDetailsInvoice.razor.cs:86-97` - LoadOrdersDetails
- `SupplierPortal.Core/Services/SAPService.cs:275-339` - GetOrderDetailsComparisonData
- `SupplierPortal.Core/Services/FileServices.cs:287` - ValidateXmlDocument
- `SupplierPortal/Components/Pages/Orders.razor.cs:201-208` - OpenInvoice
- `SupplierPortal/Components/Pages/OrderInvoice.razor.cs:98-105` - OnChange (XML upload)

### **Commits Relacionados**
- `d3e20ea` - fix: Habilita checkbox para estado "Entregado-Facturado Parcial"

### **Documentos Relacionados**
- `PROBLEMA_IDENTIFICADO_ENTREGADO_FACTURADO_PARCIAL.md`
- `VALIDACION_FLUJO_COMPLETO_FACTURACION.md`
- `REPORTE_ORIGEN_ESTADOS_ORDENES.md`

---

## ✅ CONCLUSIÓN

El problema está **claramente identificado** en `SAPService.cs:316-339`. El método `GetReceiptsDetails` trae TODAS las recepciones de la orden sin filtrar las que ya fueron facturadas previamente.

**La solución recomendada** es implementar un filtro que consulte las facturas previas de la orden en la tabla `gcs_Facturas`, extraiga las recepciones ya facturadas del JSON guardado, y las excluya de la lista de recepciones disponibles para la nueva factura.

Esta solución garantiza:
- ✅ Totales correctos en la pantalla de comparación
- ✅ Botón GUARDAR habilitado cuando corresponde
- ✅ No duplicar facturas de la misma recepción
- ✅ Soporte para múltiples facturas parciales (2da, 3ra, etc.)

---

**Generado por**: Claude Code 🤖
**Analista**: Claude Sonnet 4.5
**Método**: Análisis profundo de flujo completo de facturación
