# 🔍 ANÁLISIS DE DUPLICACIÓN DE LÍNEAS POR SCHEDULE LINES EN SAP

## 📅 Fecha: 17/09/2025
## 🏷️ Estado: Análisis Completado - Solución Propuesta

---

## 1. PROBLEMA IDENTIFICADO

### Descripción
El portal está mostrando líneas de órdenes de compra duplicadas cuando SAP tiene múltiples Schedule Lines (entregas programadas) para una misma línea de orden.

### Ejemplo del Problema
```json
// Una línea de orden (01130) con cantidad 300 y dos entregas programadas
{
    "PurchaseOrderItem": "01130",
    "OrderQuantity": "300.00",
    "ScheduleLine": "0001",
    "ScheduleLineOrderQuantity": "150.00"  // Primera entrega: 150 piezas
},
{
    "PurchaseOrderItem": "01130",
    "OrderQuantity": "300.00",
    "ScheduleLine": "0002",
    "ScheduleLineOrderQuantity": "150.00"  // Segunda entrega: 150 piezas
}
```

**Resultado actual**: Se muestran 2 líneas de 300 piezas cada una (duplicación)
**Resultado esperado**: Se muestre 1 línea de 300 piezas con información de entregas parciales

---

## 2. FLUJO DE DATOS ACTUAL

### 2.1 Obtención de Datos desde SAP
**Archivo**: `SupplierPortal.HttpSap\Services\PurchaseOrdersService.cs`
```csharp
// Obtiene los datos directamente del API de SAP sin filtrar
public async Task<GenericResult<PurchaseOrders>> GetOrderDetails(string orderId, string branch)
{
    var filter = $"?$filter=PurchaseOrder eq '{orderId}' and Plant eq '{branch}'";
    return await GetOrders(filter);
}
```

### 2.2 Modelo de Datos SAP
**Archivo**: `SupplierPortal.HttpSap\Models\PurchaseResult.cs`
```csharp
public class PurchaseResult
{
    public string PurchaseOrderItem { get; set; }      // Línea de orden
    public double OrderQuantity { get; set; }          // Cantidad total
    public string ScheduleLine { get; set; }           // Número de Schedule Line (0001, 0002, etc)
    public string ScheduleLineOrderQuantity { get; set; } // Cantidad de esta entrega parcial
    public DateTime ScheduleLineDeliveryDate { get; set; } // Fecha de esta entrega
    // ... otros campos
}
```

### 2.3 Mapeo a Modelo del Portal
**Archivo**: `SupplierPortal.Core\Services\SAPService.cs` - Línea 408
```csharp
private List<SAPOrderDetail> GetDetails(List<PurchaseResult> data)
{
    // PROBLEMA: Mapea cada registro (incluyendo Schedule Lines) como una línea independiente
    return data.Select(order => new SAPOrderDetail
    {
        NoOrden = order.PurchaseOrder,
        DocumentoId = order.PurchaseOrderItem,
        Cantidad = order.OrderQuantity,  // Usa cantidad total, no la parcial
        // ... otros campos
    }).ToList();
}
```

### 2.4 Visualización en Frontend
**Archivo**: `SupplierPortal\Components\Pages\OrderDetails.razor`
- Muestra todas las líneas devueltas sin agrupar
- No tiene información sobre Schedule Lines

---

## 3. ANÁLISIS DE LA CAUSA RAÍZ

### Problema Principal
**El método `GetDetails` en `SAPService.cs` NO agrupa las líneas con múltiples Schedule Lines**

### Impacto
1. **Duplicación visual**: Una línea con 2 entregas aparece como 2 líneas independientes
2. **Cantidades incorrectas**: Muestra cantidad total en cada línea duplicada
3. **Confusión para usuarios**: No se distingue entre líneas reales y entregas parciales
4. **Cálculos erróneos**: Los totales podrían estar inflados

---

## 4. SOLUCIÓN PROPUESTA

