namespace SupplierPortal.ProviderData.DataContext
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="SupplierPortal.ProviderData.Interfaces.IDbConnectContext" />
    public class DbConnectContext : IDbConnectContext
    {
        #region Variables
        private Dictionary<string, object> _sqlParameters;
        private List<ParameterSql> _sqlParametersList;

        #endregion Variables

        #region Properties              
        /// <summary>
        /// Obtiene o establece the data base.
        /// </summary>
        /// <value>
        /// The data base.
        /// </value>
        public DataBaseConfig DataBase { get; set; }
        /// <summary>
        /// Obtiene o establece the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        public string ConnectionString { get; set; }
        #endregion Properties

        #region Builders        
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="DbConnectContext"/> 
        /// </summary>
        public DbConnectContext()
        {
            _sqlParameters = new Dictionary<string, object>();
            _sqlParametersList = new List<ParameterSql>();
        }
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="DbConnectContext"/> 
        /// </summary>
        /// <param name="server">The server.</param>
        /// <param name="dataBaseName">Name of the data base.</param>
        public DbConnectContext(string server, string dataBaseName)
        {
            string stringConnection = string.Format("Data Source={0};Initial Catalog={1};Integrated Security=Yes;", server, dataBaseName);
            InternalBuilder(stringConnection, DatabaseEngines.SqlServer);
            DataBase.Owner = "dbo";

        }
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="DbConnectContext"/> 
        /// </summary>
        /// <param name="server">The server.</param>
        /// <param name="user">The user.</param>
        /// <param name="password">The password.</param>
        public DbConnectContext(string server, string user, string password)
        {
            string stringConnection = string.Format("Data Source={0};Initial Catalog=Master;User ID={1};Password={2}; ", server, user, password);
            InternalBuilder(stringConnection, DatabaseEngines.SqlServer);
            DataBase.Owner = "dbo";

        }
        public DbConnectContext(string server, string dataBaseName, string user, string password)
        {
            string stringConnection = string.Format("Data Source={0};Initial Catalog={1};User ID={2};Password={3}; ", server, dataBaseName, user, password);
            InternalBuilder(stringConnection, DatabaseEngines.SqlServer);
            DataBase.Owner = "dbo";

        }
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="DbConnectContext"/> 
        /// </summary>
        /// <param name="stringConection">The string conection.</param>
        /// <param name="engine">The engine.</param>
        public DbConnectContext(string stringConection, DatabaseEngines engine)
        {
            InternalBuilder(stringConection, engine);
        }

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="DbConnectContext"/> 
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        /// <exception cref="System.ArgumentNullException">ConnectionString</exception>
        public DbConnectContext(string connectionString)
        {

            if (ConnectionString == null)
            {
                ConnectionString = connectionString ?? throw new ArgumentNullException(nameof(ConnectionString));
            }
            InternalBuilder(ConnectionString, DatabaseEngines.SqlServer);
        }
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="DbConnectContext"/> 
        /// </summary>
        /// <param name="config">The configuration.</param>
        /// <exception cref="System.ArgumentNullException">ConnectionString</exception>
        public DbConnectContext(IConfiguration config)
        {

            if (ConnectionString == null)
            {
                ConnectionString = config.GetConnectionString("DBConnection") ?? throw new ArgumentNullException(nameof(ConnectionString));
            }
            InternalBuilder(ConnectionString, DatabaseEngines.SqlServer);
        }
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="DbConnectContext"/> 
        /// </summary>
        /// <param name="config">The configuration.</param>
        /// <param name="name">The name.</param>
        /// <exception cref="System.ArgumentNullException">ConnectionString</exception>
        public DbConnectContext(IConfiguration config, string name)
        {

            if (ConnectionString == null)
            {
                ConnectionString = config.GetConnectionString(name) ?? throw new ArgumentNullException(nameof(ConnectionString));
            }
            InternalBuilder(ConnectionString, DatabaseEngines.SqlServer);
        }
        /// <summary>
        /// Exists the connection to data base.
        /// </summary>
        public void ExistConnectionToDataBase()
        {
            try
            {
                using (var connection = new HandlesConnection(DataBase.StringConnection, DataBase.Engine))
                {
                    DataBase.ExistsConnection = true;
                }
            }
            catch
            {
                DataBase.ExistsConnection = false;
                throw;
            }
        }
        private void InitilizeColections()
        {
            _sqlParametersList = new List<ParameterSql>();
            _sqlParameters = new Dictionary<string, object>();
        }
        private void InternalBuilder(string stringConnection, DatabaseEngines engine)
        {
            DataBase = new DataBaseConfig
            {

                Engine = engine,
                UseSqlParameters = false,
                StringConnection = stringConnection
            };
            _sqlParameters = new Dictionary<string, object>();
            if (engine == DatabaseEngines.SqlServer)
                LoadServerVariables(stringConnection);
            ExistConnectionToDataBase();
        }
        private void LoadServerVariables(string connectionString)
        {
            SqlConnectionStringBuilder query = new SqlConnectionStringBuilder(connectionString);
            DataBase.Server = query.DataSource;
        }
        #endregion Builders

        #region Generics        
        /// <summary>
        /// Gets the generic list data.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query">The query.</param>
        /// <returns></returns>
        public List<T> GetGenericListData<T>(StringBuilder query) where T : class, new()
        {
            DataTable dataTable;

            dataTable = GetDataTable(query, "TablaGenerica");
            return dataTable.ToEnumerable<T>().ToList();
        }
        /// <summary>
        /// Gets the generic list data.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query">The query.</param>
        /// <param name="IEnumSqlParameters">The i enum SQL parameters.</param>
        /// <returns></returns>
        public List<T> GetGenericListData<T>(StringBuilder query, IEnumerable<ParameterSql> IEnumSqlParameters) where T : class, new()
        {
            DataTable dataTable;

            dataTable = GetDataTable(query, IEnumSqlParameters);
            return dataTable.ToEnumerable<T>().ToList();
        }
        /// <summary>
        /// Gets the generic field based collection.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query">The query.</param>
        /// <param name="field">The field.</param>
        /// <returns></returns>
        public HashSet<T> GetGenericFieldBasedCollection<T>(StringBuilder query, string field)
        {
            return GetGenericFieldBasedList<T>(query, field).ToHash();
        }
        /// <summary>
        /// Gets the generic field based collection.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query">The query.</param>
        /// <param name="field">The field.</param>
        /// <param name="IEnumSqlParameters">The i enum SQL parameters.</param>
        /// <returns></returns>
        public HashSet<T> GetGenericFieldBasedCollection<T>(StringBuilder query, string field, IEnumerable<ParameterSql> IEnumSqlParameters)
        {
            return GetGenericFieldBasedList<T>(query, field, IEnumSqlParameters).ToHash();
        }
        /// <summary>
        /// Gets the generic field based list.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query">The query.</param>
        /// <param name="field">The field.</param>
        /// <returns></returns>
        public List<T> GetGenericFieldBasedList<T>(StringBuilder query, string field)
        {
            if (string.IsNullOrEmpty(field))
            {
                return default;
            }
            using (DataTable dataTable = GetDataTable(query, "Tabla"))
            {
                if (!dataTable.Columns.Contains(field))
                {
                    return default;
                }
                return dataTable.AsEnumerable().Select(s => s.Field<T>(field)).ToList();
            }
        }

        /// <summary>
        /// Gets the generic field based list.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query">The query.</param>
        /// <param name="field">The field.</param>
        /// <param name="IEnumSqlParameters">The i enum SQL parameters.</param>
        /// <returns></returns>
        public List<T> GetGenericFieldBasedList<T>(StringBuilder query, string field, IEnumerable<ParameterSql> IEnumSqlParameters)
        {
            if (string.IsNullOrEmpty(field))
            {
                return null;
            }
            using (DataTable dataTable = GetDataTable(query, IEnumSqlParameters))
            {
                if (!dataTable.Columns.Contains(field))
                {
                    return null;
                }
                return dataTable.AsEnumerable().Select(s => s.Field<T>(field)).ToList();
            }
        }

        /// <summary>
        /// Gets the generic collection data.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query">The query.</param>
        /// <returns></returns>
        public HashSet<T> GetGenericCollectionData<T>(StringBuilder query) where T : class, new()
        {
            DataTable dataTable;
            dataTable = GetDataTable(query, "TablaGenerica");
            return dataTable.ToEnumerable<T>().ToHash();
        }

        /// <summary>
        /// Gets the generic collection data reader.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query">The query.</param>
        /// <returns></returns>
        public HashSet<T> GetGenericCollectionDataReader<T>(StringBuilder query) where T : class, new()
        {
            return GetGenericCollectionDataReader<T>(query, null);
        }

        /// <summary>
        /// Gets the generic collection data reader.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query">The query.</param>
        /// <param name="IEnumSqlParameters">The i enum SQL parameters.</param>
        /// <returns></returns>
        public HashSet<T> GetGenericCollectionDataReader<T>(StringBuilder query, IEnumerable<ParameterSql>? IEnumSqlParameters) where T : class, new()
        {
            T loInstanceOfT;
            HashSet<T> hashSet = new HashSet<T>();
            try
            {
                using (IDataReader dataReader = HandlesConnection.FillDataReader(query, IEnumSqlParameters))
                {
                    while (dataReader.Read())
                    {
                        //loInstanceOfT = Activator.CreateInstance<T>();
                        //Estes es mas rapido
                        loInstanceOfT = new T();
                        foreach (PropertyInfo loProperty in GetColumnNames<T>(dataReader))
                        {
                            loProperty.SetValue(loInstanceOfT, Extensions.ChangeType(dataReader[loProperty.Name], loProperty.PropertyType), null);
                        }
                        hashSet.Add(loInstanceOfT);
                    }
                }
                return hashSet;
            }
            finally
            {
                InitilizeColections();
            }
        }
        /// <summary>
        /// Gets the generic collection data reader with sp.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query">The query.</param>
        /// <param name="IEnumSqlParameters">The i enum SQL parameters.</param>
        /// <returns></returns>
        public List<T> GetGenericCollectionDataReaderWithSP<T>(string query, IEnumerable<ParameterSql> IEnumSqlParameters) where T : class, new()
        {
            T loInstanceOfT;
            List<T> hashSet = new List<T>();
            try
            {
                using (IDataReader dataReader = HandlesConnection.FillDataReader(new StringBuilder(query), IEnumSqlParameters, CommandType.StoredProcedure))
                {
                    while (dataReader.Read())
                    {
                        //Estes es mas rapido
                        loInstanceOfT = new T();
                        foreach (PropertyInfo loProperty in GetColumnNames<T>(dataReader))
                        {
                            loProperty.SetValue(loInstanceOfT, Extensions.ChangeType(dataReader[loProperty.Name], loProperty.PropertyType), null);
                        }
                        hashSet.Add(loInstanceOfT);
                    }
                }
                return hashSet;
            }
            finally
            {
                InitilizeColections();
            }
        }
        private IEnumerable<PropertyInfo> GetColumnNames<T>(IDataReader dataReader)
        {
            IEnumerable<string> columnNames;
            IEnumerable<PropertyInfo> infoProperties;
            const BindingFlags bindingFlags = BindingFlags.Public | BindingFlags.Instance;
            columnNames = dataReader.GetSchemaTable()
                                              .Rows
                                              .Cast<DataRow>()
                                              .Select(r => Convert.ToString(r["ColumnName"]).ToLower());
            infoProperties = typeof(T).GetProperties(bindingFlags);
            return infoProperties.Where(properties => columnNames.Contains(properties.Name.ToLower()));
        }

        /// <summary>
        /// Gets the generic collection data.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query">The query.</param>
        /// <param name="IEnumSqlParameters">The i enum SQL parameters.</param>
        /// <returns></returns>
        public HashSet<T> GetGenericCollectionData<T>(StringBuilder query, IEnumerable<ParameterSql> IEnumSqlParameters) where T : class, new()
        {
            DataTable dataTable = GetDataTable(query, IEnumSqlParameters);
            return dataTable.ToEnumerable<T>().ToHash();
        }

        #endregion Generics

        #region DataReader        
        /// <summary>
        /// Gets the data reader.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns></returns>
        public IDataReader GetDataReader(StringBuilder query)
        {
            try
            {
                using (var connection = new HandlesConnection(DataBase.StringConnection, DataBase.Engine))
                {
                    return HandlesConnection.FillDataReader(query, null);
                }
            }
            finally
            {
                InitilizeColections();
            }
        }
        /// <summary>
        /// Gets the data reader.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="IEnumSqlParameters">The i enum SQL parameters.</param>
        /// <returns></returns>
        public IDataReader GetDataReader(StringBuilder query, IEnumerable<ParameterSql> IEnumSqlParameters)
        {
            try
            {
                using (var connection = new HandlesConnection(DataBase.StringConnection, DataBase.Engine))
                {
                    return HandlesConnection.FillDataReader(query, IEnumSqlParameters);
                }
            }
            finally
            {
                InitilizeColections();
            }
        }

        #endregion DataReader

        #region Dataset        
        /// <summary>
        /// Gets the data set.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="table">The table.</param>
        /// <returns></returns>
        public DataSet GetDataSet(StringBuilder query, string table)
        {
            try
            {
                using (var connection = new HandlesConnection(DataBase.StringConnection, DataBase.Engine))
                {
                    return HandlesConnection.FillDataset(query, table);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                InitilizeColections();
            }
        }

        #endregion Dataset

        #region Dataview        
        /// <summary>
        /// Gets the data view.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns></returns>
        public DataView GetDataView(StringBuilder query)
        {
            DataTable dataSetResult;
            try
            {
                using (var connection = new HandlesConnection(DataBase.StringConnection, DataBase.Engine))
                {
                    dataSetResult = HandlesConnection.FillDataTable(query, "Table");
                }
                return new DataView(dataSetResult);
            }
            catch (Exception ex)
            {
                RecordLog(ex, query);
                throw;
            }
            finally
            {
                InitilizeColections();
            }
        }
        /// <summary>
        /// Gets the data view.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="IEnumSqlParams">The i enum SQL parameters.</param>
        /// <returns></returns>
        public DataView GetDataView(StringBuilder query, IEnumerable<ParameterSql> IEnumSqlParams)
        {
            DataTable dataSetResult;
            try
            {
                using (var connection = new HandlesConnection(DataBase.StringConnection, DataBase.Engine))
                {
                    if (DataBase.UseSqlParameters)
                    {
                        CreateSqlParameters();
                        dataSetResult = HandlesConnection.FillDataTable(query, _sqlParametersList);
                    }
                    else
                    {
                        dataSetResult = HandlesConnection.FillDataTable(query, IEnumSqlParams);
                    }
                }
                return new DataView(dataSetResult);
            }
            catch (Exception ex)
            {
                RecordLog(ex, query);
                throw;
            }
            finally
            {
                InitilizeColections();
            }
        }
        /// <summary>
        /// Gets the data view.
        /// </summary>
        /// <param name="table">The table.</param>
        /// <param name="query">The query.</param>
        /// <returns></returns>
        public DataView GetDataView(string table, StringBuilder query)
        {
            DataTable dataSetResult;
            try
            {
                using (var connection = new HandlesConnection(DataBase.StringConnection, DataBase.Engine))
                {
                    dataSetResult = HandlesConnection.FillDataTable(query, table);
                }
                return new DataView(dataSetResult);
            }
            catch (Exception ex)
            {
                RecordLog(ex, query);
                throw;
            }
            finally
            {
                InitilizeColections();
            }
        }

        #endregion Dataview

        #region Datatable        
        /// <summary>
        /// Gets the data table.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns></returns>
        public DataTable GetDataTable(StringBuilder query)
        {
            try
            {
                using (var connection = new HandlesConnection(DataBase.StringConnection, DataBase.Engine))
                {
                    if (DataBase.UseSqlParameters)
                    {
                        CreateSqlParameters();
                        return HandlesConnection.FillDataTable(query, _sqlParametersList);
                    }
                    return HandlesConnection.FillDataTable(query, "Table");
                }
            }
            catch (Exception ex)
            {
                RecordLog(ex, query);
                throw;
            }
            finally
            {
                InitilizeColections();
            }
        }
        /// <summary>
        /// Gets the data table.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="table">The table.</param>
        /// <returns></returns>
        public DataTable GetDataTable(StringBuilder query, string table)
        {
            try
            {
                using (var connection = new HandlesConnection(DataBase.StringConnection, DataBase.Engine))
                {
                    if (DataBase.UseSqlParameters)
                    {
                        CreateSqlParameters();
                        return HandlesConnection.FillDataTable(query, _sqlParametersList);
                    }
                    return HandlesConnection.FillDataTable(query, table);
                }
            }
            catch (Exception ex)
            {
                RecordLog(ex, query);
                throw;
            }
            finally
            {
                InitilizeColections();
            }
        }
        /// <summary>
        /// Gets the data table.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="IEnumSqlParams">The i enum SQL parameters.</param>
        /// <returns></returns>
        public DataTable GetDataTable(StringBuilder query, IEnumerable<ParameterSql> IEnumSqlParams)
        {
            try
            {
                using (var connection = new HandlesConnection(DataBase.StringConnection, DataBase.Engine))
                {
                    if (DataBase.UseSqlParameters)
                    {
                        CreateSqlParameters();
                        return HandlesConnection.FillDataTable(query, _sqlParametersList);
                    }
                    return HandlesConnection.FillDataTable(query, IEnumSqlParams);
                }
            }
            catch (Exception ex)
            {
                RecordLog(ex, query);
                throw;
            }
            finally
            {
                InitilizeColections();
            }
        }


        #endregion Datatable

        #region Exec command        
        /// <summary>
        /// Executes the command.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="parameters">The parameters.</param>
        /// <returns></returns>
        public int ExecuteCommand(StringBuilder query, IEnumerable<ParameterSql> parameters)
        {
            return ExecuteCommand(query, parameters, true);
        }
        /// <summary>
        /// Executes the command.
        /// </summary>
        /// <param name="psQuery">The ps query.</param>
        /// <param name="parameters">The parameters.</param>
        /// <param name="unlimited">if set to <c>true</c> [unlimited].</param>
        /// <returns></returns>
        public int ExecuteCommand(StringBuilder psQuery, IEnumerable<ParameterSql> parameters, bool unlimited)
        {
            try
            {
                using (var loConexion = new HandlesConnection(DataBase.StringConnection, DataBase.Engine))
                {
                    if (DataBase.UseSqlParameters)
                    {
                        CreateSqlParameters();
                        return HandlesConnection.ExecuteNonQuery(psQuery, _sqlParametersList, unlimited);
                    }
                    return HandlesConnection.ExecuteNonQuery(psQuery, parameters, unlimited);
                }
            }
            catch (Exception ex)
            {
                RecordLog(ex, psQuery);
                throw;
            }
            finally
            {
                InitilizeColections();
            }
        }

        /// <summary>
        /// Executes the command.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns></returns>
        public int ExecuteCommand(StringBuilder query)
        {
            return ExecuteCommand(query, null, true);
        }

        #endregion Exec command

        #region Execute        
        /// <summary>
        /// Validates the query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns></returns>
        public string ValidateQuery(StringBuilder query)
        {
            StringBuilder localQuery;
            try
            {
                localQuery = new StringBuilder();
                localQuery.AppendFormat("SET NOEXEC ON");
                localQuery.AppendFormat(" {0} ", query);
                localQuery.AppendFormat("SET NOEXEC OFF");
                return Convert.ToString(ExecuteScalar(localQuery));
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        /// <summary>
        /// Executes the scalar.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="IEnmSqlParameters">The i enm SQL parameters.</param>
        /// <returns></returns>
        public object ExecuteScalar(StringBuilder query, IEnumerable<ParameterSql> IEnmSqlParameters)
        {
            try
            {
                using (var connection = new HandlesConnection(DataBase.StringConnection, DataBase.Engine))
                {
                    if (DataBase.UseSqlParameters)
                    {
                        CreateSqlParameters();
                        return HandlesConnection.ExecuteScalar(query, _sqlParametersList);
                    }
                    return HandlesConnection.ExecuteScalar(query, IEnmSqlParameters);
                }
            }
            catch (Exception ex)
            {
                //if (ex.HResult != -2146232060 && !( ex.ToString().IndexOf("PRIMAR") > 0 ))
                if (!(ex.ToString().IndexOf("PRIMAR") > 0))
                {
                    //Se pone condion para evitar mandar un mensaje cuando se repita la llave duplicada
                    //esto es por la concurrencia en la bd al momento de insertar registros.
                    RecordLog(ex, query);
                    throw;
                }
                return null;
            }
            finally
            {
                InitilizeColections();
            }
        }
        /// <summary>
        /// Executes the scalar.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns></returns>
        public object ExecuteScalar(StringBuilder query)
        {
            return ExecuteScalar(query, null);
        }
        /// <summary>
        /// Executes the scalar.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query">The query.</param>
        /// <returns></returns>
        public T ExecuteScalar<T>(StringBuilder query)
        {
            return ExecuteScalar<T>(query, null);
        }
        /// <summary>
        /// Executes the scalar.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query">The query.</param>
        /// <param name="IEnmSqlParameters">The i enm SQL parameters.</param>
        /// <returns></returns>
        public T ExecuteScalar<T>(StringBuilder query, IEnumerable<ParameterSql> IEnmSqlParameters)
        {
            object result;
            Type nativeDataType = typeof(T);
            try
            {
                using (var connection = new HandlesConnection(DataBase.StringConnection, DataBase.Engine))
                {
                    if (DataBase.UseSqlParameters)
                    {
                        CreateSqlParameters();
                        result = HandlesConnection.ExecuteScalar(query, _sqlParametersList);
                    }
                    else
                    {
                        result = HandlesConnection.ExecuteScalar(query, IEnmSqlParameters);
                    }
                }
                if (Equals(result, DBNull.Value) || result?.Equals("") != false)
                {
                    return Extensions.GetDefaultValue<T>();
                }
                else
                {
                    return (T)Convert.ChangeType(result, nativeDataType);
                }
            }
            catch (Exception ex)
            {
                if (ex.HResult != -2146232060 && !(ex.ToString().IndexOf("PRIMAR") > 0))
                {
                    //Se pone condion para evitar mandar un mensaje cuando se repita la llave duplicada
                    //esto es por la concurrencia en la bd al momento de insertar registros.
                    RecordLog(ex, query);
                    throw;
                }
                return Extensions.GetDefaultValue<T>();
            }
            finally
            {
                InitilizeColections();
            }
        }

        #endregion Execute

        #region Execute store procedures        
        /// <summary>
        /// Stores the procedure execute scalar.
        /// </summary>
        /// <param name="storeName">Name of the store.</param>
        /// <param name="IEnmSqlParameters">The i enm SQL parameters.</param>
        /// <returns></returns>
        public object? StoreProcedureExecuteScalar(string storeName, IEnumerable<ParameterSql>? IEnmSqlParameters)
        {
            try
            {
                using (var connection = new HandlesConnection(DataBase.StringConnection, DataBase.Engine))
                {
                    if (DataBase.UseSqlParameters)
                    {
                        CreateSqlParameters();
                        return HandlesConnection.StoreProcedureExecuteScalar(storeName, _sqlParametersList);
                    }
                    return HandlesConnection.StoreProcedureExecuteScalar(storeName, IEnmSqlParameters);
                }
            }
            catch
            {

                throw;
            }
            finally
            {
                InitilizeColections();
            }
        }
        private void CreateSqlParameters()
        {
            _sqlParametersList = new List<ParameterSql>(_sqlParameters.Count);
            foreach (KeyValuePair<string, object> parameter in _sqlParameters)
            {
                _sqlParametersList.Add(new ParameterSql(parameter.Key, parameter.Value));
            }
        }
        /// <summary>
        /// Stores the procedure execute scalar.
        /// </summary>
        /// <param name="storeName">Name of the store.</param>
        /// <returns></returns>
        public object StoreProcedureExecuteScalar(string storeName)
        {
            return StoreProcedureExecuteScalar(storeName, null);
        }
        /// <summary>
        /// Stores the procedure execute scalar.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="storeName">Name of the store.</param>
        /// <param name="IEnmSqlParameters">The i enm SQL parameters.</param>
        /// <returns></returns>
        public T StoreProcedureExecuteScalar<T>(string storeName, IEnumerable<ParameterSql> IEnmSqlParameters)
        {
            object result;
            Type nativeDataType = typeof(T);
            try
            {
                using (var connection = new HandlesConnection(DataBase.StringConnection, DataBase.Engine))
                {
                    if (DataBase.UseSqlParameters)
                    {
                        CreateSqlParameters();
                        result = HandlesConnection.StoreProcedureExecuteScalar(storeName, _sqlParametersList);
                    }
                    else
                    {
                        result = HandlesConnection.StoreProcedureExecuteScalar(storeName, IEnmSqlParameters);
                    }
                }
                if (Equals(result, DBNull.Value) || result?.Equals("") != false)
                {
                    return Extensions.GetDefaultValue<T>();
                }
                else
                {
                    return (T)Convert.ChangeType(result, nativeDataType);
                }
            }
            catch (Exception ex)
            {
                if (ex.HResult != -2146232060 && !(ex.ToString().IndexOf("PRIMAR") > 0))
                {
                    //Se pone condion para evitar mandar un mensaje cuando se repita la llave duplicada
                    //esto es por la concurrencia en la bd al momento de insertar registros.
                    throw;
                }
                return Extensions.GetDefaultValue<T>();
            }
            finally
            {
                InitilizeColections();
            }
        }
        /// <summary>
        /// Stores the procedure execute scalar.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="storeName">Name of the store.</param>
        /// <returns></returns>
        public T StoreProcedureExecuteScalar<T>(string storeName)
        {
            return StoreProcedureExecuteScalar<T>(storeName, null);
        }

        #endregion Execute store procedures

        #region BulkCopuy        
        /// <summary>
        /// Inserts the bulk copy.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="IEnmTargetTable">The i enm target table.</param>
        /// <param name="targetTableName">Name of the target table.</param>
        public void InsertBulkCopy<T>(IEnumerable<T> IEnmTargetTable, string targetTableName)
        {
            using (DataTable dataTable = IEnmTargetTable.ToDataTable())
            {
                InsertBulkCopy(dataTable, targetTableName);
            }
        }
        /// <summary>
        /// Inserts the bulk copy.
        /// </summary>
        /// <param name="dataOriginTable">The data origin table.</param>
        /// <param name="targetTableName">Name of the target table.</param>
        public void InsertBulkCopy(DataSet dataOriginTable, string targetTableName)
        {
            InsertBulkCopy(dataOriginTable.Tables[0], targetTableName);
        }
        /// <summary>
        /// Inserts the bulk copy.
        /// </summary>
        /// <param name="dataOriginTable">The data origin table.</param>
        /// <param name="targetTableName">Name of the target table.</param>
        public void InsertBulkCopy(DataView dataOriginTable, string targetTableName)
        {
            InsertBulkCopy(dataOriginTable.ToTable(), targetTableName);
        }
        /// <summary>
        /// Inserts the bulk copy.
        /// </summary>
        /// <param name="dataOriginTable">The data origin table.</param>
        /// <param name="targetTableName">Name of the target table.</param>
        public void InsertBulkCopy(DataTable dataOriginTable, string targetTableName)
        {
            try
            {
                using (var connection = new HandlesConnection(DataBase.StringConnection, DataBase.Engine))
                {
                    HandlesConnection.InsertBulkCopy(dataOriginTable, targetTableName);
                }
            }
            catch
            {
                throw;
            }
            finally
            {
                InitilizeColections();
            }
        }
        /// <summary>
        /// Records the log.
        /// </summary>
        /// <param name="exception">The exception.</param>
        /// <param name="query">The query.</param>
        public void RecordLog(Exception exception, string query)
        {
            RecordLog(exception, new StringBuilder(query));
        }
        /// <summary>
        /// Records the log.
        /// </summary>
        /// <param name="ex">The ex.</param>
        /// <param name="query">The query.</param>
        public void RecordLog(Exception ex, StringBuilder query)
        {
            InsertLog(ex, query);
        }
        /// <summary>
        /// Records the log.
        /// </summary>
        /// <param name="exception">The exception.</param>
        public void RecordLog(Exception exception)
        {
            RecordLog(exception, new StringBuilder());
        }
        /// <summary>
        /// Records the log.
        /// </summary>
        /// <param name="exception">The exception.</param>
        /// <param name="queryList">The query list.</param>
        public void RecordLog(Exception exception, List<StringBuilder> queryList)
        {
            foreach (StringBuilder lsQuery in queryList)
            {
                RecordLog(exception, lsQuery);
            }
        }
        /// <summary>
        /// Inserts the log.
        /// </summary>
        /// <param name="exception">The exception.</param>
        /// <param name="query">The query.</param>
        private void InsertLog(Exception exception, StringBuilder query)
        {
            StringBuilder query2 = new StringBuilder();
            try
            {
                switch (DataBase.Engine)
                {
                    case DatabaseEngines.SqlServer:

                        break;

                    default:
                        break;
                }
            }
            catch (Exception ex)
            {

            }
        }
        /// <summary>
        /// Adds the parameter.
        /// </summary>
        /// <param name="parameterName">Name of the parameter.</param>
        /// <param name="parameterValue">The parameter value.</param>
        public void AddParameter(string parameterName, object parameterValue)
        {
            _sqlParameters[parameterName] = parameterValue;
        }
        /// <summary>
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <exception cref="System.NotImplementedException"></exception>
        public void Dispose()
        {
            throw new NotImplementedException();
        }
        #endregion BulkCopuy


    }
}
