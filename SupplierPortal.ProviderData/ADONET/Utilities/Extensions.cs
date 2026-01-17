using System.ComponentModel;
using System.Xml.Linq;

namespace SupplierPortal.ProviderData.ADONET.Utilities
{
    /// <summary>
    /// 
    /// </summary>
    internal static class Extensions
    {

        private static Type[] _oDataTypes = new[]
        {
               typeof(byte),
               typeof(sbyte),
               typeof(short),
               typeof(ushort),
               typeof(int),
               typeof(uint),
               typeof(long),
               typeof(ulong),
               typeof(float),
               typeof(double),
               typeof(decimal),
               typeof(bool),
               typeof(char),
               typeof(Guid),
               typeof(DateTime),
               typeof(DateTimeOffset),
               typeof(byte[]),
               typeof(string)
          };

        /// <summary>
        /// Converts to datatable.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="poData">The po data.</param>
        /// <returns></returns>
        public static DataTable ToDataTable<T>(this IEnumerable<T> poData)
        {
            IEnumerable<PropertyDescriptor> loProperties = from loProperty in TypeDescriptor.GetProperties(typeof(T)).Cast<PropertyDescriptor>()
                                                           where IsBasicType(loProperty.PropertyType) &&
                                                                 loProperty.Name != "NombreTabla" &&
                                                                 loProperty.Name != "EOF" &&
                                                                 loProperty.Name != "AgregaHistorial" &&
                                                                 loProperty.Name != "Propietario"
                                                           select loProperty;
            return GetDataTable(poData, loProperties);
        }
        /// <summary>
        /// Converts to datatable.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="poData">The po data.</param>
        /// <param name="poExpression">The po expression.</param>
        /// <returns></returns>
        public static DataTable ToDataTable<T>(this IEnumerable<T> poData, Func<PropertyDescriptor, bool> poExpression)
        {
            IEnumerable<PropertyDescriptor> loProperties = TypeDescriptor.GetProperties(typeof(T))
                                                                         .Cast<PropertyDescriptor>()
                                                                         .Where(poExpression);
            return GetDataTable(poData, loProperties);
        }

        /// <summary>
        /// Converts to enumerable.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="poDataTable">The po data table.</param>
        /// <returns></returns>
        public static IEnumerable<T> ToEnumerable<T>(this DataTable poDataTable) where T : class, new()
        {
            T loInstanceOfT;
            const BindingFlags loFlags = BindingFlags.Public | BindingFlags.Instance;
            IEnumerable<string> loColumnNames;
            IEnumerable<PropertyInfo> loObjectProperties;
            loColumnNames = poDataTable.Columns
                                       .Cast<DataColumn>()
                                       .Select(c => c.ColumnName.ToLower());
            loObjectProperties = typeof(T).GetProperties(loFlags);

            IEnumerable<T> loTargetList = poDataTable.AsEnumerable().Select(loDataRow =>
            {
                //var instanceOfT = Activator.CreateInstance<T>();
                loInstanceOfT = new T();
                foreach (PropertyInfo loProperty in loObjectProperties.Where(loProperties => loColumnNames.Contains(loProperties.Name.ToLower()) && loDataRow[loProperties.Name] != DBNull.Value))
                {
                    loProperty.SetValue(loInstanceOfT, ChangeType(loDataRow[loProperty.Name], loProperty.PropertyType), null);
                }
                return loInstanceOfT;
            });

            return loTargetList;
        }

        /// <summary>
        /// Converts to hash.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="poEnumerable">The po enumerable.</param>
        /// <returns></returns>
        public static HashSet<T> ToHash<T>(this IEnumerable<T> poEnumerable)
        {
            HashSet<T> loHashSet = new HashSet<T>();
            foreach (T loItem in poEnumerable)
            {
                loHashSet.Add(loItem);
            }
            return loHashSet;
        }

