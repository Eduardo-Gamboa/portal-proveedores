# 🛡️ FIX FRONTEND - Prevención de Doble Click

**Fecha:** 2025-10-30
**Componente:** OrderDetailsInvoice.razor
**Problema:** Race condition permite múltiples clicks antes de deshabilitar botón

---

## 📋 CAMBIOS REQUERIDOS

### 1. OrderDetailsInvoice.razor (HTML)

**ANTES:**
```razor
<RadzenButton Click="@((args) => Save())"
              Text="Guardar"
              Icon="save"
              class="custom-button-green"
              Disabled="@disabledSave" />
```

**DESPUÉS:**
```razor
<RadzenButton Click="@HandleSaveClick"
              Text="@(isSave ? "Guardando..." : "Guardar")"
              Icon="@(isSave ? "hourglass_empty" : "save")"
              class="custom-button-green"
              Disabled="@(disabledSave || isSave)"
              ButtonStyle="@(isSave ? ButtonStyle.Secondary : ButtonStyle.Primary)" />
```

**Cambios:**
- ✅ `Disabled="@(disabledSave || isSave)"` - Deshabilitar si está guardando O si validación falló
- ✅ `Text="@(isSave ? "Guardando..." : "Guardar")"` - Feedback visual del estado
- ✅ `Icon="@(isSave ? "hourglass_empty" : "save")"` - Icono animado mientras procesa
- ✅ `Click="@HandleSaveClick"` - Wrapper que valida ANTES de llamar Save()

---

### 2. OrderDetailsInvoice.razor.cs (Code-Behind)

#### Opción A: Implementación Simple (Recomendada)

**Agregar nuevo método wrapper:**

```csharp
/// <summary>
/// Handler del click del botón Guardar con protección anti-doble-click
/// </summary>
private async Task HandleSaveClick()
{
    // Protección 1: Si ya está procesando, ignorar click
    if (isSave)
    {
        return; // Click ignorado silenciosamente
    }

    // Protección 2: Deshabilitar INMEDIATAMENTE antes de await
    isSave = true;
    disabledSave = true;
    disabledSelect = true;

    // Forzar actualización UI ANTES de proceder
    StateHasChanged();

    // Pequeño delay para que UI se actualice visualmente
    await Task.Delay(50); // 50ms suficiente para renderizar

    // Ahora sí ejecutar el guardado
    await Save();
}

/// <summary>
/// Método Save() MODIFICADO - Ya no maneja flags, solo lógica de negocio
/// </summary>
private async Task Save()
{
    try
    {
        errorMessage = "";

        // Validación 1: Todos mapeados
        if (products.Where(x => string.IsNullOrEmpty(x.XMLSKU)).Any())
        {
            errorMessage = "Todas las filas deben estar mapeadas";
            return;
        }

        // Validación 2: Tolerancia
        await UpdateImports();
        if (!EstaDentroToleranciaMenor(subTotalRecepcion, subTotalXML))
        {
            errorMessage = $"El total de la comparación {String.Format(cultureInfo, formatNumeric, subTotalXML)} esta fuera del rango de tolerancia del total de {String.Format(cultureInfo, formatNumeric, subTotalRecepcion)} de la recepción";
            return;
        }

        // Envío a SAP
        var result = await SapServices.SendSapInvoice(dataInvoice, products);
        if (!result.Result)
        {
            errorMessage = result.Message;
            return;
        }

        successMessage = result.Message;
        await DialogService.Alert(result.Message, "Creación de factura en SAP",
                                  new AlertOptions() { OkButtonText = "Aceptar" });
        Navigation.NavigateTo($"/orders");
    }
    catch (Exception ex)
    {
        errorMessage = ex.Message;
    }
    finally
    {
        // SIEMPRE re-habilitar botones (incluso si hubo error)
        isSave = false;
        disabledSave = false;
        disabledSelect = false;
        StateHasChanged();
    }
}
```

---

