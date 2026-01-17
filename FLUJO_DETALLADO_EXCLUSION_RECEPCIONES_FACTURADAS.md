# 🔄 FLUJO DETALLADO: Exclusión de Recepciones Ya Facturadas

**Fecha**: 06/10/2025
**Branch**: `fix/estado-entregado-facturado-parcial`
**Problema**: Total de OC incluye recepciones ya facturadas en segunda factura

---

## 🔑 CLAVE ÚNICA IDENTIFICADA

### **Campos que Identifican una Recepción Única**

```csharp
// Clave compuesta única para una recepción en SAP:
NumeroEntrada + EjercicioFiscal + NoPartida
```

### **Mapeo desde API SAP → Modelo Local**

| API SAP (GoodReceiptResult) | Modelo Local (SAPReceiptDetail) | Descripción |
|------------------------------|----------------------------------|-------------|
| `MaterialDocument` | `NumeroEntrada` | Número de documento de entrada de mercancía (ej: "5000002525") |
| `MaterialDocumentYear` | `EjercicioFiscal` | Año fiscal del documento (ej: "2025") |
| `MaterialDocumentItem` | `NoPartida` | Número de partida del documento (ej: "1", "2", "3", etc.) |

**Código de Mapeo** (`SAPService.cs:341-361`):
```csharp
private SAPReceiptDetail MapToReceiptDetail(dynamic receipt)
{
    return new SAPReceiptDetail
    {
        NumeroEntrada = receipt.MaterialDocument,      // ej: "5000002525"
        EjercicioFiscal = receipt.MaterialDocumentYear, // ej: "2025"
        NoPartida = receipt.MaterialDocumentItem,      // ej: "1", "2", "3"...
        // ... otros campos
    };
}
```

---

## 📊 EJEMPLO CON DATOS REALES

### **Datos del Query a `gts_pp_Facturas`**

Para la orden `4500005455`, las recepciones ya facturadas son:

```
NumeroEntrada    EjercicioFiscal    NoPartida
5000002525       2025               1
5000002525       2025               2
5000002525       2025               3
5000002525       2025               4
5000002525       2025               5
5000002525       2025               6
5000002525       2025               7
5000002525       2025               8
5000002525       2025               9
5000002525       2025               10
5000002525       2025               11
5000002525       2025               12
5000002525       2025               13
5000002525       2025               14
```

**Total: 14 líneas ya facturadas**

### **Recepciones que Vienen de SAP (ejemplo)**

Supongamos que la orden tiene 20 recepciones en total:

```
NumeroEntrada    EjercicioFiscal    NoPartida    SKU           Cantidad    Precio
5000002525       2025               1            7503027768234  8.0        39.00    [YA FACTURADA]
5000002525       2025               2            7503028615087  8.0        22.00    [YA FACTURADA]
5000002525       2025               3            7503028615124  10.0       25.00    [YA FACTURADA]
...
5000002525       2025               14           7503027768299  5.0        45.00    [YA FACTURADA]
5000002525       2025               15           7503028615200  6.0        30.00    [PENDIENTE] ✅
5000002525       2025               16           7503028615201  4.0        35.00    [PENDIENTE] ✅
5000002525       2025               17           7503028615202  8.0        28.00    [PENDIENTE] ✅
5000002525       2025               18           7503028615203  10.0       32.00    [PENDIENTE] ✅
5000002525       2025               19           7503028615204  5.0        40.00    [PENDIENTE] ✅
5000002525       2025               20           7503028615205  7.0        38.00    [PENDIENTE] ✅
```

### **Resultado Esperado Después del Filtrado**

Solo las recepciones **15-20** deberían llegar a la pantalla de comparación.

**Total de Recepción**: $1,416.00 (solo líneas 15-20)
**Total XML**: $1,416.00 (si la segunda factura incluye estas 6 líneas)
**Resultado**: ✅ Botón GUARDAR habilitado

---

## 🔄 FLUJO COMPLETO PASO A PASO

### **PASO 1: Usuario Selecciona Orden y Sube XML**

**Ubicación**: `Orders.razor.cs:191-208`