        /// <summary>
        /// Changes the type.
        /// </summary>
        /// <param name="poData">The po data.</param>
        /// <param name="poType">Type of the po.</param>
        /// <returns></returns>
        public static object ChangeType2(object poData, Type poType)
        {
            if (Object.Equals(poData, System.DBNull.Value))
                return null;
            return Convert.ChangeType(poData, poType);
        }
        public static object ChangeType(object value, Type type)
        {
            Type nullableType = Nullable.GetUnderlyingType(type);
            if (Object.Equals(value, System.DBNull.Value))
                return default;
            if (nullableType != null)
            {
                return Convert.ChangeType(value, nullableType);
            }
            if (value.GetType() == typeof(System.Guid))
            {
                return Convert.ChangeType(Convert.ToString(value), type);
            }
            else if (value.GetType() == typeof(System.String) && type == typeof(System.Boolean))
            {
                return Convert.ChangeType(Convert.ToString(value).ToBoolean(), type);
            }
            else if (value.GetType() == typeof(System.DateTimeOffset))
            {
                DateTimeOffset sourceTime = DateTimeOffset.Parse(Convert.ToString(value));
                return Convert.ChangeType(sourceTime.DateTime, type);
            }
            else
            {
                return Convert.ChangeType(value, type);
            }            
        }

        /// <summary>
        /// Converts to xml.
        /// </summary>
        /// <param name="poData">The po data.</param>
        /// <param name="psRootName">Name of the ps root.</param>
        /// <returns></returns>
        public static XDocument ToXml(this DataTable poData, string psRootName)
        {
            XDocument loXDocument = new XDocument
            {
                Declaration = new XDeclaration("1.0", "utf-8", "")
            };
            loXDocument.Add(new XElement(psRootName));
            foreach (DataRow loRow in poData.Rows)
            {
                XElement loElement = new XElement(poData.TableName);
                foreach (DataColumn loColumn in poData.Columns)
                {
                    loElement.Add(new XElement(loColumn.ColumnName, loRow[loColumn].ToString().Trim(' ')));
                }
                if (loXDocument.Root != null)
                    loXDocument.Root.Add(loElement);
            }
            return loXDocument;
        }