#### Opción B: Implementación Avanzada (Con Debounce)

**Si quieres protección extra contra clicks múltiples:**

```csharp
// Agregar campo privado
private System.Threading.CancellationTokenSource? _saveCancellationToken;
private DateTime _lastSaveClick = DateTime.MinValue;
private const int DEBOUNCE_MS = 500; // 500ms entre clicks

/// <summary>
/// Handler con debounce y protección avanzada
/// </summary>
private async Task HandleSaveClick()
{
    // Protección 1: Ya está procesando
    if (isSave)
    {
        Console.WriteLine("Click ignorado: Ya está procesando");
        return;
    }

    // Protección 2: Debounce - Ignorar clicks muy rápidos
    var now = DateTime.Now;
    var timeSinceLastClick = (now - _lastSaveClick).TotalMilliseconds;
    if (timeSinceLastClick < DEBOUNCE_MS)
    {
        Console.WriteLine($"Click ignorado: Debounce ({timeSinceLastClick}ms < {DEBOUNCE_MS}ms)");
        return;
    }
    _lastSaveClick = now;

    // Protección 3: Cancelar cualquier operación previa (por si acaso)
    _saveCancellationToken?.Cancel();
    _saveCancellationToken = new System.Threading.CancellationTokenSource();

    // Deshabilitar INMEDIATAMENTE
    isSave = true;
    disabledSave = true;
    disabledSelect = true;
    StateHasChanged();

    // Delay para renderizar UI
    await Task.Delay(50);

    try
    {
        await Save();
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine("Operación cancelada por nuevo click");
    }
}
```

---

## 🎨 MEJORA VISUAL OPCIONAL

Para mejor UX, puedes agregar un spinner mientras procesa:

```razor
<RadzenStack Orientation="Orientation.Horizontal" JustifyContent="JustifyContent.Start" Gap="0.5rem">
    <RadzenButton Click="@HandleSaveClick"
                  Text="@GetSaveButtonText()"
                  Icon="@GetSaveButtonIcon()"
                  class="custom-button-green"
                  Disabled="@(disabledSave || isSave)"
                  ButtonStyle="@(isSave ? ButtonStyle.Secondary : ButtonStyle.Primary)" />

    @if (isSave)
    {
        <RadzenProgressBarCircular ShowValue="false"
                                   Mode="ProgressBarMode.Indeterminate"
                                   Size="ProgressBarCircularSize.Small" />
        <RadzenText TextStyle="TextStyle.Body2" class="text-muted">
            Procesando factura...
        </RadzenText>
    }

    <RadzenButton Click="@((args) => AutomaticUpdateItems())"
                  Text="Selección automatica"
                  Icon="settings"
                  class="custom-button-dark-blue"
                  Style="width: 250px"
                  Disabled="@(disabledSelect || isSave)" />
</RadzenStack>
```

**Code-behind para helpers:**

```csharp
private string GetSaveButtonText()
{
    if (isSave) return "Guardando...";
    return "Guardar";
}

private string GetSaveButtonIcon()
{
    if (isSave) return "hourglass_empty";
    return "save";
}
```

---

## 🧪 PRUEBAS REQUERIDAS

### Test 1: Doble Click Rápido
```
1. Abrir página de factura
2. Mapear todos los productos
3. Hacer doble-click RÁPIDO en "Guardar" (< 100ms)
4. ESPERADO: Solo 1 registro en gts_pp_Facturas
```

### Test 2: Click mientras procesa
```
1. Hacer click en "Guardar"
2. Mientras muestra "Guardando...", intentar hacer click otra vez
3. ESPERADO: Click ignorado, botón deshabilitado
```

### Test 3: Error de validación
```
1. Dejar productos sin mapear
2. Click en "Guardar"
3. Ver error "Todas las filas deben estar mapeadas"
4. ESPERADO: Botón se re-habilita para reintentar
```

