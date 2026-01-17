# 📋 CLAUDE.md - Configuración y Comandos del Proyecto Portal de Proveedores

## 🚀 Comandos de Desarrollo

### **Compilación y Ejecución**
```bash
# Compilar el proyecto completo
dotnet build

# Ejecutar la aplicación en desarrollo  
cd SupplierPortal && dotnet run

# Limpiar build cache
dotnet clean
```

### **Testing y Calidad**
```bash
# Ejecutar pruebas (cuando estén configuradas)
dotnet test

# Verificar formato de código
dotnet format --verify-no-changes
```

## 🛠️ Estructura del Proyecto

### **Proyectos Principales**
- `SupplierPortal` - Aplicación Blazor Server principal
- `SupplierPortal.Abstractions` - Interfaces y modelos compartidos
- `SupplierPortal.Core` - Lógica de negocio y servicios
- `SupplierPortal.ProviderData` - Capa de datos y acceso SAP

### **Archivos de Configuración Importantes**
- `appsettings.json` - Configuración de la aplicación (contiene datos de BD de pruebas)
- `.mcp.json` - Configuración MCP para base de datos (contiene datos de BD de pruebas)

## 📊 Funcionalidades Implementadas

### **Sistema de Órdenes de Compra**
- ✅ Visualización de órdenes de compra SAP
- ✅ Detalle de líneas de orden con estados
- ✅ **Exportación PDF mejorada** (implementado en feature/enhanced-pdf-order-details)
  - Encabezado completo con información contextual
  - Centro/Planta y Plaza de destino
  - Información del cliente correctamente etiquetada
  - Diseño profesional con separación visual
- ✅ Exportación a Excel
- ✅ Sistema de rechazo de líneas de orden

### **Sistema de Usuarios**
- ✅ Gestión completa de usuarios
- ✅ Diferentes roles: Administrador, Comprador, Proveedor
- ✅ Sistema de bloqueo/desbloqueo de usuarios

### **Integración SAP**
- ✅ Conexión con servicios SAP
- ✅ Obtención de órdenes de compra
- ✅ Procesamiento de estados y rechazos

## 🔧 Mejoras Recientes

### **🆕 Fix: Estado "Entregado-Facturado Parcial"** (Branch actual)
**Commit**: `d3e20ea` - `fix: Habilita checkbox para estado "Entregado-Facturado Parcial"`
**Fecha**: 03/10/2025

**Archivos modificados:**
- `SupplierPortal/Components/Pages/Orders.razor` (línea 63)

**Problema resuelto:**
- Checkbox bloqueado para órdenes con estado "Entregado-Facturado Parcial"
- Proveedores no podían ingresar segunda/tercera facturas
- Estado se genera cuando hay líneas entregadas+facturadas y líneas entregadas+pendientes

**Solución:**
- Agregado estado "Entregado-Facturado Parcial" a validación del checkbox
- Flujo completo validado hasta envío a SAP
- No existen otras validaciones de estado que bloqueen el proceso

---

### **🆕 Fix: Filtrado de Recepciones Ya Facturadas** (Branch actual)
**Commits**: PENDIENTE
**Fecha**: 07/10/2025

**Archivos nuevos:**
- `InvoicedReceiptKey.cs` - Modelo de clave única de recepción facturada
- `InvoicedReceiptData.cs` - DTO para mapear resultado del SP
- `spGetInvoicedReceipts.cs` - Wrapper del stored procedure
- `GTS_PRC_ObtenerRecepcionesFacturadas.sql` - Stored procedure con OPENJSON

**Archivos modificados:**
- `IOrderServices.cs:56` - Nueva firma de método
- `OrderServices.cs:231-285` - Implementación GetInvoicedReceiptsByOrders
- `SAPService.cs:275-399` - 3 métodos (GetOrderDetailsComparisonData, GetInvoicedReceipts, GetReceiptsDetails)