        /// <summary>
        /// Gets the property.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static IEnumerable<PropertyDescriptor> GetProperty<T>()
        {
            return from Lo_Property in TypeDescriptor.GetProperties(typeof(T)).Cast<PropertyDescriptor>()
                   where IsBasicType(Lo_Property.PropertyType)
                   select Lo_Property;
        }
        /// <summary>
        /// Gets the data table.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="psPrefijoColumnas">The ps prefijo columnas.</param>
        /// <param name="psCambio">The ps cambio.</param>
        /// <returns></returns>
        public static DataTable GetDataTable<T>(string psPrefijoColumnas, string psCambio)
        {
            DataTable table = new DataTable();
            IEnumerable<PropertyDescriptor> Lo_Properties;
            string name;
            Lo_Properties = GetProperty<T>();
            foreach (PropertyDescriptor Lo_Property in Lo_Properties)
            {
                if (string.IsNullOrEmpty(psCambio) || string.IsNullOrEmpty(psPrefijoColumnas))
                    name = Lo_Property.Name;
                else
                    name = Lo_Property.Name.Replace(psCambio, psPrefijoColumnas);
                if (Lo_Property.PropertyType == null)
                    table.Columns.Add(name, Nullable.GetUnderlyingType(Lo_Property.PropertyType));
                else
                    table.Columns.Add(name, Lo_Property.PropertyType);
            }
            return table;
        }
        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dataTable">The data table.</param>
        /// <param name="columnName">Name of the column.</param>
        /// <returns></returns>
        public static T GetValue<T>(this DataTable dataTable, string columnName)
        {
            Object value;
            if (dataTable.Rows.Count == 0)
            {
                return GetDefaultValue<T>();
            }
            if (!dataTable.Columns.Contains(columnName))
            {
                return GetDefaultValue<T>();
            }
            value = dataTable.Rows[0][columnName];
            if (Convert.IsDBNull(value) || String.IsNullOrEmpty(Convert.ToString(value)))
            {
                return GetDefaultValue<T>();
            }
            return (T)Convert.ChangeType(value, typeof(T));
        }

        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dataTable">The data table.</param>
        /// <param name="numberRow">The number row.</param>
        /// <param name="columnName">Name of the column.</param>
        /// <returns></returns>
        public static T GetValue<T>(this DataTable dataTable, int numberRow, string columnName)
        {
            Object value;
            if (dataTable.Rows.Count == 0)
            {
                return GetDefaultValue<T>();
            }
            if (numberRow >= dataTable.Rows.Count)
            {
                return GetDefaultValue<T>();
            }
            if (!dataTable.Columns.Contains(columnName))
            {
                return GetDefaultValue<T>();
            }
            value = dataTable.Rows[numberRow][columnName];
            if (Convert.IsDBNull(value) || String.IsNullOrEmpty(Convert.ToString(value)))
            {
                return GetDefaultValue<T>();
            }
            return (T)Convert.ChangeType(value, typeof(T));
        }

        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="row">The row.</param>
        /// <param name="columnName">Name of the column.</param>
        /// <returns></returns>
        public static T GetValue<T>(this DataRow row, string columnName)
        {
            Object value;
            Type type = typeof(T);
            Type nullableType = Nullable.GetUnderlyingType(type);
            if (!row.Table.Columns.Contains(columnName))
            {
                return GetDefaultValue<T>();
            }
            value = row[columnName];
            if (Convert.IsDBNull(value) || String.IsNullOrEmpty(Convert.ToString(value)))
            {
                return GetDefaultValue<T>();
            }
            if (nullableType != null)
            {
                return (T)Convert.ChangeType(value, nullableType);
            }
            else
            {

                if (value.GetType() == typeof(System.Guid))
                {
                    return (T)Convert.ChangeType(Convert.ToString(value), typeof(T));
                }
                else if (value.GetType() == typeof(System.String) && type == typeof(System.Boolean))
                {
                    return (T)Convert.ChangeType(Convert.ToString(value).ToBoolean(), typeof(T));
                }
                else if (value.GetType() == typeof(System.Int32) && !IsNumeric(Convert.ToString(value)))
                {
                    return GetDefaultValue<T>();
                }
                else if (value.GetType() == typeof(System.DateTimeOffset))
                {
                    DateTimeOffset sourceTime = DateTimeOffset.Parse(Convert.ToString(value));
                    return (T)Convert.ChangeType(sourceTime.DateTime, typeof(T));
                }
                else
                {
                    return (T)Convert.ChangeType(value, typeof(T));
                }
            }
        }
        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="row">The row.</param>
        /// <param name="columnName">Name of the column.</param>
        /// <returns></returns>
        public static T GetValue<T>(this IDataReader row, string columnName)
        {
            Object value;
            Type type = typeof(T);
            Type nullableType = Nullable.GetUnderlyingType(type);
            if (row.GetOrdinal(columnName) < 0)
            {
                return GetDefaultValue<T>();
            }
            value = row[columnName];
            if (Convert.IsDBNull(value) || String.IsNullOrEmpty(Convert.ToString(value)))
            {
                return GetDefaultValue<T>();
            }
            if (nullableType != null)
                return (T)Convert.ChangeType(value, nullableType);
            else
            {
                if (value.GetType() == typeof(System.Guid))
                    return (T)Convert.ChangeType(Convert.ToString(value), typeof(T));
                else
                    return (T)Convert.ChangeType(value, typeof(T));
            }
        }
        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="row">The row.</param>
        /// <param name="columnName">Name of the column.</param>
        /// <returns></returns>
        public static T GetValue<T>(this DataRowView row, string columnName)
        {
            Object value;
            Type type = typeof(T);
            Type nullableType = Nullable.GetUnderlyingType(type);
            if (!row.Row.Table.Columns.Contains(columnName))
            {
                return GetDefaultValue<T>();
            }
            value = row[columnName];
            if (Convert.IsDBNull(value) || String.IsNullOrEmpty(Convert.ToString(value)))
            {
                return GetDefaultValue<T>();
            }
            if (nullableType != null)
                return (T)Convert.ChangeType(value, nullableType);
            else
            {
                if (value.GetType() == typeof(System.Guid))
                    return (T)Convert.ChangeType(Convert.ToString(value), typeof(T));
                else
                    return (T)Convert.ChangeType(value, typeof(T));
            }
        }
        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="row">The row.</param>
        /// <param name="columnName">Name of the column.</param>
        /// <returns></returns>
        public static T GetValue<T>(this DataView row, string columnName)
        {
            Object value;
            Type type = typeof(T);
            Type nullableType = Nullable.GetUnderlyingType(type);
            if (row.Count == 0)
                return GetDefaultValue<T>();
            if (!row[0].Row.Table.Columns.Contains(columnName))
                return GetDefaultValue<T>();
            value = row[0][columnName];
            if (Convert.IsDBNull(value) || String.IsNullOrEmpty(Convert.ToString(value)))
                return GetDefaultValue<T>();
            if (nullableType != null)
            {
                return (T)Convert.ChangeType(value, nullableType);
            }
            else
            {
                if (value.GetType() == typeof(System.Guid))
                    return (T)Convert.ChangeType(Convert.ToString(value), typeof(T));
                else
                    return (T)Convert.ChangeType(value, typeof(T));
            }
        }
        #region Private methods

