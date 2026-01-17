namespace SupplierPortal.ProviderData.ObjectDataBase
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Dynamic.DynamicObject" />
    /// <seealso cref="System.Dynamic.IDynamicMetaObjectProvider" />
    public class StoreProcedure : DynamicObject, IDynamicMetaObjectProvider
    {
        #region Variables
        private readonly object _lock = new object();
        protected internal DbConnectContext _DataAccess;
        protected List<string> _ErrorMessage { get; set; }
        protected List<ParameterSql> _sqlParameterList;
        public StringBuilder _fields;
        public int _Count;
        #endregion Variables
        #region Properties        
        /// <summary>
        /// Gets the default date time.
        /// </summary>
        /// <value>
        /// The default date time.
        /// </value>
        protected DateTime DefaultDateTime { get { return new DateTime(1900, 1, 1); } }
        /// <summary>
        /// Gets the connection.
        /// </summary>
        /// <value>
        /// The connection.
        /// </value>
        public DbConnectContext Connection { get { return _DataAccess; } }

        /// <summary>
        /// Obtiene o establece the properties.
        /// </summary>
        /// <value>
        /// The properties.
        /// </value>
        public Dictionary<string, Property> Properties { get; set; }
        /// <summary>
        /// Obtiene o establece the name of the store procedure.
        /// </summary>
        /// <value>
        /// The name of the store procedure.
        /// </value>
        public string StoreProcedureName { get; set; }
        /// <summary>
        /// Obtiene o establece the owner.
        /// </summary>
        /// <value>
        /// The owner.
        /// </value>
        public string Owner { get; set; }

        /// <summary>
        /// Obtiene o establece the <see cref="System.Object"/> with the specified name.
        /// </summary>
        /// <value>
        /// The <see cref="System.Object"/>.
        /// </value>
        /// <param name="name">The name.</param>
        /// <returns></returns>
        public object this[string name]
        {
            get
            {
                return GetPropertyValue(name);
            }

            set
            {
                SetPropertyValue(name, value);
            }
        }
        #endregion Properties
        #region Builders        
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="StoreProcedure"/> 
        /// </summary>
        public StoreProcedure()
        {
            Properties = new Dictionary<string, Property>();
            Initialize(this);
            LoadColumnProperties();
        }
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="StoreProcedure"/> 
        /// </summary>
        /// <param name="dataaccess">The dataaccess.</param>
        public StoreProcedure(DbConnectContext dataaccess) : this()
        {

            _DataAccess = dataaccess;
            Properties = new Dictionary<string, Property>();
            LoadColumnProperties();
        }

        #endregion Builders
        #region Dynamic property management        
        /// <summary>
        /// Initializes the specified instance.
        /// </summary>
        /// <param name="instance">The instance.</param>
        protected virtual void Initialize(object instance)
        {
        }
        /// <summary>
        /// Provides the implementation for operations that get member values. Classes derived from the <see cref="T:System.Dynamic.DynamicObject" /> class can override this method to specify dynamic behavior for operations such as getting a value for a property.
        /// </summary>
        /// <param name="binder">Provides information about the object that called the dynamic operation. The <c>binder.Name</c> property provides the name of the member on which the dynamic operation is performed. For example, for the <c>Console.WriteLine(sampleObject.SampleProperty)</c> statement, where <c>sampleObject</c> is an instance of the class derived from the <see cref="T:System.Dynamic.DynamicObject" /> class, <c>binder.Name</c> returns "SampleProperty". The <c>binder.IgnoreCase</c> property specifies whether the member name is case-sensitive.</param>
        /// <param name="result">The result of the get operation. For example, if the method is called for a property, you can assign the property value to <paramref name="result" />.</param>
        /// <returns>
        ///   <see langword="true" /> if the operation is successful; otherwise, <see langword="false" />. If this method returns <see langword="false" />, the run-time binder of the language determines the behavior. (In most cases, a run-time exception is thrown.)
        /// </returns>
        public override bool TryGetMember(GetMemberBinder binder, out object result)
        {
            result = null;
            if (!ExistsProperty(binder.Name))
            {
                return false;
            }
            result = GetPropertyValue(binder.Name);
            return true;
        }
        /// <summary>
        /// Provides the implementation for operations that set member values. Classes derived from the <see cref="T:System.Dynamic.DynamicObject" /> class can override this method to specify dynamic behavior for operations such as setting a value for a property.
        /// </summary>
        /// <param name="binder">Provides information about the object that called the dynamic operation. The <c>binder.Name</c> property provides the name of the member to which the value is being assigned. For example, for the statement <c>sampleObject.SampleProperty = "Test"</c>, where <c>sampleObject</c> is an instance of the class derived from the <see cref="T:System.Dynamic.DynamicObject" /> class, <c>binder.Name</c> returns "SampleProperty". The <c>binder.IgnoreCase</c> property specifies whether the member name is case-sensitive.</param>
        /// <param name="value">The value to set to the member. For example, for <c>sampleObject.SampleProperty = "Test"</c>, where <c>sampleObject</c> is an instance of the class derived from the <see cref="T:System.Dynamic.DynamicObject" /> class, the <paramref name="value" /> is "Test".</param>
        /// <returns>
        ///   <see langword="true" /> if the operation is successful; otherwise, <see langword="false" />. If this method returns <see langword="false" />, the run-time binder of the language determines the behavior. (In most cases, a language-specific run-time exception is thrown.)
        /// </returns>
        public override bool TrySetMember(SetMemberBinder binder, object value)
        {
            if (!ExistsProperty(binder.Name))
            {
                AddPropertyValue(binder.Name, value);
            }
            SetPropertyValue(binder.Name, value);
            return true;
        }

        #endregion Dynamic property management
        #region Methods for managing catalog properties        

        /// <summary>
        /// Gets the attribute value.
        /// </summary>
        /// <typeparam name="TAttribute">The type of the attribute.</typeparam>
        /// <typeparam name="TValue">The type of the value.</typeparam>
        /// <param name="type">The type.</param>
        /// <param name="valueSelector">The value selector.</param>
        /// <returns></returns>
        private TValue GetAttributeValue<TAttribute, TValue>(Type type, Func<TAttribute, TValue> valueSelector) where TAttribute : Attribute
        {
            var object1 = type.GetCustomAttributes(typeof(TAttribute), true);
            var att = type.GetCustomAttribute(typeof(TAttribute), true) as TAttribute;
            if (att != null)
            {
                return valueSelector(att);
            }
            return default;
        }
        /// <summary>
        /// Gets the errors.
        /// </summary>
        /// <returns></returns>
        public string GetErrors()
        {
            if (_ErrorMessage == null || _ErrorMessage.Count == 0)
                return "";
            return string.Join(", ", _ErrorMessage);
        }
        /// <summary>
        /// Exists the errors.
        /// </summary>
        /// <returns></returns>
        public bool ExistErrors()
        {
            if (_ErrorMessage == null || _ErrorMessage.Count == 0)
                return false;
            return true;
        }
        /// <summary>
        /// Tables the name.
        /// </summary>
        /// <returns></returns>
        public string TableName()
        {
            return $"[{Owner}].[{StoreProcedureName}]";
        }

        /// <summary>
        /// Gets the property value.
        /// </summary>
        /// <typeparam name="TValue">The type of the value.</typeparam>
        /// <param name="nameProperty">The name property.</param>
        /// <returns></returns>
        protected TValue GetPropertyValue<TValue>(string nameProperty)
        {
            PropertyValue<TValue> property = GetProperty<TValue>(nameProperty);
            if (property != null)
            {
                return property.Value;
            }
            return default;
        }
        /// <summary>
        /// Gets the property value.
        /// </summary>
        /// <param name="nameProperty">The name property.</param>
        /// <returns></returns>
        /// <exception cref="System.Exception">E00000070|{nameProperty}|{TableName()}</exception>
        public object GetPropertyValue(string nameProperty)
        {
            nameProperty = nameProperty.ToUpper();
            if (!ExistsProperty(nameProperty))
            {
                throw new Exception($"E00000070|{nameProperty}|{TableName()}");
            }
            if (Properties[nameProperty] is PropertyValue<bool>)
            {
                return GetPropertyValue<bool>(nameProperty);
            }
            if (Properties[nameProperty] is PropertyValue<byte>)
            {
                return GetPropertyValue<byte>(nameProperty);
            }
            if (Properties[nameProperty] is PropertyValue<short>)
            {
                return GetPropertyValue<short>(nameProperty);
            }
            if (Properties[nameProperty] is PropertyValue<int>)
            {
                return GetPropertyValue<int>(nameProperty);
            }
            if (Properties[nameProperty] is PropertyValue<long>)
            {
                return GetPropertyValue<long>(nameProperty);
            }
            if (Properties[nameProperty] is PropertyValue<DateTime>)
            {
                return GetPropertyValue<DateTime>(nameProperty);
            }
            if (Properties[nameProperty] is PropertyValue<TimeSpan>)
            {
                return GetPropertyValue<TimeSpan>(nameProperty);
            }
            if (Properties[nameProperty] is PropertyValue<decimal>)
            {
                return GetPropertyValue<decimal>(nameProperty);
            }
            if (Properties[nameProperty] is PropertyValue<float>)
            {
                return GetPropertyValue<float>(nameProperty);
            }
            if (Properties[nameProperty] is PropertyValue<double>)
            {
                return GetPropertyValue<double>(nameProperty);
            }
            if (Properties[nameProperty] is PropertyValue<object>)
            {
                return GetPropertyValue<object>(nameProperty);
            }
            if (Properties[nameProperty] is PropertyValue<byte[]>)
            {
                return GetPropertyValue<byte[]>(nameProperty);
            }
            if (Properties[nameProperty] is PropertyValue<string>)
            {
                return GetPropertyValue<string>(nameProperty);
            }
            if (Properties[nameProperty] is PropertyValue<byte?>)
            {
                return GetPropertyValue<byte?>(nameProperty);
            }
            if (Properties[nameProperty] is PropertyValue<bool?>)
            {
                return GetPropertyValue<bool?>(nameProperty);
            }
            if (Properties[nameProperty] is PropertyValue<short?>)
            {
                return GetPropertyValue<short?>(nameProperty);
            }
            if (Properties[nameProperty] is PropertyValue<int?>)
            {
                return GetPropertyValue<int?>(nameProperty);
            }
            if (Properties[nameProperty] is PropertyValue<long?>)
            {
                return GetPropertyValue<long?>(nameProperty);
            }
            if (Properties[nameProperty] is PropertyValue<DateTime?>)
            {
                return GetPropertyValue<DateTime?>(nameProperty);
            }
            if (Properties[nameProperty] is PropertyValue<decimal?>)
            {
                return GetPropertyValue<decimal?>(nameProperty);
            }
            if (Properties[nameProperty] is PropertyValue<float?>)
            {
                return GetPropertyValue<float?>(nameProperty);
            }
            if (Properties[nameProperty] is PropertyValue<double?>)
            {
                return GetPropertyValue<double?>(nameProperty);
            }
            return null;
        }
        /// <summary>
        /// Sets the property value.
        /// </summary>
        /// <typeparam name="TValue">The type of the value.</typeparam>
        /// <param name="propertyName">Name of the property.</param>
        /// <param name="propertyValue">The property value.</param>
        protected void SetPropertyValue<TValue>(string propertyName, TValue propertyValue)
        {
            SetPropertyValue(propertyName, propertyValue, false);
        }
        /// <summary>
        /// Sets the property value.
        /// </summary>
        /// <typeparam name="TValue">The type of the value.</typeparam>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="propertyValue">The property value.</param>
        protected void SetPropertyValue<TValue>(int propertyId, TValue propertyValue)
        {
            SetPropertyValue(GetNameProperty(propertyId), propertyValue, false);
        }
        /// <summary>
        /// Sets the property value.
        /// </summary>
        /// <typeparam name="TValue">The type of the value.</typeparam>
        /// <param name="propertyName">Name of the property.</param>
        /// <param name="propertyValue">The property value.</param>
        /// <param name="isLastValue">if set to <c>true</c> [is last value].</param>
        protected void SetPropertyValue<TValue>(string propertyName, TValue propertyValue, bool isLastValue)
        {
            PropertyValue<TValue> propertyColumn = GetProperty<TValue>(propertyName);
            if (propertyColumn == null)
            {
                if (propertyValue == null)
                    return;
                AddPropertyValue(propertyName, propertyValue);
                propertyColumn = GetProperty<TValue>(propertyName);
            }
            propertyColumn.Value = propertyValue;
        }
        /// <summary>
        /// Sets the property value.
        /// </summary>
        /// <typeparam name="TValue">The type of the value.</typeparam>
        /// <param name="propertyName">Name of the property.</param>
        protected void SetPropertyValue<TValue>(string propertyName)
        {
            PropertyValue<TValue> propertyColumn = GetProperty<TValue>(propertyName);
            if (propertyColumn == null)
            {
                return;
            }
            propertyColumn.Value = default;
        }
        /// <summary>
        /// Validates the property value.
        /// </summary>
        /// <param name="propertyName">Name of the property.</param>
        /// <param name="propertyValue">The property value.</param>
        /// <returns></returns>
        public bool ValidatePropertyValue(string propertyName, object propertyValue)
        {
            bool isCorrect;
            byte byteData;
            bool booleanData;
            short int16Data;
            int int32Data;
            long int64Data;
            DateTime dateTimeData;
            TimeSpan timespanData;
            decimal decimalData;
            double doubleData;
            float isSingle;
            propertyName = propertyName.ToUpper();
            if (!ExistsProperty(propertyName))
            {
                return false;
            }
            isCorrect = true;
            if (Properties[propertyName] is PropertyValue<bool>)
            {
                if (!bool.TryParse(Convert.ToString(propertyValue), out booleanData))
                    isCorrect = false;
            }

            if (Properties[propertyName] is PropertyValue<byte>)
            {
                if (!byte.TryParse(Convert.ToString(propertyValue), out byteData))
                    isCorrect = false;
            }
            if (Properties[propertyName] is PropertyValue<short>)
            {
                if (!short.TryParse(Convert.ToString(propertyValue), out int16Data))
                    isCorrect = false;
            }
            if (Properties[propertyName] is PropertyValue<int>)
            {
                if (!int.TryParse(Convert.ToString(propertyValue), out int32Data))
                    isCorrect = false;
            }
            if (Properties[propertyName] is PropertyValue<long>)
            {
                if (!long.TryParse(Convert.ToString(propertyValue), out int64Data))
                    isCorrect = false;
            }
            if (Properties[propertyName] is PropertyValue<DateTime>)
            {
                if (!DateTime.TryParse(Convert.ToString(propertyValue), out dateTimeData))
                    isCorrect = false;
            }
            if (Properties[propertyName] is PropertyValue<TimeSpan>)
            {
                if (!TimeSpan.TryParse(Convert.ToString(propertyValue), out timespanData))
                    isCorrect = false;
            }
            if (Properties[propertyName] is PropertyValue<decimal>)
            {
                if (!decimal.TryParse(Convert.ToString(propertyValue), out decimalData))
                    isCorrect = false;
            }
            if (Properties[propertyName] is PropertyValue<float>)
            {
                if (!float.TryParse(Convert.ToString(propertyValue), out isSingle))
                    isCorrect = false;
            }
            if (Properties[propertyName] is PropertyValue<double>)
            {
                if (!double.TryParse(Convert.ToString(propertyValue), out doubleData))
                    isCorrect = false;
            }

            if (Properties[propertyName] is PropertyValue<byte[]>)
            {
                isCorrect = false;
            }

            if (Properties[propertyName] is PropertyValue<byte?>)
            {
                if (!Equals(propertyValue, null) && !(Convert.ToString(propertyValue) == ""))
                {
                    if (!byte.TryParse(Convert.ToString(propertyValue), out byteData))
                        isCorrect = false;
                }
            }
            if (Properties[propertyName] is PropertyValue<bool?>)
            {
                if (!Equals(propertyValue, null) && Convert.ToString(propertyValue) != "")
                {
                    if (!bool.TryParse(Convert.ToString(propertyValue), out booleanData))
                        isCorrect = false;
                }
            }
            if (Properties[propertyName] is PropertyValue<short?>)
            {
                if (!Equals(propertyValue, null) && !(Convert.ToString(propertyValue) == ""))
                {
                    if (!short.TryParse(Convert.ToString(propertyValue), out int16Data))
                        isCorrect = false;
                }
            }
            if (Properties[propertyName] is PropertyValue<int?>)
            {
                if (!Equals(propertyValue, null) && !(Convert.ToString(propertyValue) == ""))
                {
                    if (!int.TryParse(Convert.ToString(propertyValue), out int32Data))
                        isCorrect = false;
                }
            }
            if (Properties[propertyName] is PropertyValue<long?>)
            {
                if (!Equals(propertyValue, null) && !(Convert.ToString(propertyValue) == ""))
                {
                    if (!long.TryParse(Convert.ToString(propertyValue), out int64Data))
                        isCorrect = false;
                }
            }
            if (Properties[propertyName] is PropertyValue<DateTime?>)
            {
                if (!Equals(propertyValue, null) && !(Convert.ToString(propertyValue) == ""))
                {
                    if (!DateTime.TryParse(Convert.ToString(propertyValue), out dateTimeData))
                        isCorrect = false;
                }
            }
            if (Properties[propertyName] is PropertyValue<decimal?>)
            {
                if (!Equals(propertyValue, null) && !(Convert.ToString(propertyValue) == ""))
                {
                    if (!decimal.TryParse(Convert.ToString(propertyValue), out decimalData))
                        isCorrect = false;
                }
            }
            if (Properties[propertyName] is PropertyValue<float?>)
            {
                if (!Equals(propertyValue, null))
                {
                    if (!float.TryParse(Convert.ToString(propertyValue), out isSingle))
                        isCorrect = false;
                }
            }
            if (Properties[propertyName] is PropertyValue<double?>)
            {
                if (!Equals(propertyValue, null) && !(Convert.ToString(propertyValue) == ""))
                {
                    if (!double.TryParse(Convert.ToString(propertyValue), out doubleData))
                        isCorrect = false;
                }
            }

            return isCorrect;
        }
        /// <summary>
        /// Sets the property value object.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="propertyValue">The property value.</param>
        public void SetPropertyValueObject(int propertyId, object propertyValue)
        {
            SetPropertyValue(GetNameProperty(propertyId), propertyValue);
        }
        /// <summary>
        /// Adds the property value.
        /// </summary>
        /// <param name="propertyName">Name of the property.</param>
        /// <param name="propertyValue">The property value.</param>
        private void AddPropertyValue(string propertyName, object propertyValue)
        {
            if (Properties == null)
                Properties = new Dictionary<string, Property>();
            if (propertyValue == null)
            {
                AddProperty(propertyName, new PropertyValue<object>() { Name = propertyName, DataType = typeof(object), Value = propertyValue });
                return;
            }
            var property = propertyValue.GetType();
            switch (property.FullName)
            {
                case "System.Boolean":
                    AddProperty(propertyName, new PropertyValue<bool>() { Name = propertyName, DataType = property, Value = Convert.ToBoolean(propertyValue) });
                    break;
                case "System.Byte":

                    if (byte.TryParse(Convert.ToString(propertyValue), out byte value))
                        AddProperty(propertyName, new PropertyValue<byte>() { Name = propertyName, DataType = property, Value = value });
                    else
                        AddProperty(propertyName, new PropertyValue<byte>() { Name = propertyName, DataType = property, Value = 0 });
                    break;
                case "System.Byte[]":
                    AddProperty(propertyName, new PropertyValue<byte[]>() { Name = propertyName, DataType = property, Value = (byte[])propertyValue });
                    break;
                case "System.Int32":
                    AddProperty(propertyName, new PropertyValue<int>() { Name = propertyName, DataType = property, Value = Convert.ToInt32(propertyValue) });
                    break;
                case "System.String":
                    AddProperty(propertyName, new PropertyValue<string>() { Name = propertyName, DataType = property, Value = propertyValue == null ? string.Empty : Convert.ToString(propertyValue) });
                    break;
                case "System.DateTime":
                    AddProperty(propertyName, new PropertyValue<DateTime>() { Name = propertyName, DataType = property, Value = Convert.ToDateTime(propertyValue) });
                    break;
                case "System.Decimal":
                    AddProperty(propertyName, new PropertyValue<decimal>() { Name = propertyName, DataType = property, Value = Convert.ToDecimal(propertyValue) });
                    break;
                case "System.Double":
                    AddProperty(propertyName, new PropertyValue<double>() { Name = propertyName, DataType = property, Value = Convert.ToDouble(propertyValue) });
                    break;
                case "System.Single":
                    AddProperty(propertyName, new PropertyValue<float>() { Name = propertyName, DataType = property, Value = Convert.ToInt16(propertyValue) });
                    break;
                case "System.Int64":
                    AddProperty(propertyName, new PropertyValue<long>() { Name = propertyName, DataType = property, Value = Convert.ToInt64(propertyValue) });
                    break;
            }
            if (property.BaseType != null && property.BaseType.FullName == "System.Enum")
                AddProperty(propertyName, new PropertyValue<int>() { Name = propertyName, DataType = property, Value = Convert.ToInt32(propertyValue) });
        }
        /// <summary>
        /// Adds the property value.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="propertyName">Name of the property.</param>
        /// <param name="propertyValue">The property value.</param>
        private void AddPropertyValue<T>(string propertyName, T propertyValue)
        {
            if (Properties == null)
                Properties = new Dictionary<string, Property>();
            var property = propertyValue.GetType();
            if (property.BaseType != null && property.BaseType.FullName == "System.Enum")
            {
                AddProperty(propertyName, new PropertyValue<T>() { Name = propertyName, DataType = property, Value = propertyValue, TypeName = "System.Enum" });
                return;
            }
            if (property.BaseType != null && property.BaseType.FullName.Contains("List"))
            {
                AddProperty(propertyName, new PropertyValue<T>() { Name = propertyName, DataType = property, Value = propertyValue, TypeName = "" });
                return;
            }
            AddProperty(propertyName, new PropertyValue<T>() { Name = propertyName, DataType = propertyValue.GetType(), Value = propertyValue, TypeName = property.FullName });
            return;
        }
        /// <summary>
        /// Sets the property value.
        /// </summary>
        /// <param name="propertyName">Name of the property.</param>
        /// <param name="propertyValue">The property value.</param>
        /// <returns></returns>
        public bool SetPropertyValue(string propertyName, object propertyValue)
        {
            propertyName = propertyName.ToUpper();
            if (!ExistsProperty(propertyName))
            {
                return false;
            }
            if (Properties[propertyName] is PropertyValue<bool>)
            {
                SetPropertyValue(propertyName, Convert.ToString(propertyValue).ToBoolean());
            }
            if (Properties[propertyName] is PropertyValue<byte>)
            {
                if (!byte.TryParse(Convert.ToString(propertyValue), out byte value))
                    return false;
                SetPropertyValue(propertyName, value);
            }
            if (Properties[propertyName] is PropertyValue<short>)
            {
                if (!short.TryParse(Convert.ToString(propertyValue), out short value))
                    return false;
                SetPropertyValue(propertyName, value);
            }
            if (Properties[propertyName] is PropertyValue<int>)
            {
                if (!int.TryParse(Convert.ToString(propertyValue), out int value))
                    return false;
                SetPropertyValue(propertyName, value);
            }
            if (Properties[propertyName] is PropertyValue<long>)
            {
                if (!long.TryParse(Convert.ToString(propertyValue), out long value))
                    return false;
                SetPropertyValue(propertyName, value);
            }
            if (Properties[propertyName] is PropertyValue<DateTime>)
            {
                if (!DateTime.TryParse(Convert.ToString(propertyValue), out DateTime value))
                    return false;
                SetPropertyValue(propertyName, value);
            }
            if (Properties[propertyName] is PropertyValue<TimeSpan>)
            {
                if (!TimeSpan.TryParse(Convert.ToString(propertyValue), out TimeSpan value))
                    return false;
                SetPropertyValue(propertyName, value);
            }
            if (Properties[propertyName] is PropertyValue<decimal>)
            {
                if (!decimal.TryParse(Convert.ToString(propertyValue), out decimal value))
                    return false;
                SetPropertyValue(propertyName, value);
            }
            if (Properties[propertyName] is PropertyValue<float>)
            {
                if (!float.TryParse(Convert.ToString(propertyValue), out float value))
                    return false;
                SetPropertyValue(propertyName, value);
            }
            if (Properties[propertyName] is PropertyValue<double>)
            {
                if (!double.TryParse(Convert.ToString(propertyValue), out double value))
                    return false;
                SetPropertyValue(propertyName, Convert.ToDouble(propertyValue));
            }
            if (Properties[propertyName] is PropertyValue<object>)
            {
                SetPropertyValue<object>(propertyName, propertyValue);
            }
            if (Properties[propertyName] is PropertyValue<byte[]>)
            {
                if (!string.IsNullOrEmpty(Convert.ToString(propertyValue)))
                {
                    SetPropertyValue(propertyName, (byte[])propertyValue);
                }
                else
                {
                    SetPropertyValue<byte[]>(propertyName, null);
                }
            }
            if (Properties[propertyName] is PropertyValue<string>)
            {
                if (!Equals(propertyValue, null))
                {
                    SetPropertyValue<string>(propertyName, Convert.ToString(propertyValue));
                }
                else
                {
                    SetPropertyValue<string>(propertyName, null);
                }
            }
            if (Properties[propertyName] is PropertyValue<byte?>)
            {
                if (!Equals(propertyValue, null) && !(Convert.ToString(propertyValue) == ""))
                {
                    if (!byte.TryParse(Convert.ToString(propertyValue), out byte value))
                        return false;
                    SetPropertyValue<byte?>(propertyName, value);
                }
                else
                {
                    SetPropertyValue<byte?>(propertyName, null);
                }
            }
            if (Properties[propertyName] is PropertyValue<bool?>)
            {
                if (!Equals(propertyValue, null) && !(Convert.ToString(propertyValue) == ""))
                {
                    SetPropertyValue<bool?>(propertyName, Convert.ToString(propertyValue).ToBoolean());
                }
                else
                {
                    SetPropertyValue<bool?>(propertyName, null);
                }
            }
            if (Properties[propertyName] is PropertyValue<short?>)
            {
                if (!Equals(propertyValue, null) && !(Convert.ToString(propertyValue) == ""))
                {
                    if (!short.TryParse(Convert.ToString(propertyValue), out short value))
                        return false;
                    SetPropertyValue<short?>(propertyName, value);
                }
                else
                {
                    SetPropertyValue<short?>(propertyName, null);
                }
            }
            if (Properties[propertyName] is PropertyValue<int?>)
            {
                if (!Equals(propertyValue, null) && !(Convert.ToString(propertyValue) == ""))
                {
                    if (!int.TryParse(Convert.ToString(propertyValue), out int value))
                        return false;
                    SetPropertyValue<int?>(propertyName, value);
                }
                else
                {
                    SetPropertyValue<int?>(propertyName, null);
                }
            }
            if (Properties[propertyName] is PropertyValue<long?>)
            {
                if (!Equals(propertyValue, null) && !(Convert.ToString(propertyValue) == ""))
                {
                    if (!long.TryParse(Convert.ToString(propertyValue), out long value))
                        return false;
                    SetPropertyValue<long?>(propertyName, value);
                }
                else
                {
                    SetPropertyValue<long?>(propertyName, null);
                }
            }
            if (Properties[propertyName] is PropertyValue<DateTime?>)
            {
                if (!Equals(propertyValue, null) && !(Convert.ToString(propertyValue) == ""))
                {
                    if (!DateTime.TryParse(Convert.ToString(propertyValue), out DateTime value))
                        return false;
                    SetPropertyValue<DateTime?>(propertyName, value);
                }
                else
                {
                    SetPropertyValue<DateTime?>(propertyName, null);
                }
            }
            if (Properties[propertyName] is PropertyValue<decimal?>)
            {
                if (!Equals(propertyValue, null) && !(Convert.ToString(propertyValue) == ""))
                {
                    if (!decimal.TryParse(Convert.ToString(propertyValue), out decimal value))
                        return false;
                    SetPropertyValue<decimal?>(propertyName, value);
                }
                else
                {
                    SetPropertyValue<decimal?>(propertyName, null);
                }
            }
            if (Properties[propertyName] is PropertyValue<float?>)
            {
                if (!Equals(propertyValue, null) && !(Convert.ToString(propertyValue) == ""))
                {
                    if (!float.TryParse(Convert.ToString(propertyValue), out float value))
                        return false;
                    SetPropertyValue<float?>(propertyName, value);
                }
                else
                {
                    SetPropertyValue<float?>(propertyName, null);
                }
            }
            if (Properties[propertyName] is PropertyValue<double?>)
            {
                if (!Equals(propertyValue, null) && !(Convert.ToString(propertyValue) == ""))
                {
                    if (!double.TryParse(Convert.ToString(propertyValue), out double value))
                        return false;
                    SetPropertyValue<double?>(propertyName, value);
                }
                else
                {
                    SetPropertyValue<double?>(propertyName, null);
                }
            }
            return true;
        }
        /// <summary>
        /// Adds the property.
        /// </summary>
        /// <typeparam name="TValue">The type of the value.</typeparam>
        /// <param name="propertyName">Name of the property.</param>
        /// <param name="propertyColumn">The property column.</param>
        /// <exception cref="System.Exception">E00000071|{propertyName}</exception>
        protected void AddProperty<TValue>(string propertyName, PropertyValue<TValue> propertyColumn)
        {
            if (Equals(Properties, null))
                Properties = new Dictionary<string, Property>();
            if (ExistsProperty(propertyName.ToUpper()))
            {
                throw new Exception($"E00000071|{propertyName}");
            }
            Properties.Add(propertyName.ToUpper(), propertyColumn);
        }
        /// <summary>
        /// Gets the property.
        /// </summary>
        /// <typeparam name="TValue">The type of the value.</typeparam>
        /// <param name="propertyName">Name of the property.</param>
        /// <returns></returns>
        protected PropertyValue<TValue> GetProperty<TValue>(string propertyName)
        {
            PropertyValue<TValue> propertyColumn;
            if (!ExistsProperty(propertyName))
            {
                return default;
            }
            propertyColumn = Properties[propertyName.ToUpper()] as PropertyValue<TValue>;
            if (propertyColumn == null)
            {
                return default;
            }
            return propertyColumn;
        }
        /// <summary>
        /// Gets the property.
        /// </summary>
        /// <typeparam name="TValue">The type of the value.</typeparam>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns></returns>
        protected PropertyValue<TValue> GetProperty<TValue>(int propertyId)
        {
            return GetProperty<TValue>(GetNameProperty(propertyId));
        }
        /// <summary>
        /// Existses the property.
        /// </summary>
        /// <param name="propertyName">Name of the property.</param>
        /// <returns></returns>
        protected bool ExistsProperty(string propertyName)
        {
            return Properties?.ContainsKey(propertyName.ToUpper()) ?? false;
        }
        /// <summary>
        /// Gets the name property.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        /// <exception cref="System.Exception">E00000074|{TableName()}</exception>
        public string GetNameProperty(int id)
        {
            foreach (var property in Properties)
            {
                if (property.Value.FieldId == id)
                    return property.Key;
            }
            throw new Exception($"E00000074|{TableName()}");
        }
        /// <summary>
        /// Gets the property by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        /// <exception cref="System.Exception">E00000074|{TableName()}</exception>
        public Property GetPropertyById(int id)
        {
            foreach (var property in Properties)
            {
                if (property.Value.FieldId == id)
                    return property.Value;
            }
            throw new Exception($"E00000074|{TableName()}");
        }
        /// <summary>
        /// Gets the name of the property by.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns></returns>
        /// <exception cref="System.Exception">E00000075|{TableName()}</exception>
        public Property GetPropertyByName(string key)
        {
            foreach (var property in Properties)
            {
                if (string.Equals(property.Key, key, StringComparison.OrdinalIgnoreCase))
                    return property.Value;
            }
            throw new Exception($"E00000075|{TableName()}");
        }

        #endregion Methods for managing catalog properties
        #region Prewrite validations        
        /// <summary>
        /// Funcion pra personalizar el grabar en una los registros
        /// </summary>
        protected virtual void CustomValidationForNewPreWriteRegister()
        {
        }
        #endregion Prewrite validations
        #region Postwrite

        /// <summary>
        /// Funcion pra personalizar el grabar en una los registros
        /// </summary>
        protected virtual void CustomValidationForPostWrite()
        {
        }
        /// <summary>
        /// Loads the column properties.
        /// </summary>
        protected virtual void LoadColumnProperties()
        {

        }
        #endregion Postwrite
        #region Extrenal Constructor        
        /// <summary>
        /// Positions the load data values.
        /// </summary>
        protected virtual void PosLoadDataValues()
        {
        }
        /// <summary>
        /// Loads the field virtual values.
        /// </summary>
        protected virtual void LoadFieldVirtualValues()
        {

        }
        /// <summary>
        /// Saves the virtual values.
        /// </summary>
        protected virtual void SaveVirtualValues()
        {

        }

        #endregion Extrenal Constructor
        #region Methods for ABC                            
        /// <summary>
        /// Executes this instance.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T? Execute<T>() where T : class, new()
        {
            if (_DataAccess == null)
                return default;
            lock (_lock)
            {
                using (var connection = new HandlesConnection(_DataAccess))
                {
                    try
                    {
                        _ErrorMessage = new List<string>();
                        //Validaciones previas sobre el procedimiento
                        CustomValidationForNewPreWriteRegister();
                        if (ExistErrors())
                            return default;
                        ValidateWithSqlParameters();
                        var response = _DataAccess.GetGenericCollectionDataReaderWithSP<T>(TableName(), _sqlParameterList).FirstOrDefault();
                        //Validaciones posteriores sobre el procedimiento
                        CustomValidationForPostWrite();
                        return response;
                    }
                    catch (Exception ex)
                    {
                        _ErrorMessage.Add(ex.ToString());
                    }
                }
            }
            return default;
        }
        /// <summary>
        /// Stores the procedure execute scalar.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public async Task<T?> StoreProcedureExecuteScalar<T>()
        {
            if (_DataAccess == null)
                return default;
            using (var connection = new HandlesConnection(_DataAccess))
            {
                try
                {
                    _ErrorMessage = new List<string>();
                    ValidateWithSqlParameters();
                    return await Task.FromResult(_DataAccess.StoreProcedureExecuteScalar<T?>(TableName(), _sqlParameterList));
                }
                catch (Exception ex)
                {
                    //Manejo de exceptiones
                    _ErrorMessage.Add(ex.ToString());
                    return default;
                }
            }
        }
        /// <summary>
        /// Gets the data.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public async Task<T?> GetData<T>() where T : class, new()
        {
            List<T>? model = await GetList<T>();
            return model?.FirstOrDefault();
        }
        /// <summary>
        /// Gets the list.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public async Task<List<T>?> GetList<T>() where T : class, new()
        {
            if (_DataAccess == null)
                return default;
            using (var connection = new HandlesConnection(_DataAccess))
            {
                try
                {
                    _ErrorMessage = new List<string>();
                    ValidateWithSqlParameters();
                    return await Task.FromResult(_DataAccess.GetGenericCollectionDataReaderWithSP<T>(TableName(), _sqlParameterList).ToList());
                }
                catch (Exception ex)
                {
                    _ErrorMessage.Add(ex.ToString());
                    //Manejo de exceptiones
                    return default;
                }
            }
        }


        #endregion Methods for ABC
        #region Internal Metodos for validations        
        /// <summary>
        /// Validates the with SQL parameters.
        /// </summary>
        /// <returns></returns>
        private bool ValidateWithSqlParameters()
        {
            // Esta funcion se pone a prueba de desempeño, con el fin de evaluar el uso de switch dinamico
            StringBuilder query;
            PropertyValue<byte> byteProperty;
            PropertyValue<short> int16Property;
            PropertyValue<int> inte32Property;
            PropertyValue<long> int64Property;
            PropertyValue<double> doubleProperty;
            PropertyValue<float> singleProperty;
            PropertyValue<bool> boolProperty;
            PropertyValue<byte[]> bytesProperty;
            PropertyValue<string> stringProperty;
            PropertyValue<Guid> guidProperty;
            PropertyValue<DateTime> dateTimeProperty;
            PropertyValue<DateTimeOffset> dateTimeOffsetPropertie;
            PropertyValue<decimal> decimalProperty;
            PropertyValue<object> objectProperty;
            PropertyValue<byte?> byteNProperty;
            PropertyValue<short?> int16NProperty;
            PropertyValue<int?> int32NProperty;
            PropertyValue<long?> int64NProperty;
            PropertyValue<double?> doubleNProperty;
            PropertyValue<float?> singleNProperty;
            PropertyValue<bool?> boolNProperty;
            PropertyValue<DateTime?> dateTimeNProperty;
            PropertyValue<DateTimeOffset?> dateTimeOffsetNPropertie;
            PropertyValue<decimal?> decimalNProperty;

            string name;
            _sqlParameterList = new List<ParameterSql>();
            foreach (KeyValuePair<string, Property> loColumna in Properties)
            {
                //Hay campos en la base de datos que contiene espacios o caracteres como %, arreglamos los valores para poder hacer los querys
                if (loColumna.Key.Contains("%"))
                    name = string.Format("@{0}", loColumna.Key.Replace("%", "_"));
                else if (loColumna.Key.Contains(" "))
                    name = string.Format("@{0}", loColumna.Key.Replace(" ", "_"));
                else
                    name = string.Format("@{0}", loColumna.Key);
                new Switch(loColumna.Value)
                     .Case<PropertyValue<bool>>(_ =>
                     {
                         boolProperty = loColumna.Value as PropertyValue<bool>;
                         _sqlParameterList.Add(new ParameterSql(name, boolProperty.Value));
                     })
                     .Case<PropertyValue<byte>>(_ =>
                     {
                         byteProperty = loColumna.Value as PropertyValue<byte>;
                         _sqlParameterList.Add(new ParameterSql(name, byteProperty.Value));
                     })
                     .Case<PropertyValue<short>>(_ =>
                     {
                         int16Property = loColumna.Value as PropertyValue<short>;
                         _sqlParameterList.Add(new ParameterSql(name, int16Property.Value));
                     })
                     .Case<PropertyValue<int>>(_ =>
                     {
                         inte32Property = loColumna.Value as PropertyValue<int>;
                         _sqlParameterList.Add(new ParameterSql(name, inte32Property.Value));
                     })
                     .Case<PropertyValue<long>>(_ =>
                     {
                         int64Property = loColumna.Value as PropertyValue<long>;
                         _sqlParameterList.Add(new ParameterSql(name, int64Property.Value));
                     })
                     .Case<PropertyValue<DateTime>>(_ =>
                     {
                         dateTimeProperty = loColumna.Value as PropertyValue<DateTime>;
                         _sqlParameterList.Add(new ParameterSql(name, dateTimeProperty.Value.DateSqlParameters(true)));


                     })
                     .Case<PropertyValue<DateTimeOffset>>(_ =>
                     {
                         dateTimeOffsetPropertie = loColumna.Value as PropertyValue<DateTimeOffset>;
                         _sqlParameterList.Add(new ParameterSql(name, dateTimeOffsetPropertie.Value.DateSqlParameters(true)));
                     })
                     .Case<PropertyValue<decimal>>(_ =>
                     {
                         decimalProperty = loColumna.Value as PropertyValue<decimal>;
                         _sqlParameterList.Add(new ParameterSql(name, decimalProperty.Value));
                     })
                     .Case<PropertyValue<float>>(_ =>
                     {
                         singleProperty = loColumna.Value as PropertyValue<float>;
                         _sqlParameterList.Add(new ParameterSql(name, singleProperty.Value));
                     })
                     .Case<PropertyValue<double>>(_ =>
                     {
                         doubleProperty = loColumna.Value as PropertyValue<double>;
                         _sqlParameterList.Add(new ParameterSql(name, doubleProperty.Value));
                     })
                     .Case<PropertyValue<object>>(_ =>
                     {
                         objectProperty = loColumna.Value as PropertyValue<object>;
                         _sqlParameterList.Add(new ParameterSql(name, objectProperty.Value));
                     })
                     .Case<PropertyValue<byte[]>>(_ =>
                     {
                         bytesProperty = loColumna.Value as PropertyValue<byte[]>;
                         if (bytesProperty.Value == null)
                             _sqlParameterList.Add(new ParameterSql(name, System.Data.SqlTypes.SqlBinary.Null));//new Byte[] { }));
                         else
                             _sqlParameterList.Add(new ParameterSql(name, bytesProperty.Value));
                     })
                     .Case<PropertyValue<string>>(_ =>
                     {
                         stringProperty = loColumna.Value as PropertyValue<string>;
                         _sqlParameterList.Add(new ParameterSql(name, stringProperty.Value));
                     })
                      .Case<PropertyValue<Guid>>(_ =>
                      {
                          guidProperty = loColumna.Value as PropertyValue<Guid>;
                          _sqlParameterList.Add(new ParameterSql(name, guidProperty.Value));

                      })
                     .Case<PropertyValue<byte?>>(_ =>
                     {
                         byteNProperty = loColumna.Value as PropertyValue<byte?>;
                         _sqlParameterList.Add(new ParameterSql(name, byteNProperty.Value));
                     })
                     .Case<PropertyValue<bool?>>(_ =>
                     {
                         boolNProperty = loColumna.Value as PropertyValue<bool?>;
                         _sqlParameterList.Add(new ParameterSql(name, boolNProperty.Value));
                     })
                     .Case<PropertyValue<short?>>(_ =>
                     {
                         int16NProperty = loColumna.Value as PropertyValue<short?>;
                         _sqlParameterList.Add(new ParameterSql(name, int16NProperty.Value));
                     })
                     .Case<PropertyValue<int?>>(_ =>
                     {
                         int32NProperty = loColumna.Value as PropertyValue<int?>;
                         _sqlParameterList.Add(new ParameterSql(name, int32NProperty.Value));
                     })
                     .Case<PropertyValue<long?>>(_ =>
                     {
                         int64NProperty = loColumna.Value as PropertyValue<long?>;
                         _sqlParameterList.Add(new ParameterSql(name, int64NProperty.Value));
                     })
                     .Case<PropertyValue<DateTime?>>(_ =>
                     {
                         dateTimeNProperty = loColumna.Value as PropertyValue<DateTime?>;
                         if (!Equals(dateTimeNProperty.Value, null) && !Equals(dateTimeNProperty.Value, default(DateTime)))
                             _sqlParameterList.Add(new ParameterSql(name, Convert.ToDateTime(dateTimeNProperty.Value).DateSqlParameters(true)));
                         else
                             _sqlParameterList.Add(new ParameterSql(name, dateTimeNProperty.Value));
                     })
                     .Case<PropertyValue<DateTimeOffset?>>(_ =>
                     {
                         dateTimeOffsetNPropertie = loColumna.Value as PropertyValue<DateTimeOffset?>;
                         if (!Equals(dateTimeOffsetNPropertie.Value, null) && !Equals(dateTimeOffsetNPropertie.Value, default(DateTime)))
                             _sqlParameterList.Add(new ParameterSql(name, Convert.ToDateTime(dateTimeOffsetNPropertie.Value).DateSqlParameters(true)));
                         else
                             _sqlParameterList.Add(new ParameterSql(name, dateTimeOffsetNPropertie.Value));
                     })
                     .Case<PropertyValue<decimal?>>(_ =>
                     {
                         decimalNProperty = loColumna.Value as PropertyValue<decimal?>;
                         _sqlParameterList.Add(new ParameterSql(name, decimalNProperty.Value));
                     })
                     .Case<PropertyValue<float?>>(_ =>
                     {
                         singleNProperty = loColumna.Value as PropertyValue<float?>;
                         _sqlParameterList.Add(new ParameterSql(name, singleNProperty.Value));
                     })
                     .Case<PropertyValue<double?>>(_ =>
                     {
                         doubleNProperty = loColumna.Value as PropertyValue<double?>;

                         _sqlParameterList.Add(new ParameterSql(name, doubleNProperty.Value));
                     });
            }

            return true;
        }
        /// <summary>
        /// Validates the and create query for insert with SQL parameters.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        private bool ValidateAndCreateQueryForInsertWithSqlParameters<T>()
        {
            // Esta funcion se pone a prueba de desempeño, con el fin de evaluar el uso de switch dinamico
            StringBuilder query;
            PropertyValue<byte> byteProperty;
            PropertyValue<short> int16Property;
            PropertyValue<int> inte32Property;
            PropertyValue<long> int64Property;
            PropertyValue<double> doubleProperty;
            PropertyValue<float> singleProperty;
            PropertyValue<bool> boolProperty;
            PropertyValue<byte[]> bytesProperty;
            PropertyValue<string> stringProperty;
            PropertyValue<Guid> guidProperty;
            PropertyValue<DateTime> dateTimeProperty;
            PropertyValue<DateTimeOffset> dateTimeOffsetPropertie;
            PropertyValue<decimal> decimalProperty;
            PropertyValue<object> objectProperty;
            PropertyValue<byte?> byteNProperty;
            PropertyValue<short?> int16NProperty;
            PropertyValue<int?> int32NProperty;
            PropertyValue<long?> int64NProperty;
            PropertyValue<double?> doubleNProperty;
            PropertyValue<float?> singleNProperty;
            PropertyValue<bool?> boolNProperty;
            PropertyValue<DateTime?> dateTimeNProperty;
            PropertyValue<DateTimeOffset?> dateTimeOffsetNPropertie;
            PropertyValue<decimal?> decimalNProperty;
            PropertyValue<List<T>> listProperty;

            string name;
            _sqlParameterList = new List<ParameterSql>();
            foreach (KeyValuePair<string, Property> loColumna in Properties)
            {
                //Hay campos en la base de datos que contiene espacios o caracteres como %, arreglamos los valores para poder hacer los querys
                if (loColumna.Key.Contains("%"))
                    name = string.Format("@{0}", loColumna.Key.Replace("%", "_"));
                else if (loColumna.Key.Contains(" "))
                    name = string.Format("@{0}", loColumna.Key.Replace(" ", "_"));
                else
                    name = string.Format("@{0}", loColumna.Key);
                new Switch(loColumna.Value)
                     .Case<PropertyValue<bool>>(_ =>
                     {
                         boolProperty = loColumna.Value as PropertyValue<bool>;
                         _sqlParameterList.Add(new ParameterSql(name, boolProperty.Value));
                     })
                     .Case<PropertyValue<byte>>(_ =>
                     {
                         byteProperty = loColumna.Value as PropertyValue<byte>;
                         _sqlParameterList.Add(new ParameterSql(name, byteProperty.Value));
                     })
                     .Case<PropertyValue<short>>(_ =>
                     {
                         int16Property = loColumna.Value as PropertyValue<short>;
                         _sqlParameterList.Add(new ParameterSql(name, int16Property.Value));
                     })
                     .Case<PropertyValue<int>>(_ =>
                     {
                         inte32Property = loColumna.Value as PropertyValue<int>;
                         _sqlParameterList.Add(new ParameterSql(name, inte32Property.Value));
                     })
                     .Case<PropertyValue<long>>(_ =>
                     {
                         int64Property = loColumna.Value as PropertyValue<long>;
                         _sqlParameterList.Add(new ParameterSql(name, int64Property.Value));
                     })
                     .Case<PropertyValue<DateTime>>(_ =>
                     {
                         dateTimeProperty = loColumna.Value as PropertyValue<DateTime>;
                         _sqlParameterList.Add(new ParameterSql(name, dateTimeProperty.Value.DateSqlParameters(true)));


                     })
                     .Case<PropertyValue<DateTimeOffset>>(_ =>
                     {
                         dateTimeOffsetPropertie = loColumna.Value as PropertyValue<DateTimeOffset>;
                         _sqlParameterList.Add(new ParameterSql(name, dateTimeOffsetPropertie.Value.DateSqlParameters(true)));
                     })
                     .Case<PropertyValue<decimal>>(_ =>
                     {
                         decimalProperty = loColumna.Value as PropertyValue<decimal>;
                         _sqlParameterList.Add(new ParameterSql(name, decimalProperty.Value));
                     })
                     .Case<PropertyValue<float>>(_ =>
                     {
                         singleProperty = loColumna.Value as PropertyValue<float>;
                         _sqlParameterList.Add(new ParameterSql(name, singleProperty.Value));
                     })
                     .Case<PropertyValue<double>>(_ =>
                     {
                         doubleProperty = loColumna.Value as PropertyValue<double>;
                         _sqlParameterList.Add(new ParameterSql(name, doubleProperty.Value));
                     })
                     .Case<PropertyValue<object>>(_ =>
                     {
                         objectProperty = loColumna.Value as PropertyValue<object>;
                         _sqlParameterList.Add(new ParameterSql(name, objectProperty.Value));
                     })
                     .Case<PropertyValue<byte[]>>(_ =>
                     {
                         bytesProperty = loColumna.Value as PropertyValue<byte[]>;
                         if (bytesProperty.Value == null)
                             _sqlParameterList.Add(new ParameterSql(name, System.Data.SqlTypes.SqlBinary.Null));//new Byte[] { }));
                         else
                             _sqlParameterList.Add(new ParameterSql(name, bytesProperty.Value));
                     })
                     .Case<PropertyValue<string>>(_ =>
                     {
                         stringProperty = loColumna.Value as PropertyValue<string>;
                         _sqlParameterList.Add(new ParameterSql(name, stringProperty.Value));
                     })
                      .Case<PropertyValue<Guid>>(_ =>
                      {
                          guidProperty = loColumna.Value as PropertyValue<Guid>;
                          _sqlParameterList.Add(new ParameterSql(name, guidProperty.Value));

                      })
                     .Case<PropertyValue<byte?>>(_ =>
                     {
                         byteNProperty = loColumna.Value as PropertyValue<byte?>;
                         _sqlParameterList.Add(new ParameterSql(name, byteNProperty.Value));
                     })
                     .Case<PropertyValue<bool?>>(_ =>
                     {
                         boolNProperty = loColumna.Value as PropertyValue<bool?>;
                         _sqlParameterList.Add(new ParameterSql(name, boolNProperty.Value));
                     })
                     .Case<PropertyValue<short?>>(_ =>
                     {
                         int16NProperty = loColumna.Value as PropertyValue<short?>;
                         _sqlParameterList.Add(new ParameterSql(name, int16NProperty.Value));
                     })
                     .Case<PropertyValue<int?>>(_ =>
                     {
                         int32NProperty = loColumna.Value as PropertyValue<int?>;
                         _sqlParameterList.Add(new ParameterSql(name, int32NProperty.Value));
                     })
                     .Case<PropertyValue<long?>>(_ =>
                     {
                         int64NProperty = loColumna.Value as PropertyValue<long?>;
                         _sqlParameterList.Add(new ParameterSql(name, int64NProperty.Value));
                     })
                     .Case<PropertyValue<DateTime?>>(_ =>
                     {
                         dateTimeNProperty = loColumna.Value as PropertyValue<DateTime?>;
                         if (!Equals(dateTimeNProperty.Value, null) && !Equals(dateTimeNProperty.Value, default(DateTime)))
                             _sqlParameterList.Add(new ParameterSql(name, Convert.ToDateTime(dateTimeNProperty.Value).DateSqlParameters(true)));
                         else
                             _sqlParameterList.Add(new ParameterSql(name, dateTimeNProperty.Value));
                     })
                     .Case<PropertyValue<DateTimeOffset?>>(_ =>
                     {
                         dateTimeOffsetNPropertie = loColumna.Value as PropertyValue<DateTimeOffset?>;
                         if (!Equals(dateTimeOffsetNPropertie.Value, null) && !Equals(dateTimeOffsetNPropertie.Value, default(DateTime)))
                             _sqlParameterList.Add(new ParameterSql(name, Convert.ToDateTime(dateTimeOffsetNPropertie.Value).DateSqlParameters(true)));
                         else
                             _sqlParameterList.Add(new ParameterSql(name, dateTimeOffsetNPropertie.Value));
                     })
                     .Case<PropertyValue<decimal?>>(_ =>
                     {
                         decimalNProperty = loColumna.Value as PropertyValue<decimal?>;
                         _sqlParameterList.Add(new ParameterSql(name, decimalNProperty.Value));
                     })
                     .Case<PropertyValue<float?>>(_ =>
                     {
                         singleNProperty = loColumna.Value as PropertyValue<float?>;
                         _sqlParameterList.Add(new ParameterSql(name, singleNProperty.Value));
                     })
                     .Case<PropertyValue<double?>>(_ =>
                     {
                         doubleNProperty = loColumna.Value as PropertyValue<double?>;

                         _sqlParameterList.Add(new ParameterSql(name, doubleNProperty.Value));
                     })
                     .Case<PropertyValue<List<T>>>(_ =>
                     {
                         listProperty = loColumna.Value as PropertyValue<List<T>>;
                         _sqlParameterList.Add(new ParameterSql(name, listProperty.Value.ToDataTable(), listProperty.TypeName));
                     }
                     );
                ;
            }

            return true;
        }

        #endregion Internal Metodos for validations

    }
}