**Problema resuelto:**
- Al cargar segunda factura para orden "Entregado-Facturado Parcial", el total de la OC incluía recepciones ya facturadas
- Botón GUARDAR nunca se habilitaba por validación de tolerancia

**Solución:**
- Implementado sistema de filtrado de recepciones basado en JSON guardado en gts_pp_Facturas
- Clave única: NumeroEntrada + EjercicioFiscal + NoPartida
- Stored Procedure con validación ISJSON() para evitar errores con JSON corrupto
- Degradación graceful: si falla, funciona como antes
- Logging completo para debugging

**Documentación generada:**
- `DOCUMENTO_MAESTRO_FIX_SEGUNDA_FACTURA.md` - Documento maestro consolidado
- `DIAGNOSTICO_PROBLEMA_SEGUNDA_FACTURA_TOTAL_INCORRECTO.md` - Análisis del problema
- `FLUJO_DETALLADO_EXCLUSION_RECEPCIONES_FACTURADAS.md` - Flujo técnico detallado
- `REPORTE_COMPLETO_IMPLEMENTACION_FIX_SEGUNDA_FACTURA.md` - Reporte de implementación
- `SIMULACION_COMPLETA_FIX_SEGUNDA_FACTURA.md` - Simulación con datos ficticios
- `RESUMEN_IMPLEMENTACION_FIX_SEGUNDA_FACTURA.md` - Resumen ejecutivo

**Estado:** ✅ IMPLEMENTADO - Compilado sin errores - Pendiente deploy a BD y testing

---

### **🆕 Fix: Prevención de Duplicados en Facturas + Security Headers** (Branch actual)
**Fecha**: 30/10/2025
**Branch**: `fix/estado-entregado-facturado-parcial`
**Estado**: ✅ IMPLEMENTADO - Desplegado en test (PBAQATS)

#### Problema: Duplicados en gts_pp_Facturas
**Síntomas**:
- 437 UUIDs con duplicados (1,470 registros duplicados en producción)
- Usuarios hacen doble/triple click en botón Guardar
- Race conditions crean múltiples registros en BD
- sp_getapplock previene duplicados en SAP pero no en BD local

**Archivos modificados**:
- `SupplierPortal/Components/Pages/OrderDetailsInvoice.razor.cs` (líneas 346-371)
  - Nuevo método `HandleSaveClick()` con protección anti-doble-click
  - Flags `isSave`, `disabledSave`, `disabledSelect` se setean ANTES de await
  - `StateHasChanged()` fuerza actualización UI inmediata
  - Delay de 50ms para renderizado visual
- `SupplierPortal/Components/Pages/OrderDetailsInvoice.razor` (líneas 159-166)
  - Botón usa `HandleSaveClick` en lugar de `Save()`
  - Texto dinámico: "Guardando..." vs "Guardar"
  - Icono dinámico: "hourglass_empty" vs "save"
  - Disabled cuando `isSave || disabledSave`

**Solución Implementada - 3 Capas de Protección**:
1. ✅ **BD**: sp_getapplock (ya desplegado en producción 2025-10-30)
2. ✅ **Frontend**: HandleSaveClick() previene doble-click
3. ✅ **Validaciones existentes**: Backend valida antes de insertar

**Lógica de Limpieza Histórica**:
- ✅ **CORREGIDA**: Prioriza registros con DocumentoIdSAP (enviados a SAP)
- ⚠️ **ERROR DETECTADO**: Lógica MIN(Id) habría eliminado 264 facturas válidas
- ✅ **FIX**: Mantener registros con DocumentoIdSAP, eliminar reintentos fallidos
- ⏳ **DIFERIDA**: Limpieza histórica pospuesta (prevención es prioridad)