        /// <summary>
        /// Determines whether [is basic type] [the specified po type].
        /// </summary>
        /// <param name="poType">Type of the po.</param>
        /// <returns>
        ///   <c>true</c> if [is basic type] [the specified po type]; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsBasicType(Type poType)
        {
            poType = Nullable.GetUnderlyingType(poType) ?? poType;
            return poType.IsEnum || _oDataTypes.Contains(poType);
        }

        /// <summary>
        /// Gets the data table.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="poData">The po data.</param>
        /// <param name="poMappedProperties">The po mapped properties.</param>
        /// <returns></returns>
        private static DataTable GetDataTable<T>(this IEnumerable<T> poData, IEnumerable<PropertyDescriptor> poMappedProperties)
        {
            DataTable loTable = new DataTable();
            // columns
            foreach (PropertyDescriptor loProperty in poMappedProperties)
            {
                loTable.Columns.Add(loProperty.Name, Nullable.GetUnderlyingType(loProperty.PropertyType) ?? loProperty.PropertyType);
            }
            // row values
            foreach (T loItem in poData)
            {
                DataRow loRow = loTable.NewRow();
                foreach (PropertyDescriptor loProperty in poMappedProperties)
                {
                    object value = loProperty.GetValue(loItem) ?? DBNull.Value;
                    loRow[loProperty.Name] = value;
                }
                loTable.Rows.Add(loRow);
            }
            return loTable;
        }
        /// <summary>
        /// Gets the byte array text data.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list">The list.</param>
        /// <param name="separator">The separator.</param>
        /// <param name="withHeader">if set to <c>true</c> [with header].</param>
        /// <returns></returns>
        public static byte[]? GetByteArrayTextData<T>(this IEnumerable<T> list, char separator = '\t', bool withHeader = false)
        {
            if (list == null || !list.Any())
                return default;
            IEnumerable<PropertyDescriptor> properties = from property in TypeDescriptor.GetProperties(typeof(T)).Cast<PropertyDescriptor>()
                                                         where IsBasicType(property.PropertyType)
                                                         select property;
            StringBuilder text = new StringBuilder();
            if (withHeader)
            {
                foreach (PropertyDescriptor property in properties)
                {
                    text.AppendFormat("{0}{1}", property.Name, separator);
                }
                text.Remove(text.Length - 1, 1);
                text.AppendLine();
            }
            foreach (T loItem in list)
            {
                foreach (PropertyDescriptor property in properties)
                {
                    text.AppendFormat("{0}{1}", property.GetValue(loItem) ?? "", separator);
                }
                text.Remove(text.Length - 1, 1);
                text.AppendLine();
            }
            return Encoding.UTF8.GetBytes(text.ToString()); ;
        }
        /// <summary>
        /// DataSetToTableList
        /// </summary>
        /// <param name="ds"></param>
        /// <returns></returns>
        private static List<List<Dictionary<string, object>>> DataSetToTableList(System.Data.DataSet ds)
        {
            List<List<Dictionary<string, object>>> tables = new List<List<Dictionary<string, object>>>();

            foreach (System.Data.DataTable dt in ds.Tables)
            {
                List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
                foreach (System.Data.DataRow dr in dt.Rows)
                {
                    Dictionary<string, object> row = new Dictionary<string, object>();
                    foreach (System.Data.DataColumn dc in dt.Columns)
                    {
                        row.Add(dc.ColumnName, dr[dc.ColumnName]);
                    }
                    rows.Add(row);
                }
                tables.Add(rows);
            }
            return tables;
        }