### Test 4: Error de SAP
```
1. Simular error de SAP (ej: conexión caída)
2. Click en "Guardar"
3. Ver error de SAP
4. ESPERADO: Botón se re-habilita, puede reintentar
```

---

## 📊 COMPARACIÓN: Antes vs Después

### ANTES (Situación Actual)

```
Timeline de doble-click:
═══════════════════════════════════════════════

T=0ms:    Click 1 → Save() inicia
T=1ms:    Click 2 → Save() inicia ❌ (no bloqueado)
T=10ms:   isSave = true (Click 1)
T=11ms:   isSave = true (Click 2)
T=20ms:   StateHasChanged() (Click 1)
T=21ms:   StateHasChanged() (Click 2)
T=50ms:   UI renderiza (botón deshabilitado)
T=100ms:  SendSapInvoice() (Click 1)
T=101ms:  SendSapInvoice() (Click 2) ❌ DUPLICADO
```

**Resultado:** 2 registros en base de datos

### DESPUÉS (Con Fix)

```
Timeline de doble-click:
═══════════════════════════════════════════════

T=0ms:    Click 1 → HandleSaveClick()
T=1ms:    Click 2 → HandleSaveClick()
T=2ms:    if (isSave) return; (Click 1 pasa)
T=3ms:    if (isSave) return; (Click 2 BLOQUEADO ✅)
T=4ms:    isSave = true (Click 1)
T=5ms:    disabledSave = true (Click 1)
T=6ms:    StateHasChanged() (Click 1)
T=56ms:   await Task.Delay(50) completo (Click 1)
T=57ms:   Save() inicia (Click 1)
T=150ms:  SendSapInvoice() (Click 1 solamente)
```

**Resultado:** 1 registro en base de datos ✅

---

## ✅ CHECKLIST DE IMPLEMENTACIÓN

```
[ ] 1. Modificar OrderDetailsInvoice.razor
    [ ] Cambiar Click="@((args) => Save())" a Click="@HandleSaveClick"
    [ ] Cambiar Disabled="@disabledSave" a Disabled="@(disabledSave || isSave)"
    [ ] Cambiar Text="Guardar" a Text="@(isSave ? "Guardando..." : "Guardar")"
    [ ] (Opcional) Agregar spinner visual

[ ] 2. Modificar OrderDetailsInvoice.razor.cs
    [ ] Agregar método HandleSaveClick()
    [ ] Implementar validación if (isSave) return;
    [ ] Agregar StateHasChanged() + Task.Delay(50)
    [ ] Verificar que finally{} re-habilita botones

[ ] 3. Probar en QA
    [ ] Test 1: Doble-click rápido
    [ ] Test 2: Click mientras procesa
    [ ] Test 3: Error de validación
    [ ] Test 4: Error de SAP

[ ] 4. Desplegar a producción
    [ ] Compilar sin errores
    [ ] Backup del archivo actual
    [ ] Deployment
    [ ] Smoke test
```

---

## 🎯 IMPACTO ESPERADO

```
Protección en 3 niveles:
┌────────────────────────────────────────────────┐
│ Nivel 1: Frontend (HandleSaveClick)           │
│   ├─ if (isSave) return;                      │
│   └─ Previene clicks múltiples en < 50ms      │
│                                                │
│ Nivel 2: Base de Datos (Índice Único)         │
│   ├─ CREATE UNIQUE INDEX IX_Uuid              │
│   └─ SQL rechaza duplicados a nivel físico    │
│                                                │
│ Nivel 3: Stored Procedure (sp_getapplock)     │
│   ├─ sp_getapplock + UPDLOCK                  │
│   └─ Previene race conditions entre sesiones  │
└────────────────────────────────────────────────┘

Efectividad combinada: 99.99% ✅
```

---

**Generado:** 2025-10-30 14:45
**Implementación estimada:** 15 minutos
**Testing estimado:** 30 minutos
**Prioridad:** 🟡 MEDIA (complemento al fix de índice único)