**Documentación generada**:
- `RESUMEN_COMPLETO_FIXES_IMPLEMENTADOS.md` - Documento maestro
- `PLAN_DEPLOYMENT_PRODUCCION.md` - Checklist de deployment
- `QUERY_MONITOREO_NUEVOS_DUPLICADOS.sql` - Query para monitoreo 48h
- `LOGICA_CORRECTA_LIMPIEZA.sql` - Lógica corregida de limpieza
- `ERROR_CRITICO_LOGICA_MIN_ID.md` - Documentación del error detectado
- `ANALISIS_CASOS_SIMILARES_INFORME.md` - Análisis de 437 UUIDs duplicados

**Métricas**:
- Duplicados históricos: 437 UUIDs, 1,470 registros
- Patrón típico: 1-3 reintentos por factura
- Caso extremo: 26 registros para 1 UUID
- Objetivo: 0 duplicados nuevos después del fix

---

### **🔒 Seguridad: HTTP Security Headers - Capa 1** (Branch actual)
**Fecha**: 30/10/2025
**Branch**: `fix/estado-entregado-facturado-parcial`
**Estado**: ✅ IMPLEMENTADO - Listo para testing

**Archivos nuevos**:
- `SupplierPortal/Middleware/SecurityHeadersMiddleware.cs` - Middleware de security headers

**Archivos modificados**:
- `SupplierPortal/Program.cs`:
  - Línea 3: `using SupplierPortal.Middleware;`
  - Líneas 42-44: `app.UseSecurityHeaders();`

**Headers implementados**:
1. **X-Content-Type-Options**: `nosniff` - Previene MIME type sniffing
2. **X-Frame-Options**: `SAMEORIGIN` - Protege contra Clickjacking
3. **X-XSS-Protection**: `1; mode=block` - Habilita filtro XSS del navegador
4. **Referrer-Policy**: `strict-origin-when-cross-origin` - Controla fuga de información
5. **Permissions-Policy**: `geolocation=(), microphone=(), camera=()` - Deshabilita features peligrosas
6. **Content-Security-Policy**: CSP básico con soporte para Blazor Server
7. **Strict-Transport-Security**: `max-age=31536000; includeSubDomains` - Fuerza HTTPS

**Impacto de seguridad**:
- ✅ Protección contra Clickjacking
- ✅ Protección contra MIME sniffing
- ✅ Filtro XSS habilitado
- ✅ Control de información en referrer
- ✅ Features peligrosas deshabilitadas
- ✅ CSP básico implementado
- ✅ HSTS habilitado en producción

**Score estimado**: B+ / A- (según securityheaders.com)

**Documentación**:
- `SECURITY_HEADERS_IMPLEMENTACION.md` - Documentación completa de headers

**Validación**:
```powershell
# Ver headers en respuesta HTTP
curl -I https://localhost:7259 | Select-String -Pattern "X-"
```

---

### **Feature: Enhanced PDF Order Details**
**Commit**: `22ba76d` - `feat: Mejora completa del sistema de generación PDF para órdenes de compra`

**Archivos modificados:**
- `OrderDetails.razor.cs` - Método Export() mejorado con headerInfo completo
- `IFileServices.cs` - Nueva sobrecarga ExportPdf() para contexto adicional
- `FileServices.cs` - Implementación sobrecarga con información de encabezado
- `ExtensionExcel.cs` - Método GeneratePdf() con diseño profesional de PDF

**Mejoras implementadas:**
- PDF incluye información completa de la orden (número, estado, fechas, totales)
- Centro/Planta de destino visible (código + descripción)
- Plaza de destino visible (código + descripción)
- Información del cliente correctamente etiquetada
- Diseño profesional con separación visual entre secciones

## ⚠️ Notas Importantes

### **Configuraciones de Base de Datos**
- Los archivos `appsettings.json` y `.mcp.json` contienen configuraciones de BD de pruebas
- **NO incluir estos archivos en commits de producción**
- La conexión apunta a Hamachi VPN IP: 25.35.122.51