        #endregion Private methods        
        /// <summary>
        /// Converts to boolean.
        /// </summary>
        /// <param name="inputString">The input string.</param>
        /// <returns></returns>
        public static bool ToBoolean(this string inputString)
        {
            if (String.IsNullOrEmpty(inputString))
                inputString = "";
            switch (inputString.ToLower())
            {
                case "true":
                case "t":
                case "1":
                case "si":
                case "yes":
                case "y":
                case "s":
                    return true;

                case "0":
                case "false":
                case "f":
                case "":
                case "no":
                case "n":
                    return false;

                default:
                    return false;
            }
        }
        /// <summary>
        /// Gets the default value.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static T GetDefaultValue<T>()
        {
            if (typeof(T) == typeof(DateTime))
                return (T)(object)(new DateTime(1900, 1, 1));
            if (typeof(T) == typeof(String))
                return (T)(object)String.Empty;
            return default;
        }
        /// <summary>
        /// Determines whether this instance is numeric.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns>
        ///   <c>true</c> if the specified text is numeric; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsNumeric(this string text)
        {
            if (string.IsNullOrEmpty(text))
                return false;
            return Double.TryParse(text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.CurrentCulture, out double result);
        }
        /// <summary>
        /// Dates the SQL parameters.
        /// </summary>
        /// <param name="date">The date.</param>
        /// <returns></returns>
        public static string DateSqlParameters(this DateTime date)
        {
            return DateSqlParameters(date, false, "");
        }
        /// <summary>
        /// Dates the SQL parameters.
        /// </summary>
        /// <param name="date">The date.</param>
        /// <param name="isHHmmss">if set to <c>true</c> [is h HMMSS].</param>
        /// <returns></returns>
        public static string DateSqlParameters(this DateTime date, bool isHHmmss)
        {
            return DateSqlParameters(date, isHHmmss, "");
        }
        /// <summary>
        /// Dates the SQL parameters.
        /// </summary>
        /// <param name="date">The date.</param>
        /// <param name="isHHmmss">if set to <c>true</c> [is h HMMSS].</param>
        /// <param name="caracter">The caracter.</param>
        /// <returns></returns>
        public static string DateSqlParameters(this DateTime date, bool isHHmmss, string caracter)
        {
            return DateSql(date, isHHmmss, caracter).Replace("'", "");
        }

        /// <summary>
        /// Dates the SQL parameters.
        /// </summary>
        /// <param name="date">The date.</param>
        /// <returns></returns>
        public static string DateSqlParameters(this DateTimeOffset date)
        {
            return DateSqlParameters(date, false, "");
        }

        /// <summary>
        /// Dates the SQL parameters.
        /// </summary>
        /// <param name="date">The date.</param>
        /// <param name="isHHmmss">if set to <c>true</c> [is h HMMSS].</param>
        /// <returns></returns>
        public static string DateSqlParameters(this DateTimeOffset date, bool isHHmmss)
        {
            return DateSqlParameters(date, isHHmmss, "");
        }

        /// <summary>
        /// Dates the SQL parameters.
        /// </summary>
        /// <param name="date">The date.</param>
        /// <param name="isHHmmss">if set to <c>true</c> [is h HMMSS].</param>
        /// <param name="caracter">The caracter.</param>
        /// <returns></returns>
        public static string DateSqlParameters(this DateTimeOffset date, bool isHHmmss, string caracter)
        {
            return DateSql(date, isHHmmss, caracter).Replace("'", "");
        }
        /// <summary>
        /// Dates the SQL.
        /// </summary>
        /// <param name="date">The date.</param>
        /// <param name="isHHmmss">if set to <c>true</c> [is h HMMSS].</param>
        /// <param name="caracter">The caracter.</param>
        /// <returns></returns>
        public static string DateSql(this DateTimeOffset date, bool isHHmmss, string caracter)
        {
            StringBuilder str;
            str = new StringBuilder();
            str.AppendFormat("'{0}{3}{1}{3}{2}", date.Year, (date.Month).ToString().PadLeft(2, '0'), date.Day.ToString().PadLeft(2, '0'), caracter);
            if (isHHmmss)
            {
                str.AppendFormat(" {0}:{1}:{2}'", date.Hour.ToString().PadLeft(2, '0'), date.Minute.ToString().PadLeft(2, '0'), date.Second.ToString().PadLeft(2, '0'));
            }
            else
            {
                str.AppendFormat("'");
            }
            return str.ToString();
        }

    }
}