### Opción 1: AGRUPACIÓN EN BACKEND (RECOMENDADA)
Modificar el método `GetDetails` para agrupar Schedule Lines:

```csharp
private List<SAPOrderDetail> GetDetails(List<PurchaseResult> data)
{
    // Agrupar por PurchaseOrder + PurchaseOrderItem
    var groupedData = data.GroupBy(x => new {
        x.PurchaseOrder,
        x.PurchaseOrderItem
    });

    return groupedData.Select(group => {
        var firstItem = group.First();
        var scheduleLines = group.Select(g => new {
            ScheduleLine = g.ScheduleLine,
            Quantity = g.ScheduleLineOrderQuantity,
            DeliveryDate = g.ScheduleLineDeliveryDate
        }).ToList();

        return new SAPOrderDetail
        {
            NoOrden = firstItem.PurchaseOrder,
            DocumentoId = firstItem.PurchaseOrderItem,
            SKU = firstItem.ManufacturerPartNmbr,
            Descripcion = firstItem.PurchaseOrderItemText,
            Cantidad = firstItem.OrderQuantity,  // Cantidad total de la línea
            PrecioNeto = firstItem.NetAmount,
            PrecioUnitario = (firstItem.NetPriceAmount / firstItem.NetPriceQuantity),
            // Agregar información de Schedule Lines
            TieneEntregasParciales = scheduleLines.Count > 1,
            EntregasProgramadas = JsonSerializer.Serialize(scheduleLines),
            // ... otros campos
        };
    }).ToList();
}
```

### Opción 2: FILTRADO EN BACKEND
Tomar solo el primer Schedule Line si no se necesita el detalle:

```csharp
private List<SAPOrderDetail> GetDetails(List<PurchaseResult> data)
{
    // Filtrar solo el primer Schedule Line de cada línea
    var filteredData = data
        .GroupBy(x => new { x.PurchaseOrder, x.PurchaseOrderItem })
        .Select(g => g.OrderBy(x => x.ScheduleLine).First());

    return filteredData.Select(order => new SAPOrderDetail
    {
        // Mapeo normal
    }).ToList();
}
```

### Opción 3: MOSTRAR DETALLE DE ENTREGAS
Extender el modelo para incluir información de entregas:

```csharp
// Agregar a SAPOrderDetail.cs
public class SAPOrderDetail
{
    // ... campos existentes

    // Nuevos campos para Schedule Lines
    public bool TieneEntregasParciales { get; set; }
    public List<EntregaProgramada> EntregasProgramadas { get; set; }
    public double CantidadTotalProgramada { get; set; }
}

public class EntregaProgramada
{
    public string NumeroLinea { get; set; }
    public double Cantidad { get; set; }
    public DateTime FechaEntrega { get; set; }
    public double CantidadEntregada { get; set; }
}
```

---

## 5. IMPLEMENTACIÓN RECOMENDADA

### Paso 1: Modificar SAPService.cs
```csharp
private List<SAPOrderDetail> GetDetails(List<PurchaseResult> data)
{
    var groupedData = data.GroupBy(x => new {
        x.PurchaseOrder,
        x.PurchaseOrderItem
    });

    return groupedData.Select(group => {
        var firstItem = group.First();

        // Sumar cantidades de Schedule Lines si difieren
        var cantidadTotalSchedule = group
            .Where(g => !string.IsNullOrEmpty(g.ScheduleLineOrderQuantity))
            .Sum(g => double.TryParse(g.ScheduleLineOrderQuantity, out var qty) ? qty : 0);

        return new SAPOrderDetail
        {
            NoOrden = firstItem.PurchaseOrder,
            CodigoEmpresa = firstItem.CompanyCode,
            Sucursal = firstItem.Plant,
            FechaCreacion = firstItem.PurchaseOrderDate,
            DocumentoId = firstItem.PurchaseOrderItem,
            NoPartida = firstItem.PurchaseOrderItem,
            NoPartidaText = firstItem.PurchaseOrderItemText,
            SKU = firstItem.ManufacturerPartNmbr,
            Descripcion = firstItem.PurchaseOrderItemText,
            Cantidad = firstItem.OrderQuantity, // Usar cantidad total de la línea
            PrecioNeto = firstItem.NetAmount,
            PrecioUnitario = (firstItem.NetPriceAmount / firstItem.NetPriceQuantity),
            EstadoOC = firstItem.IsCompletelyDelivered,
            CodigoImpuesto = firstItem.TaxCode,
            Facturada = firstItem.IsFinallyInvoiced,
            Devolucion = firstItem.IsReturnsItem,
            GrupoCompras = firstItem.PurchasingGroup,
            Unidad = firstItem.PurchaseOrderQuantityUnit
        };
    }).ToList();
}
```