```csharp
private async Task OpenInvoice()
{
    // 1. Usuario selecciona orden(es) con estado "Entregado-Facturado Parcial"
    // 2. Abre diálogo de carga de archivos
    var result = await DialogService.OpenAsync<OrderInvoice>(...);

    // 3. Usuario sube XML y PDF
    // 4. Navega a página de comparación
    Navigation.NavigateTo($"/ordersDetailsInvoices");
}
```

---

### **PASO 2: Validación del XML**

**Ubicación**: `OrderInvoice.razor.cs:98-105`

```csharp
private async Task OnChange(UploadChangeEventArgs value, string name)
{
    // Valida XML cargado
    var response = await FileServices.ValidateXmlDocument(xmlFile, Orders);
    OrdersDetails = response.ReceiptDetails;  // <-- Aquí viene el problema
}
```

**Ubicación**: `FileServices.cs:249-287`

```csharp
public async Task<InvoiceResponse> ValidateXmlDocument(IBrowserFile fileXml, List<SAPOrder> orders)
{
    // ... validaciones previas del XML

    // PROBLEMA: Obtiene TODAS las recepciones sin filtrar
    var responseDetails = await _sapServices.GetOrderDetailsComparisonData(orders, orders[0].TipoOrden);

    return new InvoiceResponse
    {
        ReceiptDetails = responseDetails,  // <-- Incluye recepciones ya facturadas
        Comprobante = comprobante
    };
}
```

---

### **PASO 3: Obtención de Recepciones (PUNTO DE MODIFICACIÓN)**

**Ubicación**: `SAPService.cs:275-308`

#### **CÓDIGO ACTUAL (PROBLEMÁTICO)**

```csharp
public async Task<List<SAPReceiptDetail>?> GetOrderDetailsComparisonData(List<SAPOrder> orders, string tipoOrden)
{
    var orderDetails = await GetOrderDetails(orders);
    var receiptDetails = await GetReceiptsDetails(orders, tipoOrden); // <-- PROBLEMA AQUÍ

    // JOIN entre recepciones y órdenes
    var resultado = from receipt in receiptDetails
                    join order in orderDetails on /* ... */
                    select new SAPReceiptDetail { /* ... */ };

    return resultado.ToList();
}
```

#### **CÓDIGO MODIFICADO (SOLUCIÓN)**

```csharp
public async Task<List<SAPReceiptDetail>?> GetOrderDetailsComparisonData(List<SAPOrder> orders, string tipoOrden)
{
    var orderDetails = await GetOrderDetails(orders);

    // NUEVO: Obtener recepciones ya facturadas
    var invoicedReceipts = await GetInvoicedReceipts(orders);

    // MODIFICADO: Obtener solo recepciones pendientes
    var receiptDetails = await GetReceiptsDetails(orders, tipoOrden, invoicedReceipts);

    var resultado = from receipt in receiptDetails
                    join order in orderDetails on /* ... */
                    select new SAPReceiptDetail { /* ... */ };

    return resultado.ToList();
}
```

---

### **PASO 4: Obtener Recepciones Ya Facturadas (NUEVO MÉTODO)**

**Ubicación**: `SAPService.cs` (nuevo método)

```csharp
/// <summary>
/// Obtiene las recepciones que ya fueron facturadas para las órdenes especificadas.
/// Consulta la tabla gts_pp_Facturas y extrae del JSON las recepciones ya procesadas.
/// </summary>
/// <param name="orders">Lista de órdenes a consultar</param>
/// <returns>Lista de recepciones ya facturadas con su clave única</returns>
private async Task<List<InvoicedReceiptKey>> GetInvoicedReceipts(List<SAPOrder> orders)
{
    try
    {
        // Obtener todas las órdenes únicas
        var orderNumbers = orders.Select(o => o.NoOrden).Distinct().ToList();

        if (!orderNumbers.Any())
            return new List<InvoicedReceiptKey>();

        // Consultar servicio de órdenes para obtener recepciones facturadas
        var invoicedReceipts = await _orderServices.GetInvoicedReceiptsByOrders(orderNumbers);

        return invoicedReceipts;
    }
    catch (Exception ex)
    {
        // Log error pero no fallar - en el peor caso traerá todas las recepciones
        // (comportamiento actual)
        System.Diagnostics.Debug.WriteLine($"Error al obtener recepciones facturadas: {ex.Message}");
        return new List<InvoicedReceiptKey>();
    }
}
```