### **Proceso de Desarrollo**
1. Crear feature branch para nuevas funcionalidades
2. Implementar y probar cambios
3. Hacer commit sin incluir archivos de configuración de BD
4. Subir branch para revisión del Gerente de Desarrollo
5. Esperar aprobación antes del merge

## 📚 Recursos Adicionales

### **Documentación Generada**

#### **Sistema de Órdenes y Facturas**
- `REPORTE_DETALLADO_PDF.md` - Análisis completo de la implementación PDF
- `REPORTE_FIX_DESCUENTOS_XML.md` - Fix para validación de descuentos en XML de facturas
- `ANALISIS_VALIDACION_COSTOS_FACTURAS.md` - Análisis del sistema de validación de costos
- `ANALISIS_PROFUNDO_MIRO_FACTURACION.md` - Análisis de integración con SAP MIRO
- `ANALISIS_IMPACTO_ELIMINAR_RESTRICCION_TOLERANCIA.md` - Análisis de impacto del cambio de tolerancia
- `CHANGELOG_TOLERANCIA_FACTURAS.md` - Registro del cambio implementado en validación de tolerancia

#### **Sistema de Usuarios**
- `USER_BLOCKING_SYSTEM_ANALYSIS.md` - Análisis del sistema de usuarios
- `USER_STATUS_TRACE_LOG.md` - Log de estados de usuario

#### **Problemas y Análisis**
- `REPORTE_PROBLEMA_SUCURSALES.md` - Análisis completo del problema de sucursales vacías

#### **🆕 Problema Facturas Duplicadas** (Carpeta completa)
**Ubicación**: `Problema Facturas Duplicadas/`

**Documentos Principales**:
- `RESUMEN_COMPLETO_FIXES_IMPLEMENTADOS.md` - 📋 **DOCUMENTO MAESTRO** - Resumen ejecutivo completo
- `PLAN_DEPLOYMENT_PRODUCCION.md` - 🚀 Checklist de deployment a producción
- `SECURITY_HEADERS_IMPLEMENTACION.md` - 🔒 Documentación completa de security headers
- `RESUMEN_PRE_COMMIT_BITBUCKET.md` - 📦 Resumen del commit enviado a Bitbucket

**Análisis y Diagnóstico**:
- `ERROR_CRITICO_LOGICA_MIN_ID.md` - Error crítico detectado en lógica de limpieza
- `ANALISIS_CASOS_SIMILARES_INFORME.md` - Análisis de 437 UUIDs con duplicados
- `REPORTE_DATA_SCIENCE_DUPLICADOS.md` - Análisis estadístico de duplicados
- `DIAGNOSTICO_POST_DEPLOYMENT.md` - Validación post-deployment de sp_getapplock

**Scripts SQL**:
- `QUERY_MONITOREO_NUEVOS_DUPLICADOS.sql` - 🔍 Query para monitoreo 48h en test/producción
- `LOGICA_CORRECTA_LIMPIEZA.sql` - Lógica corregida para limpieza de duplicados históricos
- `GTS_PRC_GuardarFactura_FIX_APPLOCK.sql` - SP con sp_getapplock implementado
- `DEPLOYMENT_PRODUCCION_GTS_PRC_GuardarFactura.sql` - Script de deployment a producción

**Scripts de Análisis Python**:
- `analizar_casos_similares.py` - Análisis de patrones de duplicados
- `analisis_data_science_duplicados.py` - Análisis estadístico avanzado
- `analizar_duplicados.py` - Generador de reportes de duplicados

**Archivos Excel de Análisis**:
- `Casos Similares.xlsx` - 437 UUIDs con duplicados analizados
- `Duplicados.xlsx` - Datos de duplicados para análisis

**Total**: 70+ archivos de documentación, análisis, queries y scripts

### **URLs de Desarrollo**
- Aplicación local: `https://localhost:7259` (puerto puede variar)
- Pull Request duplicados + security: https://bitbucket.org/devconssa/portal_proveedores/pull-requests/new?source=fix/bonificacion-analisis-profundo&t=1

