using OfficeOpenXml;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using System;
using System.Data;
using System.Globalization;
using System.Reflection;
namespace SupplierPortal.Abstractions.Helpers
{
    public class ExtensionExcel
    {
        public static byte[] GeneratePdf<T>(string name, List<T> datas, List<TableColumn> columnNames)
        {
            try
            {

                int offsett = 20;
                int pageNumber = 1;
                int totalPages = 1; // Se calculará después
                double pageTopMargin = 50;
                double pageBottomMargin = 60; // Espacio para pie de página

                // Crear un documento PDF
                PdfDocument document = new PdfDocument();
                document.Info.Title = name;
                // Crear primera página
                PdfPage page = document.AddPage();
                page.Size = PdfSharpCore.PageSize.Letter;
                page.Orientation = PdfSharpCore.PageOrientation.Landscape;
                // Crear un objeto XGraphics para dibujar en la página
                XGraphics gfx = XGraphics.FromPdfPage(page);
                XFont headerFont = new XFont("Arial", 8, XFontStyle.Bold);
                XFont bodyFont = new XFont("Arial", 8, XFontStyle.Regular);
                XFont footerFont = new XFont("Arial", 7, XFontStyle.Regular);
                List<KeyValuePair<string, Type>> columns = ExtensionExcel.GetProperties<T>(columnNames);

                // Definir los encabezados de la tabla
                string[] headers = columns.Select(x => columnNames.Where(x1 => x1.Name == x.Key).Select(y => y.Title).First()).ToArray();

                // Calcular el ancho máximo de cada columna
                double[] columnWidths = new double[headers.Length];
                for (int i = 0; i < headers.Length; i++)
                {
                    columnWidths[i] = gfx.MeasureString(headers[i], headerFont).Width; // Ancho del encabezado
                }

                // Calcular los anchos basados en los datos
                for (int index = 0; index < datas.Count; index++)
                {
                    List<string> values = GetValues(index, columns, datas, columnNames);

                    for (int i = 0; i < values.Count; i++)
                    {
                        double valueWidth = gfx.MeasureString(values[i], bodyFont).Width; // Ancho del valor
                        if (valueWidth > columnWidths[i])
                        {
                            columnWidths[i] = valueWidth; // Actualizar ancho máximo
                        }
                    }
                }

                // Ajustar el ancho total y recalcular para la distribución
                double totalWidth = offsett; // Margen inicial
                foreach (var width in columnWidths)
                {
                    totalWidth += width;
                }

                // Asegúrate de que el total no exceda el ancho de la página
                if (totalWidth > page.Width - 20) // 20 de margen a cada lado
                {
                    double scalingFactor = (page.Width - 20) / totalWidth;
                    for (int i = 0; i < columnWidths.Length; i++)
                    {
                        columnWidths[i] *= scalingFactor; // Escalar el ancho
                    }
                }

                double startY = pageTopMargin; // Y inicial para la tabla
                double headerHeight = 30;
                double maxPageHeight = page.Height - pageBottomMargin;

                // Función auxiliar para dibujar encabezados de tabla
                Action drawTableHeaders = () =>
                {
                    // Dibujar el fondo del encabezado en azul
                    XBrush headerBrush = new XSolidBrush(XColor.FromArgb(0, 33, 74));
                    gfx.DrawRectangle(headerBrush, 20, startY, page.Width - 40, headerHeight);

                    // Dibujar el texto del encabezado en blanco
                    XBrush headerTextBrush = XBrushes.White;
                    for (int i = 0; i < headers.Length; i++)
                    {
                        gfx.DrawString(headers[i], headerFont, headerTextBrush,
                            new XRect(20 + GetColumnOffset(i, columnWidths), startY + 5, columnWidths[i], headerHeight),
                            XStringFormats.TopLeft);
                    }
                    startY += headerHeight + 5;
                };

                // Función auxiliar para dibujar pie de página
                Action<int, int> drawFooter = (currentPage, totalPgs) =>
                {
                    string footerText = $"Página {currentPage}" + (totalPgs > 0 ? $" de {totalPgs}" : "");
                    gfx.DrawString(footerText, footerFont, XBrushes.Gray,
                        new XRect(0, page.Height - 30, page.Width, 20),
                        XStringFormats.TopCenter);
                };

                // Dibujar encabezados de la primera página
                drawTableHeaders();

                // Calcular cuántas líneas caben por página
                double availableHeight = maxPageHeight - startY;
                int linesPerPage = (int)(availableHeight / offsett);
                totalPages = (int)Math.Ceiling((double)datas.Count / linesPerPage);


                // Dibujar cada registro en la tabla
                XPen customPen = new XPen(XColor.FromArgb(0, 33, 74));

                for (int index = 0; index < datas.Count; index++)
                {
                    // Verificar si necesitamos una nueva página
                    if (startY + offsett > maxPageHeight)
                    {
                        // Dibujar línea final en la página actual
                        gfx.DrawLine(customPen, offsett, startY, page.Width - offsett, startY);

                        // Dibujar pie de página
                        drawFooter(pageNumber, totalPages);

                        // Crear nueva página
                        pageNumber++;
                        page = document.AddPage();
                        page.Size = PdfSharpCore.PageSize.Letter;
                        page.Orientation = PdfSharpCore.PageOrientation.Landscape;
                        gfx = XGraphics.FromPdfPage(page);

                        // Reiniciar posición Y y dibujar encabezados
                        startY = pageTopMargin;
                        drawTableHeaders();

                    }

                    // Dibujar la fila de datos
                    List<string> values = GetValues(index, columns, datas, columnNames);

                    for (int i = 0; i < values.Count; i++)
                    {
                        gfx.DrawString(values[i], bodyFont, XBrushes.Black,
                            new XRect(offsett + GetColumnOffset(i, columnWidths), startY, columnWidths[i], offsett),
                            XStringFormats.TopLeft);
                    }
                    startY += offsett;
                }

                // Dibujar línea final y pie de página en la última página
                gfx.DrawLine(customPen, offsett, startY, page.Width - offsett, startY);
                drawFooter(pageNumber, totalPages);

                // Guardar el documento en un MemoryStream
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    document.Save(memoryStream, false);
                    var pdfBytes = memoryStream.ToArray();
                    return pdfBytes;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static byte[] GeneratePdf<T>(string name, List<T> datas, List<TableColumn> columnNames, object headerInfo)
        {
            try
            {

                int offsett = 20;
                int pageNumber = 1;
                int totalPages = 1; // Se calculará después
                double pageTopMargin = 30;
                double pageBottomMargin = 60; // Espacio para pie de página
                bool isFirstPage = true;

                // Crear un documento PDF
                PdfDocument document = new PdfDocument();
                document.Info.Title = name;
                // Crear primera página
                PdfPage page = document.AddPage();
                page.Size = PdfSharpCore.PageSize.Letter;
                page.Orientation = PdfSharpCore.PageOrientation.Landscape;
                // Crear un objeto XGraphics para dibujar en la página
                XGraphics gfx = XGraphics.FromPdfPage(page);
                XFont titleFont = new XFont("Arial", 14, XFontStyle.Bold);
                XFont headerInfoFont = new XFont("Arial", 10, XFontStyle.Regular);
                XFont headerFont = new XFont("Arial", 8, XFontStyle.Bold);
                XFont bodyFont = new XFont("Arial", 8, XFontStyle.Regular);
                XFont footerFont = new XFont("Arial", 7, XFontStyle.Regular);

                // Variables para guardar información del encabezado
                string noOrden = "N/A";
                string fechaGenStr = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                string usuarioGeneracion = "Sistema";

                // ✅ FUNCIÓN PARA DIBUJAR ENCABEZADO CONTEXTUAL
                Func<bool, double> drawContextHeader = (fullHeader) =>
                {
                    double currentY = pageTopMargin;

                    if (headerInfo != null && fullHeader)
                    {
                        // Extraer información del headerInfo usando reflection
                        var headerType = headerInfo.GetType();
                        noOrden = headerType.GetProperty("NoOrden")?.GetValue(headerInfo)?.ToString() ?? "N/A";
                        var estado = headerType.GetProperty("Estado")?.GetValue(headerInfo)?.ToString() ?? "N/A";
                        var proveedorNombre = headerType.GetProperty("ProveedorNombre")?.GetValue(headerInfo)?.ToString() ?? "N/A";
                        var proveedorRFC = headerType.GetProperty("ProveedorRFC")?.GetValue(headerInfo)?.ToString() ?? "N/A";
                        var centroCodigo = headerType.GetProperty("CentroCodigo")?.GetValue(headerInfo)?.ToString() ?? "N/A";
                        var centroNombre = headerType.GetProperty("CentroNombre")?.GetValue(headerInfo)?.ToString() ?? "N/A";
                        var plazaCodigo = headerType.GetProperty("PlazaCodigo")?.GetValue(headerInfo)?.ToString() ?? "N/A";
                        var plazaNombre = headerType.GetProperty("PlazaNombre")?.GetValue(headerInfo)?.ToString() ?? "N/A";
                        var fechaCreacion = headerType.GetProperty("FechaCreacion")?.GetValue(headerInfo);
                        var fechaEntrega = headerType.GetProperty("FechaEntrega")?.GetValue(headerInfo);
                        var moneda = headerType.GetProperty("Moneda")?.GetValue(headerInfo)?.ToString() ?? "N/A";
                        var total = headerType.GetProperty("Total")?.GetValue(headerInfo);
                        var tipoOrden = headerType.GetProperty("TipoOrden")?.GetValue(headerInfo)?.ToString() ?? "N/A";
                        var tipoOrdenDesc = headerType.GetProperty("TipoOrdenDesc")?.GetValue(headerInfo)?.ToString() ?? "N/A";
                        var fechaGeneracion = headerType.GetProperty("FechaGeneracion")?.GetValue(headerInfo);
                        usuarioGeneracion = headerType.GetProperty("UsuarioGeneracion")?.GetValue(headerInfo)?.ToString() ?? "Sistema";
                        fechaGenStr = fechaGeneracion is DateTime dtGen ? dtGen.ToString("dd/MM/yyyy HH:mm:ss") : DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

                        // Título principal
                        gfx.DrawString($"ORDEN DE COMPRA #{noOrden}", titleFont, XBrushes.Black,
                            new XRect(0, currentY, page.Width, 20), XStringFormats.TopCenter);
                        currentY += 35;

                        // Información del cliente y orden (línea 1)
                        gfx.DrawString($"Cliente: {proveedorNombre}", headerInfoFont, XBrushes.Black,
                            new XRect(30, currentY, 350, 15), XStringFormats.TopLeft);
                        gfx.DrawString($"Estado: {estado}", headerInfoFont, XBrushes.Black,
                            new XRect(400, currentY, 200, 15), XStringFormats.TopLeft);
                        currentY += 18;

                        // RFC del cliente y Tipo de orden (línea 2)
                        gfx.DrawString($"RFC Cliente: {proveedorRFC}", headerInfoFont, XBrushes.Black,
                            new XRect(30, currentY, 350, 15), XStringFormats.TopLeft);
                        gfx.DrawString($"Tipo: {tipoOrden} - {tipoOrdenDesc}", headerInfoFont, XBrushes.Black,
                            new XRect(400, currentY, 300, 15), XStringFormats.TopLeft);
                        currentY += 18;

                        // Centro/Planta (línea 3)
                        gfx.DrawString($"Centro/Planta: {centroCodigo} - {centroNombre}", headerInfoFont, XBrushes.Black,
                            new XRect(30, currentY, 500, 15), XStringFormats.TopLeft);
                        currentY += 18;

                        // Plaza (línea 4)
                        gfx.DrawString($"Plaza: {plazaCodigo} - {plazaNombre}", headerInfoFont, XBrushes.Black,
                            new XRect(30, currentY, 500, 15), XStringFormats.TopLeft);
                        currentY += 18;

                        // Fechas (línea 5)
                        var fechaCreacionStr = fechaCreacion is DateTime dtCreacion ? dtCreacion.ToString("dd/MM/yyyy") : "N/A";
                        var fechaEntregaStr = fechaEntrega is DateTime dtEntrega ? dtEntrega.ToString("dd/MM/yyyy") : "N/A";
                        gfx.DrawString($"Fecha Orden: {fechaCreacionStr}", headerInfoFont, XBrushes.Black,
                            new XRect(30, currentY, 250, 15), XStringFormats.TopLeft);
                        gfx.DrawString($"Fecha Entrega: {fechaEntregaStr}", headerInfoFont, XBrushes.Black,
                            new XRect(280, currentY, 250, 15), XStringFormats.TopLeft);
                        currentY += 18;

                        // Total (línea 6)
                        var totalStr = total != null ? $"{total:C} {moneda}" : "N/A";
                        gfx.DrawString($"Total: {totalStr}", headerInfoFont, XBrushes.Black,
                            new XRect(30, currentY, 300, 15), XStringFormats.TopLeft);
                        currentY += 25;

                        // Línea separadora
                        XPen separatorPen = new XPen(XColor.FromArgb(0, 33, 74), 1);
                        gfx.DrawLine(separatorPen, 30, currentY, page.Width - 30, currentY);
                        currentY += 15;

                        return currentY;
                    }
                    else if (!fullHeader && headerInfo != null)
                    {
                        // En páginas subsecuentes, solo mostrar título resumido
                        gfx.DrawString($"ORDEN DE COMPRA #{noOrden} (Continuación - Página {pageNumber})",
                            headerInfoFont, XBrushes.Black,
                            new XRect(0, currentY, page.Width, 20), XStringFormats.TopCenter);
                        return currentY + 30;
                    }

                    return currentY;
                };

                // Dibujar encabezado contextual en primera página
                double currentY = drawContextHeader(isFirstPage);

                List<KeyValuePair<string, Type>> columns = ExtensionExcel.GetProperties<T>(columnNames);

                // Definir los encabezados de la tabla
                string[] headers = columns.Select(x => columnNames.Where(x1 => x1.Name == x.Key).Select(y => y.Title).First()).ToArray();

                // Calcular el ancho máximo de cada columna
                double[] columnWidths = new double[headers.Length];
                for (int i = 0; i < headers.Length; i++)
                {
                    columnWidths[i] = gfx.MeasureString(headers[i], headerFont).Width;
                }

                // Calcular los anchos basados en los datos
                for (int index = 0; index < datas.Count; index++)
                {
                    List<string> values = GetValues(index, columns, datas, columnNames);
                    for (int i = 0; i < values.Count; i++)
                    {
                        double valueWidth = gfx.MeasureString(values[i], bodyFont).Width;
                        if (valueWidth > columnWidths[i])
                        {
                            columnWidths[i] = valueWidth;
                        }
                    }
                }

                // Ajustar el ancho total y recalcular para la distribución
                double totalWidth = offsett;
                foreach (var width in columnWidths)
                {
                    totalWidth += width;
                }

                if (totalWidth > page.Width - 20)
                {
                    double scalingFactor = (page.Width - 20) / totalWidth;
                    for (int i = 0; i < columnWidths.Length; i++)
                    {
                        columnWidths[i] *= scalingFactor;
                    }
                }

                double startY = currentY + 10;
                double headerHeight = 30;
                double maxPageHeight = page.Height - pageBottomMargin;

                // Función auxiliar para dibujar encabezados de tabla
                Action drawTableHeaders = () =>
                {
                    // Dibujar el fondo del encabezado de la tabla en azul
                    XBrush headerBrush = new XSolidBrush(XColor.FromArgb(0, 33, 74));
                    gfx.DrawRectangle(headerBrush, 20, startY, page.Width - 40, headerHeight);

                    // Dibujar el texto del encabezado de la tabla en blanco
                    XBrush headerTextBrush = XBrushes.White;
                    for (int i = 0; i < headers.Length; i++)
                    {
                        gfx.DrawString(headers[i], headerFont, headerTextBrush,
                            new XRect(20 + GetColumnOffset(i, columnWidths), startY + 5, columnWidths[i], headerHeight),
                            XStringFormats.TopLeft);
                    }
                    startY += headerHeight + 5;
                };

                // Función auxiliar para dibujar pie de página
                Action<int, int> drawFooter = (currentPage, totalPgs) =>
                {
                    double footerY = page.Height - 40;

                    // Línea de información de generación
                    gfx.DrawString($"Generado: {fechaGenStr} | Usuario: {usuarioGeneracion}",
                        footerFont, XBrushes.Gray,
                        new XRect(30, footerY, page.Width - 60, 15), XStringFormats.TopLeft);

                    // Número de página
                    string pageText = $"Página {currentPage}" + (totalPgs > 0 ? $" de {totalPgs}" : "");
                    gfx.DrawString(pageText, footerFont, XBrushes.Gray,
                        new XRect(30, footerY, page.Width - 60, 15), XStringFormats.TopRight);
                };

                // Dibujar encabezados de tabla en primera página
                drawTableHeaders();

                // Calcular cuántas líneas caben por página
                double availableHeightFirstPage = maxPageHeight - startY;
                double availableHeightOtherPages = maxPageHeight - pageTopMargin - 30 - headerHeight - 5; // Espacio para título resumido + encabezados tabla
                int linesFirstPage = (int)(availableHeightFirstPage / offsett);
                int linesOtherPages = (int)(availableHeightOtherPages / offsett);

                // Calcular total de páginas
                if (datas.Count <= linesFirstPage)
                {
                    totalPages = 1;
                }
                else
                {
                    int remainingLines = datas.Count - linesFirstPage;
                    totalPages = 1 + (int)Math.Ceiling((double)remainingLines / linesOtherPages);
                }


                // Dibujar cada registro en la tabla
                XPen customPen = new XPen(XColor.FromArgb(0, 33, 74));

                for (int index = 0; index < datas.Count; index++)
                {
                    // Verificar si necesitamos una nueva página
                    if (startY + offsett > maxPageHeight)
                    {
                        // Dibujar línea final en la página actual
                        gfx.DrawLine(customPen, offsett, startY, page.Width - offsett, startY);

                        // Dibujar pie de página
                        drawFooter(pageNumber, totalPages);

                        // Crear nueva página
                        pageNumber++;
                        isFirstPage = false;
                        page = document.AddPage();
                        page.Size = PdfSharpCore.PageSize.Letter;
                        page.Orientation = PdfSharpCore.PageOrientation.Landscape;
                        gfx = XGraphics.FromPdfPage(page);

                        // Dibujar encabezado resumido en páginas subsecuentes
                        currentY = drawContextHeader(false);

                        // Reiniciar posición Y y dibujar encabezados de tabla
                        startY = currentY + 10;
                        drawTableHeaders();

                    }

                    // Dibujar la fila de datos
                    List<string> values = GetValues(index, columns, datas, columnNames);

                    for (int i = 0; i < values.Count; i++)
                    {
                        gfx.DrawString(values[i], bodyFont, XBrushes.Black,
                            new XRect(offsett + GetColumnOffset(i, columnWidths), startY, columnWidths[i], offsett),
                            XStringFormats.TopLeft);
                    }
                    startY += offsett;
                }

                // Dibujar línea final y pie de página en la última página
                gfx.DrawLine(customPen, offsett, startY, page.Width - offsett, startY);
                drawFooter(pageNumber, totalPages);

                // Guardar el documento en un MemoryStream
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    document.Save(memoryStream, false);
                    var pdfBytes = memoryStream.ToArray();
                        return pdfBytes;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        private static List<string> GetValues<T>(int index,List<KeyValuePair<string, Type>> columns, List<T> datas, List<TableColumn> columnNames)
        {
            var cultureInfo = new System.Globalization.CultureInfo("es-MX");
            List<string> values = new List<string>();
            for (int j = 0; j < columns.Count(); j++)
            {
                var value = GetValue(datas[index], columns[j].Key);
                var stringValue = $"{value}".Trim();
                var underlyingType = columns[j].Value.IsGenericType && columns[j].Value.GetGenericTypeDefinition() == typeof(Nullable<>) ?
                Nullable.GetUnderlyingType(columns[j].Value) : columns[j].Value;
                var typeCode = Type.GetTypeCode(underlyingType);
                if (typeCode == TypeCode.DateTime)
                {
                    if (!string.IsNullOrWhiteSpace(stringValue))
                    {
                        values.Add(((DateTime)value).ToString("dd/MM/yyyy"));
                    }
                }
                else if (typeCode == TypeCode.Boolean)
                {
                    values.Add(stringValue.ToLower());
                }
                else if (IsNumeric(typeCode))
                {
                    stringValue = String.Empty;
                    if (value != null)
                    {
                        string format = columnNames.Where(x => x.Name == columns[j].Key).Select(y => y.Format).FirstOrDefault();
                        if (!string.IsNullOrEmpty(format))
                            stringValue = String.Format(cultureInfo, format, value);
                        stringValue = String.Format(cultureInfo, format, value);
                    }
                    values.Add(stringValue);
                }
                else
                {
                    values.Add(stringValue);
                }
            }
            return values;
        }
        private static double GetColumnOffset(int index, double[] columnWidths)
        {
            double offset = 0;
            for (int i = 0; i < index; i++)
            {
                offset += columnWidths[i]+10;
            }
            return offset;
        }
        public static byte[] GenerateExcel<T>(string name,List<T> datas, List<TableColumn> columnNames)
        {
            try
            {
                var cultureInfo = new System.Globalization.CultureInfo("es-MX");
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                var columns = ExtensionExcel.GetProperties<T>(columnNames);
                using (var excel = new ExcelPackage())
                {

                    var worksheet = excel.Workbook.Worksheets.Add(name);
                    // Escribir encabezados
                    for (int i = 0; i < columns.Count(); i++)
                    {
                        worksheet.Cells[1, i + 1].Value = columnNames.Where(x=>x.Name == columns[i].Key).Select(y=>y.Title).First();
                    }

                    // Escribir datos
                    for (int i = 0; i < datas.Count; i++)
                    {
                        for (int j = 0; j < columns.Count(); j++)
                        {
                            var value = GetValue(datas[i], columns[j].Key);
                            var stringValue = $"{value}".Trim();
                            var underlyingType = columns[j].Value.IsGenericType && columns[j].Value.GetGenericTypeDefinition() == typeof(Nullable<>) ?
                            Nullable.GetUnderlyingType(columns[j].Value) : columns[j].Value;
                            var typeCode = Type.GetTypeCode(underlyingType);
                            switch (typeCode)
                            {
                                case TypeCode.DateTime:
                                    if (!string.IsNullOrWhiteSpace(stringValue))
                                    {
                                        worksheet.Cells[i + 2, j + 1].Value = ((DateTime)value).ToString("dd/MM/yyyy");
                                    }
                                    break;
                                case TypeCode.Boolean:
                                    worksheet.Cells[i + 2, j + 1].Value = stringValue.ToLower();
                                    break;                                                               
                                default:
                                    if (IsNumeric(typeCode))
                                    {
                                        if (value != null)
                                        {
                                            string format = columnNames.Where(x => x.Name == columns[j].Key).Select(y => y.Format).FirstOrDefault();
                                            if(!string.IsNullOrEmpty (format))
                                                stringValue = String.Format(cultureInfo, format, value);                                           
                                        }
                                        worksheet.Cells[i + 2, j + 1].Value = stringValue;
                                    }
                                    else
                                    {
                                        worksheet.Cells[i + 2, j + 1].Value = stringValue;
                                    }
                                    break;
                            }                            
                        }
                    }

                    return excel.GetAsByteArray();
                }
            }
            catch 
            {
                return null;
            }
        }

        public static byte[] GenerateExcel<T>(string name, List<T> datas, List<TableColumn> columnNames, object headerInfo)
        {
            try
            {
                var cultureInfo = new System.Globalization.CultureInfo("es-MX");
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                var columns = ExtensionExcel.GetProperties<T>(columnNames);
                
                using (var excel = new ExcelPackage())
                {
                    var worksheet = excel.Workbook.Worksheets.Add(name);
                    
                    int currentRow = 1;
                    
                    // ✅ AGREGAR ENCABEZADO CON INFORMACIÓN DE LA ORDEN
                    if (headerInfo != null)
                    {
                        // Extraer información del headerInfo usando reflection
                        var headerType = headerInfo.GetType();
                        var noOrden = headerType.GetProperty("NoOrden")?.GetValue(headerInfo)?.ToString() ?? "N/A";
                        var estado = headerType.GetProperty("Estado")?.GetValue(headerInfo)?.ToString() ?? "N/A";
                        var proveedorNombre = headerType.GetProperty("ProveedorNombre")?.GetValue(headerInfo)?.ToString() ?? "N/A";
                        var proveedorRFC = headerType.GetProperty("ProveedorRFC")?.GetValue(headerInfo)?.ToString() ?? "N/A";
                        var centroCodigo = headerType.GetProperty("CentroCodigo")?.GetValue(headerInfo)?.ToString() ?? "N/A";
                        var centroNombre = headerType.GetProperty("CentroNombre")?.GetValue(headerInfo)?.ToString() ?? "N/A";
                        var plazaCodigo = headerType.GetProperty("PlazaCodigo")?.GetValue(headerInfo)?.ToString() ?? "N/A";
                        var plazaNombre = headerType.GetProperty("PlazaNombre")?.GetValue(headerInfo)?.ToString() ?? "N/A";
                        var fechaCreacion = headerType.GetProperty("FechaCreacion")?.GetValue(headerInfo);
                        var fechaEntrega = headerType.GetProperty("FechaEntrega")?.GetValue(headerInfo);
                        var moneda = headerType.GetProperty("Moneda")?.GetValue(headerInfo)?.ToString() ?? "N/A";
                        var total = headerType.GetProperty("Total")?.GetValue(headerInfo);
                        var tipoOrden = headerType.GetProperty("TipoOrden")?.GetValue(headerInfo)?.ToString() ?? "N/A";
                        var tipoOrdenDesc = headerType.GetProperty("TipoOrdenDesc")?.GetValue(headerInfo)?.ToString() ?? "N/A";

                        // Título principal
                        worksheet.Cells[currentRow, 1].Value = $"ORDEN DE COMPRA #{noOrden}";
                        worksheet.Cells[currentRow, 1, currentRow, columns.Count].Merge = true;
                        worksheet.Cells[currentRow, 1].Style.Font.Bold = true;
                        worksheet.Cells[currentRow, 1].Style.Font.Size = 16;
                        worksheet.Cells[currentRow, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        currentRow += 2;

                        // Información del cliente (línea 1)
                        worksheet.Cells[currentRow, 1].Value = $"Cliente: {proveedorNombre}";
                        worksheet.Cells[currentRow, 4].Value = $"Estado: {estado}";
                        currentRow++;

                        // RFC y Tipo (línea 2)
                        worksheet.Cells[currentRow, 1].Value = $"RFC Cliente: {proveedorRFC}";
                        worksheet.Cells[currentRow, 4].Value = $"Tipo: {tipoOrden} - {tipoOrdenDesc}";
                        currentRow++;

                        // Centro/Planta (línea 3)
                        worksheet.Cells[currentRow, 1].Value = $"Centro/Planta: {centroCodigo} - {centroNombre}";
                        currentRow++;

                        // Plaza (línea 4)
                        worksheet.Cells[currentRow, 1].Value = $"Plaza: {plazaCodigo} - {plazaNombre}";
                        currentRow++;

                        // Fechas (línea 5)
                        var fechaCreacionStr = fechaCreacion is DateTime dtCreacion ? dtCreacion.ToString("dd/MM/yyyy") : "N/A";
                        var fechaEntregaStr = fechaEntrega is DateTime dtEntrega ? dtEntrega.ToString("dd/MM/yyyy") : "N/A";
                        worksheet.Cells[currentRow, 1].Value = $"Fecha Orden: {fechaCreacionStr}";
                        worksheet.Cells[currentRow, 4].Value = $"Fecha Entrega: {fechaEntregaStr}";
                        currentRow++;

                        // Total (línea 6)
                        var totalStr = total != null ? $"{total:C} {moneda}" : "N/A";
                        worksheet.Cells[currentRow, 1].Value = $"Total: {totalStr}";
                        currentRow += 2; // Espacio adicional antes de la tabla
                    }

                    // Escribir encabezados de la tabla
                    for (int i = 0; i < columns.Count(); i++)
                    {
                        worksheet.Cells[currentRow, i + 1].Value = columnNames.Where(x => x.Name == columns[i].Key).Select(y => y.Title).First();
                        worksheet.Cells[currentRow, i + 1].Style.Font.Bold = true;
                    }
                    currentRow++;

                    // Escribir datos de la tabla
                    for (int i = 0; i < datas.Count; i++)
                    {
                        for (int j = 0; j < columns.Count(); j++)
                        {
                            var value = GetValue(datas[i], columns[j].Key);
                            var stringValue = $"{value}".Trim();
                            var underlyingType = columns[j].Value.IsGenericType && columns[j].Value.GetGenericTypeDefinition() == typeof(Nullable<>) ?
                                Nullable.GetUnderlyingType(columns[j].Value) : columns[j].Value;
                            var typeCode = Type.GetTypeCode(underlyingType);
                            
                            switch (typeCode)
                            {
                                case TypeCode.DateTime:
                                    if (!string.IsNullOrWhiteSpace(stringValue))
                                    {
                                        worksheet.Cells[currentRow, j + 1].Value = ((DateTime)value).ToString("dd/MM/yyyy");
                                    }
                                    else
                                    {
                                        worksheet.Cells[currentRow, j + 1].Value = stringValue;
                                    }
                                    break;
                                case TypeCode.Decimal:
                                    if (!string.IsNullOrWhiteSpace(stringValue))
                                    {
                                        worksheet.Cells[currentRow, j + 1].Value = ((decimal)value).ToString("C", cultureInfo);
                                    }
                                    else
                                    {
                                        worksheet.Cells[currentRow, j + 1].Value = stringValue;
                                    }
                                    break;
                                case TypeCode.Double:
                                    if (!string.IsNullOrWhiteSpace(stringValue))
                                    {
                                        worksheet.Cells[currentRow, j + 1].Value = ((double)value).ToString("C", cultureInfo);
                                    }
                                    else
                                    {
                                        worksheet.Cells[currentRow, j + 1].Value = stringValue;
                                    }
                                    break;
                                default:
                                    worksheet.Cells[currentRow, j + 1].Value = stringValue;
                                    break;
                            }
                        }
                        currentRow++;
                    }

                    // Agregar pie de página con información de generación
                    if (headerInfo != null)
                    {
                        var headerType = headerInfo.GetType();
                        var fechaGeneracion = headerType.GetProperty("FechaGeneracion")?.GetValue(headerInfo);
                        var usuarioGeneracion = headerType.GetProperty("UsuarioGeneracion")?.GetValue(headerInfo)?.ToString() ?? "Sistema";
                        var fechaGenStr = fechaGeneracion is DateTime dtGen ? dtGen.ToString("dd/MM/yyyy HH:mm:ss") : DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                        
                        currentRow += 2;
                        worksheet.Cells[currentRow, 1].Value = $"Generado: {fechaGenStr} | Usuario: {usuarioGeneracion}";
                        worksheet.Cells[currentRow, 1].Style.Font.Size = 8;
                        worksheet.Cells[currentRow, 1].Style.Font.Color.SetColor(System.Drawing.Color.Gray);
                    }

                    // Auto-ajustar columnas
                    worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                    return excel.GetAsByteArray();
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        
        public static object GetValue(object target, string name)
        {
            return target.GetType().GetProperty(name).GetValue(target);
        }

        public static List<KeyValuePair<string, Type>> GetProperties<T>(List<TableColumn> columnNames)
        {
            var type = typeof(T);
            return type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => p.CanRead 
                            && IsSimpleType(p.PropertyType)
                            && columnNames.Any(x=> x.Name == p.Name))
                    .Select(p => new KeyValuePair<string, Type>(p.Name, p.PropertyType)).ToList();
        }

        public static bool IsSimpleType(Type type)
        {
            var underlyingType = type.IsGenericType &&
                type.GetGenericTypeDefinition() == typeof(Nullable<>) ?
                Nullable.GetUnderlyingType(type) : type;

            if (underlyingType == typeof(System.Guid))
                return true;

            var typeCode = Type.GetTypeCode(underlyingType);

            switch (typeCode)
            {
                case TypeCode.Boolean:
                case TypeCode.Byte:
                case TypeCode.Char:
                case TypeCode.DateTime:
                case TypeCode.Decimal:
                case TypeCode.Double:
                case TypeCode.Int16:
                case TypeCode.Int32:
                case TypeCode.Int64:
                case TypeCode.SByte:
                case TypeCode.Single:
                case TypeCode.String:
                case TypeCode.UInt16:
                case TypeCode.UInt32:
                case TypeCode.UInt64:
                    return true;
                default:
                    return false;
            }
        }

      
        private static bool IsNumeric(TypeCode typeCode)
        {
            switch (typeCode)
            {
                case TypeCode.Int16:
                case TypeCode.Int32:
                case TypeCode.Int64:
                case TypeCode.UInt16:
                case TypeCode.UInt32:
                case TypeCode.UInt64:
                case TypeCode.Decimal:
                case TypeCode.Double:             
                    return true;
                default:
                    return false;
            }
        }
    
    }
}