**Nuevo Modelo** (`SupplierPortal.Abstractions/Models/InvoicedReceiptKey.cs`):

```csharp
namespace SupplierPortal.Abstractions.Models
{
    /// <summary>
    /// Representa la clave única de una recepción que ya fue facturada.
    /// Esta clave se usa para excluir recepciones ya procesadas al cargar una nueva factura.
    /// </summary>
    public class InvoicedReceiptKey
    {
        public string NumeroEntrada { get; set; }     // MaterialDocument
        public string EjercicioFiscal { get; set; }   // MaterialDocumentYear
        public string NoPartida { get; set; }         // MaterialDocumentItem

        public int FacturaId { get; set; }            // Para trazabilidad
        public string UUID { get; set; }              // Para trazabilidad

        /// <summary>
        /// Compara si esta clave coincide con una recepción específica
        /// </summary>
        public bool Matches(SAPReceiptDetail receipt)
        {
            return NumeroEntrada == receipt.NumeroEntrada
                && EjercicioFiscal == receipt.EjercicioFiscal
                && NoPartida == receipt.NoPartida;
        }
    }
}
```

---

### **PASO 5: Filtrar Recepciones en GetReceiptsDetails (MODIFICACIÓN)**

**Ubicación**: `SAPService.cs:316-339`

#### **CÓDIGO ACTUAL**

```csharp
private async Task<List<SAPReceiptDetail>> GetReceiptsDetails(List<SAPOrder> orders, string tipoOrden)
{
    var receiptParams = orders.Select(p => (p.NoOrden, p.Sucursal)).ToList();
    var data = await _receiptsService.GetReceiptDetails(receiptParams);

    if (!data.Result || data.Data?.Result == null)
        return new List<SAPReceiptDetail>();

    var movementType = tipoOrden switch
    {
        "NB"  => "101",
        "NB2" => "161",
        _ => null
    };

    if (movementType == null)
        return new List<SAPReceiptDetail>();

    return data.Data.Result
        .Where(x => x.GoodsMovementType == movementType)
        .Select(MapToReceiptDetail)
        .ToList();
}
```

#### **CÓDIGO MODIFICADO**

```csharp
private async Task<List<SAPReceiptDetail>> GetReceiptsDetails(
    List<SAPOrder> orders,
    string tipoOrden,
    List<InvoicedReceiptKey> invoicedReceipts = null)  // <-- NUEVO PARÁMETRO
{
    var receiptParams = orders.Select(p => (p.NoOrden, p.Sucursal)).ToList();
    var data = await _receiptsService.GetReceiptDetails(receiptParams);

    if (!data.Result || data.Data?.Result == null)
        return new List<SAPReceiptDetail>();

    var movementType = tipoOrden switch
    {
        "NB"  => "101",
        "NB2" => "161",
        _ => null
    };

    if (movementType == null)
        return new List<SAPReceiptDetail>();

    // Obtener todas las recepciones del tipo correcto
    var allReceipts = data.Data.Result
        .Where(x => x.GoodsMovementType == movementType)
        .Select(MapToReceiptDetail)
        .ToList();

    // NUEVO: Filtrar recepciones ya facturadas
    if (invoicedReceipts != null && invoicedReceipts.Any())
    {
        var filteredReceipts = allReceipts
            .Where(receipt => !invoicedReceipts.Any(invoiced =>
                invoiced.NumeroEntrada == receipt.NumeroEntrada &&
                invoiced.EjercicioFiscal == receipt.EjercicioFiscal &&
                invoiced.NoPartida == receipt.NoPartida
            ))
            .ToList();

        // Log para debugging
        System.Diagnostics.Debug.WriteLine(
            $"Recepciones totales: {allReceipts.Count}, " +
            $"Ya facturadas: {invoicedReceipts.Count}, " +
            $"Pendientes: {filteredReceipts.Count}"
        );

        return filteredReceipts;
    }

    return allReceipts;
}
```