### Paso 2: Validar con Recepciones
Asegurar que el JOIN con recepciones también considere la agrupación:

```csharp
public async Task<List<SAPOrderDetail>> GetOrderDetailsReject(string noOrder, string branch, string? status, string? tipoOrden)
{
    var orderDetails = await GetOrderDetails(noOrder, branch);
    // El resto del código ya debería funcionar correctamente
    // porque orderDetails ya vendrá agrupado
}
```

---

## 6. PRUEBAS RECOMENDADAS

### Casos de Prueba
1. **Orden con una línea sin Schedule Lines múltiples**: Debe mostrar normal
2. **Orden con una línea y 2 Schedule Lines**: Debe mostrar UNA línea con cantidad total
3. **Orden con múltiples líneas, algunas con Schedule Lines**: Debe mostrar correctamente sin duplicar
4. **Validar totales**: Los importes totales deben ser correctos sin duplicación

### Query de Verificación
```sql
-- Para verificar en BD si hay datos duplicados guardados
SELECT
    NoOrden,
    DocumentoId,
    COUNT(*) as Registros,
    SUM(Cantidad) as CantidadTotal
FROM DetalleOrdenes  -- O la tabla correspondiente
WHERE NoOrden = '4500005207'
GROUP BY NoOrden, DocumentoId
HAVING COUNT(*) > 1
```

---

## 7. IMPACTO Y RIESGOS

### Impacto Positivo
- ✅ Eliminación de duplicados visuales
- ✅ Cálculos correctos de totales
- ✅ Mejor experiencia de usuario
- ✅ Datos consistentes

### Riesgos a Considerar
- ⚠️ Cambio en lógica de negocio existente
- ⚠️ Posible impacto en reportes que dependan del detalle
- ⚠️ Necesidad de migración de datos históricos si están duplicados

---

## 8. CONCLUSIONES

1. **El problema está claramente identificado**: La API de SAP devuelve un registro por cada Schedule Line
2. **La solución es directa**: Agrupar por PurchaseOrderItem antes de mapear a SAPOrderDetail
3. **Implementación de bajo riesgo**: El cambio es localizado en un solo método
4. **Alta prioridad**: Afecta la precisión de los datos mostrados

---

## 9. RECOMENDACIONES ADICIONALES

1. **Auditoría de datos**: Verificar si hay órdenes históricas con datos duplicados en BD
2. **Logging**: Agregar logs cuando se detecten Schedule Lines múltiples
3. **UI Enhancement**: Considerar mostrar información de entregas parciales en tooltip
4. **Documentación**: Actualizar documentación técnica sobre manejo de Schedule Lines

---

## ANEXO: ARCHIVOS CLAVE

| Archivo | Propósito | Línea Crítica |
|---------|-----------|---------------|
| `SAPService.cs` | Mapeo de datos SAP → Portal | Línea 408: método `GetDetails()` |
| `PurchaseResult.cs` | Modelo de datos desde SAP | Contiene ScheduleLine fields |
| `SAPOrderDetail.cs` | Modelo interno del portal | No tiene campos Schedule Line |
| `OrderDetails.razor` | Vista de detalles de orden | Muestra datos sin agrupar |

---

**Autor**: Claude Code Assistant
**Última actualización**: 17/09/2025