### **🔗 Referencias Rápidas**

#### **Para Monitoreo Post-Deployment**
```sql
-- Ejecutar en PBAQATS (test) o GTS (producción)
-- Ver: Problema Facturas Duplicadas/QUERY_MONITOREO_NUEVOS_DUPLICADOS.sql
SELECT Uuid, COUNT(*) as Total
FROM gts_pp_Facturas
WHERE CAST(FechaCompracion AS DATE) = CAST(GETDATE() AS DATE)
GROUP BY Uuid HAVING COUNT(*) > 1;
```

#### **Para Validar Security Headers**
```bash
# Chrome DevTools: F12 → Network → Headers → Response Headers
# O usar curl:
curl -I https://localhost:7259 | Select-String -Pattern "X-"
```

#### **Para Deployment a Producción**
1. Ver checklist completo: `Problema Facturas Duplicadas/PLAN_DEPLOYMENT_PRODUCCION.md`
2. Ejecutar monitoreo 48h en test primero
3. Validar 0 duplicados nuevos
4. Seguir fase de deployment

## 🎯 Estado del Proyecto

**Última actualización**: 30/10/2025
**Branch activo**: `fix/bonificacion-analisis-profundo`
**Último commit**: `6495f34` - "feat: Implementa prevención de duplicados en facturas + security headers HTTP"
**Estado**: ✅ Subido a Bitbucket - Listo para revisión y PR

**Cambios recientes**:
- ✅ Fix frontend HandleSaveClick (prevención doble-click)
- ✅ Security headers HTTP implementados (7 headers)
- ✅ Documentación completa (70+ archivos)
- ✅ Compilación exitosa (0 errores)
- ⏳ Pendiente: Monitoreo 48h en test + deployment a producción

**Próximos pasos**:
1. Crear Pull Request en Bitbucket
2. Monitorear test por 48 horas (usar query de monitoreo)
3. Revisión del Gerente de Desarrollo
4. Deployment a producción (seguir checklist)

## 🔧 Problemas Identificados y Solucionados

### **Problema Sucursales Vacías** (07/09/2025)
**Causa:** Códigos Plant de SAP (ej: M002) no existen en tabla `gcs_Sucursales`  
**Impacto:** Campo Sucursal vacío, navegación a detalles falla  
**Análisis completo:** Ver `REPORTE_PROBLEMA_SUCURSALES.md`  
**Estado:** 🔍 Documentado - Pendiente implementación de solución

### **Fix Validación Descuentos XML** (07/09/2025)
**Causa:** Sistema usaba precio bruto en lugar de precio neto con descuentos aplicados  
**Impacto:** Error "fuera del rango de tolerancia" en facturas con descuentos válidos  
**Solución:** Cálculo de precio unitario basado en (Importe - Descuento) / Cantidad  
**Análisis completo:** Ver `REPORTE_FIX_DESCUENTOS_XML.md`  
**Estado:** ✅ Implementado - Pendiente aprobación Gerente de Desarrollo

### **🆕 Optimización Validación de Tolerancia en Facturas** (07/09/2025)
**Problema:** Sistema rechazaba facturas con precios menores a la OC (descuentos beneficiosos)  
**Causa:** Validación bidireccional innecesaria que bloqueaba oportunidades de ahorro  
**Solución:** Eliminación de restricción inferior, mantener solo validación de sobrecostos  
**Impacto:** Acepta todas las facturas con descuentos, protege contra sobrecostos  
**Archivos modificados:** `OrderDetailsInvoice.razor.cs` línea 391-398  
**Análisis completo:** Ver `ANALISIS_VALIDACION_COSTOS_FACTURAS.md` y `ANALISIS_IMPACTO_ELIMINAR_RESTRICCION_TOLERANCIA.md`  
**Estado:** ✅ IMPLEMENTADO - Compilado y verificado sin errores