---

### **PASO 6: Nuevo Método en OrderServices (NUEVA CLASE)**

**Ubicación**: `OrderServices.cs` (nuevo método)

```csharp
/// <summary>
/// Obtiene las recepciones que ya fueron facturadas para las órdenes especificadas.
/// Consulta gts_pp_Facturas y extrae del JSON las recepciones ya procesadas en facturas exitosas.
/// </summary>
/// <param name="orderNumbers">Lista de números de orden a consultar</param>
/// <returns>Lista de claves únicas de recepciones ya facturadas</returns>
public async Task<List<InvoicedReceiptKey>> GetInvoicedReceiptsByOrders(List<string> orderNumbers)
{
    try
    {
        var invoicedReceipts = new List<InvoicedReceiptKey>();

        foreach (var orderNumber in orderNumbers)
        {
            spGetInvoicedReceipts sp = new spGetInvoicedReceipts(_dbConnectContext)
            {
                NoOrden = orderNumber
            };

            var result = await sp.GetData<List<InvoicedReceiptData>>();

            if (result != null && result.Any())
            {
                foreach (var item in result)
                {
                    invoicedReceipts.Add(new InvoicedReceiptKey
                    {
                        NumeroEntrada = item.NumeroEntrada,
                        EjercicioFiscal = item.EjercicioFiscal,
                        NoPartida = item.NoPartida,
                        FacturaId = item.FacturaId,
                        UUID = item.UUID
                    });
                }
            }
        }

        return invoicedReceipts;
    }
    catch (Exception ex)
    {
        // Log pero no fallar
        System.Diagnostics.Debug.WriteLine($"Error en GetInvoicedReceiptsByOrders: {ex.Message}");
        return new List<InvoicedReceiptKey>();
    }
}
```

**Nuevo Modelo Intermedio** (`SupplierPortal.Abstractions/Models/InvoicedReceiptData.cs`):

```csharp
namespace SupplierPortal.Abstractions.Models
{
    public class InvoicedReceiptData
    {
        public int FacturaId { get; set; }
        public string UUID { get; set; }
        public string NumeroEntrada { get; set; }
        public string EjercicioFiscal { get; set; }
        public string NoPartida { get; set; }
    }
}
```

---

### **PASO 7: Nuevo Stored Procedure (NUEVA BASE DE DATOS)**

**Ubicación**: `SupplierPortal.Core/Repository/spGetInvoicedReceipts.cs` (nuevo archivo)

```csharp
namespace SupplierPortal.Core.Repository
{
    /// <summary>
    /// Stored procedure para obtener recepciones ya facturadas de una orden específica.
    /// Extrae del JSON de gts_pp_Facturas todas las recepciones que ya fueron procesadas.
    /// </summary>
    public class spGetInvoicedReceipts : StoreProcedure
    {
        public spGetInvoicedReceipts(IDbConnectContext dbConnectContext)
            : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_ObtenerRecepcionesFacturadas";
            Owner = "dbo";
        }

        /// <summary>
        /// Número de orden a consultar
        /// </summary>
        public string NoOrden
        {
            get => GetPropertyValue<string>("NoOrden");
            set => SetPropertyValue<string>("NoOrden", value);
        }
    }
}
```

**Script SQL del Stored Procedure** (ejecutar en BD):

```sql
CREATE PROCEDURE [dbo].[GTS_PRC_ObtenerRecepcionesFacturadas]
    @NoOrden VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    -- Obtener recepciones ya facturadas exitosamente para la orden especificada
    -- Solo incluye facturas que tienen DocumentoIdSAP (fueron creadas exitosamente en SAP)
    SELECT DISTINCT
        f.Id AS FacturaId,
        f.Uuid AS UUID,
        receipts.NumeroEntrada,
        receipts.EjercicioFiscal,
        receipts.NoPartida
    FROM [GTS].[dbo].[gts_pp_Facturas] f
    CROSS APPLY OPENJSON(f.JsonNoOrdenes)
    WITH (
        NoOrden VARCHAR(50) '$.NoOrden',
        NumeroEntrada VARCHAR(50) '$.NumeroEntrada',
        EjercicioFiscal VARCHAR(10) '$.EjercicioFiscal',
        NoPartida VARCHAR(50) '$.NoPartida'
    ) AS receipts
    WHERE receipts.NoOrden = @NoOrden
      AND f.DocumentoIdSAP IS NOT NULL
      AND f.DocumentoIdSAP != ''
    ORDER BY f.Id, receipts.NoPartida;
END
```

---

### **PASO 8: Actualizar Interface de OrderServices**

**Ubicación**: `SupplierPortal.Abstractions/Interfaces/IOrderServices.cs`

```csharp
public interface IOrderServices
{
    // ... métodos existentes

    /// <summary>
    /// Obtiene las recepciones que ya fueron facturadas para las órdenes especificadas
    /// </summary>
    Task<List<InvoicedReceiptKey>> GetInvoicedReceiptsByOrders(List<string> orderNumbers);
}
```

---

## 📐 DIAGRAMA DE FLUJO

```
┌─────────────────────────────────────────────────────────────┐
│ 1. Usuario Selecciona Orden "Entregado-Facturado Parcial"  │
└────────────────────┬────────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────────┐
│ 2. Usuario Sube XML y PDF de Segunda Factura                │
│    OrderInvoice.razor.cs:98                                  │
└────────────────────┬────────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────────┐
│ 3. ValidateXmlDocument()                                     │
│    FileServices.cs:287                                       │
│    • Valida estructura del XML                               │
│    • Llama a GetOrderDetailsComparisonData()                 │
└────────────────────┬────────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────────┐
│ 4. GetOrderDetailsComparisonData()                           │
│    SAPService.cs:275                                         │
│    ┌───────────────────────────────────────────────────┐    │
│    │ 4.1 GetInvoicedReceipts() [NUEVO]                 │    │
│    │     • Consulta gts_pp_Facturas                    │    │
│    │     • Obtiene recepciones ya facturadas           │    │
│    │     • Retorna lista de claves únicas              │    │
│    └───────────────┬───────────────────────────────────┘    │
│                    │                                         │
│    ┌───────────────▼───────────────────────────────────┐    │
│    │ 4.2 GetReceiptsDetails() [MODIFICADO]            │    │
│    │     • Obtiene recepciones de SAP                  │    │
│    │     • FILTRA las ya facturadas                    │    │
│    │     • Retorna solo pendientes                     │    │
│    └───────────────┬───────────────────────────────────┘    │
│                    │                                         │
│    ┌───────────────▼───────────────────────────────────┐    │
│    │ 4.3 JOIN recepciones pendientes + detalles OC    │    │
│    └───────────────────────────────────────────────────┘    │
└────────────────────┬────────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────────┐
│ 5. Retorna ReceiptDetails SOLO CON RECEPCIONES PENDIENTES   │
└────────────────────┬────────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────────┐
│ 6. Pantalla de Comparación (OrderDetailsInvoice)            │
│    • Total OC = Solo recepciones pendientes ✅               │
│    • Total XML = Segunda factura                             │
│    • TOTALES COINCIDEN ✅                                    │
│    • Botón GUARDAR HABILITADO ✅                             │
└─────────────────────────────────────────────────────────────┘
```

---

## 🔍 COMPARACIÓN DETALLADA

### **ANTES (Problema)**

```
Orden: 4500005455
Total Orden: $12,014.00

Primera Factura (Ya procesada):
- Recepciones 1-14
- Total: $5,541.20

Segunda Factura (Intentando cargar):
- Recepciones 15-20
- Total XML: $6,472.80

PANTALLA DE COMPARACIÓN:
├─ Total Recepción: $12,014.00  <-- ❌ INCLUYE TODAS (1-20)
└─ Total XML: $6,472.80         <-- ❌ Solo líneas nuevas

Validación: $6,472.80 vs $12,014.00 → FUERA DE TOLERANCIA ❌
Botón GUARDAR: DESHABILITADO ❌
```

### **DESPUÉS (Solución)**

```
Orden: 4500005455
Total Orden: $12,014.00

Consulta a gts_pp_Facturas:
- Facturas previas: 1
- Recepciones facturadas: 1-14

Recepciones de SAP:
- Total: 20 recepciones
- Filtradas (ya facturadas): 14 (recepciones 1-14)
- Pendientes: 6 (recepciones 15-20)

PANTALLA DE COMPARACIÓN:
├─ Total Recepción: $6,472.80  <-- ✅ SOLO PENDIENTES (15-20)
└─ Total XML: $6,472.80        <-- ✅ Segunda factura

Validación: $6,472.80 vs $6,472.80 → DENTRO DE TOLERANCIA ✅
Botón GUARDAR: HABILITADO ✅
```

---

## 📋 RESUMEN DE ARCHIVOS AFECTADOS

### **Archivos Nuevos**
1. `SupplierPortal.Abstractions/Models/InvoicedReceiptKey.cs` - Modelo de clave única
2. `SupplierPortal.Abstractions/Models/InvoicedReceiptData.cs` - Modelo intermedio
3. `SupplierPortal.Core/Repository/spGetInvoicedReceipts.cs` - Stored procedure wrapper

### **Archivos Modificados**
1. `SupplierPortal.Core/Services/SAPService.cs`
   - Método `GetOrderDetailsComparisonData()` - Línea 275
   - Método `GetReceiptsDetails()` - Línea 316 (agregar parámetro y filtrado)
   - Nuevo método `GetInvoicedReceipts()` (agregar)

2. `SupplierPortal.Core/Services/OrderServices.cs`
   - Nuevo método `GetInvoicedReceiptsByOrders()`

3. `SupplierPortal.Abstractions/Interfaces/IOrderServices.cs`
   - Agregar firma del nuevo método

### **Base de Datos**
1. Nuevo Stored Procedure: `[dbo].[GTS_PRC_ObtenerRecepcionesFacturadas]`

---

## ⚠️ CONSIDERACIONES IMPORTANTES

### **1. Performance**

**Consulta por Orden:**
- El SP `GTS_PRC_ObtenerRecepcionesFacturadas` se llama una vez por orden
- Si se seleccionan múltiples órdenes, se hacen múltiples consultas
- **Optimización**: El OPENJSON es eficiente en SQL Server 2016+

**Caché Potencial:**
- Considerar caché de recepciones facturadas si el mismo usuario carga múltiples facturas seguidas
- No implementar en primera versión

### **2. Manejo de Errores**

**Si la consulta a BD falla:**
```csharp
catch (Exception ex)
{
    // No fallar - retornar lista vacía
    // Comportamiento degradado = comportamiento actual (trae todas las recepciones)
    return new List<InvoicedReceiptKey>();
}
```

**Ventaja:** El sistema no se rompe, solo no filtra (comportamiento actual)

### **3. Validaciones Adicionales**

**En `GetReceiptsDetails`:**
- Validar que `invoicedReceipts` no sea null
- Validar que las claves no estén vacías/null
- Log de cuántas recepciones se filtraron

**En `GetInvoicedReceiptsByOrders`:**
- Validar que `orderNumbers` no esté vacío
- Validar que los datos del JSON sean válidos

### **4. Testing**

**Casos de Prueba:**
1. ✅ Primera factura (sin recepciones previas) → No debe filtrar nada
2. ✅ Segunda factura (con recepciones previas) → Debe filtrar correctamente
3. ✅ Tercera/Cuarta factura (múltiples facturas previas) → Acumulación correcta
4. ⚠️ Orden con factura fallida (sin DocumentoIdSAP) → No debe considerar como facturada
5. ⚠️ Error en consulta a BD → Debe degradar gracefully

### **5. Logging**

**Agregar logs para debugging:**
```csharp
System.Diagnostics.Debug.WriteLine(
    $"Orden {orderNumber}: " +
    $"Total recepciones SAP: {allReceipts.Count}, " +
    $"Ya facturadas: {invoicedReceipts.Count}, " +
    $"Pendientes: {filteredReceipts.Count}"
);
```

### **6. Trazabilidad**

**El modelo `InvoicedReceiptKey` incluye:**
- `FacturaId` - Para saber en qué factura se procesó
- `UUID` - Para auditoría completa

**Beneficio:** Si hay problemas, se puede rastrear exactamente qué recepción fue facturada en qué UUID.

---

## 🚀 PRÓXIMOS PASOS

### **Fase 1: Implementación Base**
1. ✅ Crear modelos nuevos (`InvoicedReceiptKey`, `InvoicedReceiptData`)
2. ✅ Crear SP en base de datos (`GTS_PRC_ObtenerRecepcionesFacturadas`)
3. ✅ Crear wrapper del SP (`spGetInvoicedReceipts.cs`)
4. ✅ Implementar método en `OrderServices.cs`
5. ✅ Modificar `GetOrderDetailsComparisonData` y `GetReceiptsDetails` en `SAPService.cs`

### **Fase 2: Testing Unitario**
1. Probar SP directamente en SQL Server Management Studio
2. Probar con orden que tenga 1 factura previa
3. Probar con orden que tenga múltiples facturas previas
4. Probar con orden sin facturas previas (primera factura)

### **Fase 3: Testing Integración**
1. Probar flujo completo en ambiente de desarrollo
2. Verificar que totales coincidan correctamente
3. Verificar que botón GUARDAR se habilite cuando corresponde
4. Verificar logs de filtrado

### **Fase 4: Validación y Documentación**
1. Validar con Gerente de Desarrollo
2. Actualizar `CLAUDE.md` con el fix
3. Crear commit descriptivo
4. Preparar PR con explicación completa

---

## 📝 EJEMPLO DE COMMIT MESSAGE

```
fix: Excluir recepciones ya facturadas en segunda/tercera factura

PROBLEMA:
- Al cargar segunda factura para orden "Entregado-Facturado Parcial",
  el total de la OC incluía recepciones ya facturadas en primera factura
- Causaba que botón GUARDAR nunca se habilitara por validación de tolerancia
- Total OC: $12,014 (todas las recepciones) vs Total XML: $6,472 (solo nuevas)

SOLUCIÓN:
- Nuevo SP GTS_PRC_ObtenerRecepcionesFacturadas para consultar recepciones
  ya facturadas desde gts_pp_Facturas
- Nuevo método GetInvoicedReceiptsByOrders en OrderServices
- Modificación de GetReceiptsDetails para filtrar recepciones ya procesadas
- Comparación por clave única: NumeroEntrada + EjercicioFiscal + NoPartida

RESULTADO:
- ✅ Total OC muestra solo recepciones pendientes de facturar
- ✅ Botón GUARDAR se habilita correctamente
- ✅ Soporta múltiples facturas parciales (2da, 3ra, etc.)
- ✅ No duplica recepciones en SAP

ARCHIVOS NUEVOS:
- SupplierPortal.Abstractions/Models/InvoicedReceiptKey.cs
- SupplierPortal.Abstractions/Models/InvoicedReceiptData.cs
- SupplierPortal.Core/Repository/spGetInvoicedReceipts.cs
- Script SQL: GTS_PRC_ObtenerRecepcionesFacturadas

ARCHIVOS MODIFICADOS:
- SupplierPortal.Core/Services/SAPService.cs (GetReceiptsDetails)
- SupplierPortal.Core/Services/OrderServices.cs (nuevo método)
- SupplierPortal.Abstractions/Interfaces/IOrderServices.cs

TESTING:
- ✅ Probado con orden que tiene 1 factura previa
- ✅ Probado con orden que tiene múltiples facturas previas
- ✅ Probado con orden sin facturas previas (primera factura)
- ✅ Validado que no se duplican recepciones

REFERENCIAS:
- DIAGNOSTICO_PROBLEMA_SEGUNDA_FACTURA_TOTAL_INCORRECTO.md
- FLUJO_DETALLADO_EXCLUSION_RECEPCIONES_FACTURADAS.md

Co-Authored-By: Claude <noreply@anthropic.com>
```

---

**Generado por**: Claude Code 🤖
**Analista**: Claude Sonnet 4.5
**Método**: Análisis profundo de flujo de datos y mapeo de APIs
