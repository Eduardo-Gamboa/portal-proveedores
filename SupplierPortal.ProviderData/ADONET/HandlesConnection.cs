namespace SupplierPortal.ProviderData.ADONET
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.IDisposable" />
    public class HandlesConnection : IDisposable
    {
        #region Objetos de conexion

        /// <summary>
        /// The o current scope
        /// </summary>
        [ThreadStatic]
        private static HandlesConnection _oCurrentScope;

        /// <summary>
        /// The current SQL server transaction
        /// </summary>
        [ThreadStatic]
        private static IDbTransaction _CurrentSqlTransaction;

        /// <summary>
        /// The current SQL server connection
        /// </summary>
        [ThreadStatic]
        private static IDbConnection _CurrentSqlConnection;

        /// <summary>
        /// La cadena de conecion no es thread static Cadena de coenxion
        /// </summary>
        [ThreadStatic]
        private static string _StringConnection;

        /// <summary>
        /// Para el motor de la base de datos a la que se conectara
        /// </summary>
        [ThreadStatic]
        private static DatabaseEngines _DatabaseEngines;

        #endregion Objetos de conexion

        #region Variables

        /// <summary>
        /// _isDisposed
        /// </summary>
        private bool _isDisposed;

        /// <summary>
        /// Esta variable es para determinar quien fue la primera instancia. Ya que esta tendra un false como valor.
        /// Y se encargara de hacer el Dispose de la conexion
        /// </summary>
        private bool _isNested;

        #endregion Variables

        #region Propiedades

        /// <summary>
        /// Gets the current scope.
        /// </summary>
        /// <value>
        /// The current scope.
        /// </value>
        public static HandlesConnection CurrentScope
        {
            get
            {
                return _oCurrentScope;
            }
        }

        /// <summary>
        /// Gets the curren SQL server transaction.
        /// </summary>
        /// <value>
        /// The curren SQL server transaction.
        /// </value>
        public static IDbTransaction CurrenSqlTransaction
        {
            get
            {
                return _CurrentSqlTransaction;
            }
        }

        /// <summary>
        /// Gets the current SQL serve connection.
        /// </summary>
        /// <value>
        /// The current SQL serve connection.
        /// </value>
        public static IDbConnection CurrentSqlConnection
        {
            get
            {
                return _CurrentSqlConnection;
            }
        }

        #endregion Propiedades

        #region Constructores

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="HandlesConnection"/> 
        /// </summary>
        /// <param name="connection">The connection.</param>
        public HandlesConnection(DbConnectContext connection) : this(connection.DataBase.StringConnection, connection.DataBase.Engine)
        {
        }

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="HandlesConnection"/> 
        /// </summary>
        public HandlesConnection() : this(_StringConnection, _DatabaseEngines)
        {
        }
        public HandlesConnection(IConfiguration config)
        {
            DbConnectContext connection = new DbConnectContext(config);
            InternalBuilder(connection.DataBase.StringConnection, connection.DataBase.Engine);
        }
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="HandlesConnection"/> 
        /// </summary>
        /// <param name="stringConnection">The ps cadena conexion.</param>
        /// <param name="dataBaseEngines">The penm motor.</param>
        public HandlesConnection(string stringConnection, DatabaseEngines dataBaseEngines)
        {
            InternalBuilder(stringConnection, dataBaseEngines);
        }
        /// <summary>
        /// Internals the builder.
        /// </summary>
        /// <param name="stringConnection">The string connection.</param>
        /// <param name="dataBaseEngines">The data base engines.</param>
        private void InternalBuilder(string stringConnection, DatabaseEngines dataBaseEngines)
        {
            _StringConnection = stringConnection;
            _DatabaseEngines = dataBaseEngines;
            if (!Object.Equals(_oCurrentScope, null) && !_oCurrentScope._isDisposed)
            {
                //ConexionActual = _currentScope.ConexionActual;
                _isNested = true;
                //_bConexionAbierta = true;
            }
            else
            {
                StartConnection();
                Thread.BeginThreadAffinity();
                _oCurrentScope = this;
            }
        }
        #endregion Constructores

        #region Manejo de conexiones y transacciones

        /// <summary>
        /// Inicia la conexion a la base de datos
        /// </summary>
        private static void StartConnection()
        {
            //Crear la nueba conecion de datos
            switch (_DatabaseEngines)
            {
                case DatabaseEngines.SqlServer:
                    _CurrentSqlConnection = new SqlConnection(_StringConnection);
                    break;
            }
            if (_CurrentSqlConnection.State != ConnectionState.Open)
                _CurrentSqlConnection.Open();
        }

        /// <summary>
        /// Metodo para heredar a la conexion una transaccion
        /// </summary>
        public static void BeginTransaction()
        {
            if (HandlesConnection.CurrentScope == null)
                return;

            if (_CurrentSqlTransaction != null)
                return;
            var connectionsql = HandlesConnection.CurrentSqlConnection;
            if (connectionsql.State == System.Data.ConnectionState.Closed)
            {
                connectionsql.Open();
            }
            _CurrentSqlTransaction = connectionsql.BeginTransaction();
        }

        /// <summary>
        /// Funcion para confirmar la transaccion
        /// </summary>
        public static void CommitTransaction()
        {
            if (_CurrentSqlTransaction == null)
                return;
            _CurrentSqlTransaction.Commit();
            _CurrentSqlTransaction = null;
        }

        /// <summary>
        /// Fncion a para deshacer la transaccion
        /// </summary>
        public static void RollbackTransaction()
        {
            try
            {
                if (_CurrentSqlTransaction == null)
                    return;
                _CurrentSqlTransaction.Rollback();

            }
            catch
            {

            }
            finally
            {
                _CurrentSqlTransaction = null;
            }
        }

        /// <summary>
        /// Libera lso recursos de la conexion
        /// </summary>
        public void Dispose()
        {
            if (!_isNested && !_isDisposed)
            {
                switch (_DatabaseEngines)
                {
                    default:
                        if (_CurrentSqlTransaction != null)
                        {
                            _CurrentSqlTransaction.Dispose();
                            _CurrentSqlTransaction = null;
                        }
                        if (_CurrentSqlConnection != null)
                        {
                            _CurrentSqlConnection.Close();
                            _CurrentSqlConnection.Dispose();
                            _CurrentSqlConnection = null;
                        }
                        break;
                }
                _oCurrentScope = null;
                GC.SuppressFinalize(this);
                Thread.EndThreadAffinity();
                _isDisposed = true;
            }
        }

        #endregion Manejo de conexiones y transacciones

        #region Dataset

        /// <summary>
        /// Fills the dataset.
        /// </summary>
        /// <param name="query">The ps query.</param>
        /// <param name="psTabla">The ps tabla.</param>
        /// <returns></returns>
        public static DataSet FillDataset(StringBuilder query, string psTabla)
        {
            DataSet ldtsResultado = new DataSet();
            switch (_DatabaseEngines)
            {
                case DatabaseEngines.SqlServer:
                    if (_CurrentSqlTransaction == null)
                        SqlServerHelper.FillDataset((SqlConnection)_CurrentSqlConnection, System.Data.CommandType.Text, query.ToString(), ldtsResultado, new string[] { psTabla });
                    else
                        SqlServerHelper.FillDataset((SqlTransaction)_CurrentSqlTransaction, System.Data.CommandType.Text, query.ToString(), ldtsResultado, new string[] { psTabla });
                    break;

            }
            return ldtsResultado;
        }

        #endregion Dataset

        #region DataReader

        /// <summary>
        /// Fills the data reader.
        /// </summary>
        /// <param name="query">The ps query.</param>
        /// <returns></returns>
        public static IDataReader FillDataReader(StringBuilder query)
        {
            switch (_DatabaseEngines)
            {
                case DatabaseEngines.SqlServer:
                default:
                    if (_CurrentSqlTransaction == null)
                        return SqlServerHelper.FillDataReader((SqlConnection)_CurrentSqlConnection, System.Data.CommandType.Text, query);
                    else
                        return SqlServerHelper.FillDataReader((SqlTransaction)_CurrentSqlTransaction, System.Data.CommandType.Text, query);
            }
        }

        /// <summary>
        /// Fills the data reader.
        /// </summary>
        /// <param name="query">The ps query.</param>
        /// <param name="parameters">The po parametros.</param>
        /// <returns></returns>
        public static IDataReader FillDataReader(StringBuilder query, IEnumerable<ParameterSql> parameters)
        {
            switch (_DatabaseEngines)
            {
                case DatabaseEngines.SqlServer:
                default:
                    if (_CurrentSqlTransaction == null)
                        return SqlServerHelper.FillDataReader((SqlConnection)_CurrentSqlConnection, System.Data.CommandType.Text, query, parameters);
                    else
                        return SqlServerHelper.FillDataReader((SqlTransaction)_CurrentSqlTransaction, System.Data.CommandType.Text, query, parameters);

            }
        }
        /// <summary>
        /// Fills the data reader.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="parameters">The parameters.</param>
        /// <param name="commandType">Type of the command.</param>
        /// <returns></returns>
        public static IDataReader FillDataReader(StringBuilder query, IEnumerable<ParameterSql> parameters, CommandType commandType)
        {
            switch (_DatabaseEngines)
            {
                case DatabaseEngines.SqlServer:
                default:
                    if (_CurrentSqlTransaction == null)
                        return SqlServerHelper.FillDataReader((SqlConnection)_CurrentSqlConnection, commandType, query, parameters);
                    else
                        return SqlServerHelper.FillDataReader((SqlTransaction)_CurrentSqlTransaction, commandType, query, parameters);

            }
        }
        #endregion DataReader

        #region DataTable

        /// <summary>
        /// Fills the data table.
        /// </summary>
        /// <param name="query">The ps query.</param>
        /// <param name="psTabla">The ps tabla.</param>
        /// <returns></returns>
        public static DataTable FillDataTable(StringBuilder query, string psTabla)
        {
            DataTable ldtResultado = new DataTable();
            switch (_DatabaseEngines)
            {
                case DatabaseEngines.SqlServer:
                    if (_CurrentSqlTransaction == null)
                        SqlServerHelper.FillDataTable((SqlConnection)_CurrentSqlConnection, System.Data.CommandType.Text, query.ToString(), ldtResultado, new string[] { psTabla });
                    else
                        SqlServerHelper.FillDataTable((SqlTransaction)_CurrentSqlTransaction, System.Data.CommandType.Text, query.ToString(), ldtResultado, new string[] { psTabla });
                    break;

            }
            return ldtResultado;
        }

        /// <summary>
        /// Fills the data table.
        /// </summary>
        /// <param name="query">The ps query.</param>
        /// <returns></returns>
        public static DataTable FillDataTable(StringBuilder query)
        {
            return FillDataTable(query, "Tabla");
        }

        /// <summary>
        /// Fills the data table.
        /// </summary>
        /// <param name="query">The ps query.</param>
        /// <param name="parameters">The po parametros.</param>
        /// <returns></returns>
        public static DataTable FillDataTable(StringBuilder query, IEnumerable<ParameterSql> parameters)
        {
            DataTable ldtResultado = new DataTable();
            switch (_DatabaseEngines)
            {
                case DatabaseEngines.SqlServer:
                    if (_CurrentSqlTransaction == null)
                        SqlServerHelper.FillDataTable((SqlConnection)_CurrentSqlConnection, System.Data.CommandType.Text, query, ldtResultado, parameters);
                    else
                        SqlServerHelper.FillDataTable((SqlTransaction)_CurrentSqlTransaction, System.Data.CommandType.Text, query, ldtResultado, parameters);
                    break;

            }
            return ldtResultado;
        }

        #endregion DataTable

        #region Ejecuta comando

        /// <summary>
        /// Executes the non query.
        /// </summary>
        /// <param name="query">The ps query.</param>
        /// <returns></returns>
        public static int ExecuteNonQuery(StringBuilder query)
        {
            switch (_DatabaseEngines)
            {
                case DatabaseEngines.SqlServer:
                    if (_CurrentSqlTransaction == null)
                        return SqlServerHelper.ExecuteNonQuery((SqlConnection)_CurrentSqlConnection, System.Data.CommandType.Text, query.ToString());
                    else
                        return SqlServerHelper.ExecuteNonQuery((SqlTransaction)_CurrentSqlTransaction, System.Data.CommandType.Text, query.ToString());


            }
            return 0;
        }

        /// <summary>
        /// Ejecutas the comando.
        /// </summary>
        /// <param name="query">The ps query.</param>
        /// <param name="parameters">The po parametros.</param>
        /// <param name="pbIlimitado">if set to <c>true</c> [pb ilimitado].</param>
        public static int ExecuteNonQuery(StringBuilder query, IEnumerable<ParameterSql> parameters, bool pbIlimitado)
        {
            switch (_DatabaseEngines)
            {
                case DatabaseEngines.SqlServer:
                    if (_CurrentSqlTransaction == null)
                        return SqlServerHelper.ExecuteNonQuery((SqlConnection)_CurrentSqlConnection, System.Data.CommandType.Text, query, parameters, pbIlimitado);
                    else
                        return SqlServerHelper.ExecuteNonQuery((SqlTransaction)_CurrentSqlTransaction, System.Data.CommandType.Text, query, parameters, pbIlimitado);

            }
            return 0;
        }

        /// <summary>
        /// Executes the non query.
        /// </summary>
        /// <param name="query">The ps query.</param>
        /// <param name="parameters">The po parametros.</param>
        /// <returns></returns>
        public static int ExecuteNonQuery(StringBuilder query, IEnumerable<ParameterSql> parameters)
        {
            return ExecuteNonQuery(query, parameters, true);
        }



        #endregion Ejecuta comando

        #region Ejectua escalar

        /// <summary>
        /// Ejecutas the escalar.
        /// </summary>
        /// <param name="query">The ps query.</param>
        /// <param name="parameters">The po parametros.</param>
        /// <returns></returns>
        public static object ExecuteScalar(StringBuilder query, IEnumerable<ParameterSql> parameters)
        {
            switch (_DatabaseEngines)
            {
                case DatabaseEngines.SqlServer:
                default:
                    if (_CurrentSqlTransaction == null)
                        return SqlServerHelper.ExecuteScalar((SqlConnection)_CurrentSqlConnection, System.Data.CommandType.Text, query, parameters);
                    else
                        return SqlServerHelper.ExecuteScalar((SqlTransaction)_CurrentSqlTransaction, System.Data.CommandType.Text, query, parameters);


            }
        }

        /// <summary>
        /// Ejecutas the escalar.
        /// </summary>
        /// <param name="query">The ps query.</param>
        /// <returns></returns>
        public static object? ExecuteScalar(StringBuilder query)
        {
            switch (_DatabaseEngines)
            {
                case DatabaseEngines.SqlServer:
                    if (_CurrentSqlTransaction == null)
                        return SqlServerHelper.ExecuteScalar((SqlConnection)_CurrentSqlConnection, System.Data.CommandType.Text, query.ToString());
                    else
                        return SqlServerHelper.ExecuteScalar((SqlTransaction)_CurrentSqlTransaction, System.Data.CommandType.Text, query.ToString());


            }
            return null;
        }

        #endregion Ejectua escalar

        #region Store procedure

        /// <summary>
        /// Ejecutas the comando procedimiento almacenado.
        /// </summary>
        /// <param name="psNombre">The ps nombre.</param>
        /// <returns></returns>
        public static int StoreProcedureExecuteNonQuery(string psNombre)
        {
            return StoreProcedureExecuteNonQuery(psNombre, null);
        }

        /// <summary>
        /// Ejecutas the sp.
        /// </summary>
        /// <param name="psNombre">The ps nombre.</param>
        /// <param name="parameters">The po parametros.</param>
        public static int StoreProcedureExecuteNonQuery(string psNombre, IEnumerable<ParameterSql>? parameters)
        {
            switch (_DatabaseEngines)
            {
                case DatabaseEngines.SqlServer:
                    if (_CurrentSqlTransaction == null)
                        return SqlServerHelper.StoreProcedureExecuteNonQuery((SqlConnection)_CurrentSqlConnection, System.Data.CommandType.StoredProcedure, psNombre, parameters);
                    else
                        return SqlServerHelper.StoreProcedureExecuteNonQuery((SqlTransaction)_CurrentSqlTransaction, System.Data.CommandType.StoredProcedure, psNombre, parameters);

            }
            return 0;
        }

        /// <summary>
        /// Ejecutas the escalar procedimiento almacenado.
        /// </summary>
        /// <param name="psNombre">The ps nombre.</param>
        /// <returns></returns>
        public static object? StoreProcedureExecuteScalar(string psNombre)
        {
            return StoreProcedureExecuteScalar(psNombre, null);
        }

        /// <summary>
        /// Ejecutas the escalar procedimiento almacenado.
        /// </summary>
        /// <param name="psNombre">The ps nombre.</param>
        /// <param name="parameters">The po parametros.</param>
        /// <returns></returns>
        public static object? StoreProcedureExecuteScalar(string psNombre, IEnumerable<ParameterSql>? parameters)
        {
            switch (_DatabaseEngines)
            {
                case DatabaseEngines.SqlServer:
                    if (_CurrentSqlTransaction == null)
                        return SqlServerHelper.StoreProcedureExecuteScalar((SqlConnection)_CurrentSqlConnection, System.Data.CommandType.StoredProcedure, psNombre, parameters);
                    else
                        return SqlServerHelper.StoreProcedureExecuteScalar((SqlTransaction)_CurrentSqlTransaction, System.Data.CommandType.StoredProcedure, psNombre, parameters);

            }
            return null;
        }

        #endregion Store procedure

        #region Bulkcopy

        /// <summary>
        /// Inserts the bulk copy.
        /// </summary>
        /// <param name="pdtTablaOrigen">The PDT tabla origen.</param>
        /// <param name="psTablaDestino">The ps tabla destino.</param>
        public static void InsertBulkCopy(DataTable pdtTablaOrigen, string psTablaDestino)
        {
            switch (_DatabaseEngines)
            {
                case DatabaseEngines.SqlServer:
                case DatabaseEngines.MySql:
                case DatabaseEngines.PostgressSql:
                case DatabaseEngines.Oracle:
                case DatabaseEngines.Odbc:
                case DatabaseEngines.OleDb:
                    InsertBuilkCopyByRows(pdtTablaOrigen, psTablaDestino);
                    break;
            }
        }
        /// <summary>
        /// Inserts the builk copy by rows.
        /// </summary>
        /// <param name="pdtTablaOrigen">The PDT tabla origen.</param>
        /// <param name="psTablaDestino">The ps tabla destino.</param>
        private static void InsertBuilkCopyByRows(DataTable pdtTablaOrigen, string psTablaDestino)
        {
            StringBuilder query = new StringBuilder();
            StringBuilder columns = new StringBuilder();
            StringBuilder rows = new StringBuilder();
            List<ParameterSql> parameters;
            query.AppendFormat("Insert into {0}", psTablaDestino);
            foreach (DataColumn column in pdtTablaOrigen.Columns)
            {
                columns.AppendFormat("{0},", column.ColumnName);
                rows.AppendFormat("@{0},", column.ColumnName);
            }
            query.AppendFormat(" ({0}) values({1}) ", columns.Remove(columns.Length - 1, 1), rows.Remove(rows.Length - 1, 1));
            foreach (DataRow row in pdtTablaOrigen.Rows)
            {
                parameters = new List<ParameterSql>();
                foreach (DataColumn column in pdtTablaOrigen.Columns)
                {
                    parameters.Add(new ParameterSql($"@{column.ColumnName}", row[column.ColumnName]));
                }
                ExecuteNonQuery(query, parameters);
            }
        }
        /// <summary>
        /// Originals the insert builk copy.
        /// </summary>
        /// <param name="pdtTablaOrigen">The PDT tabla origen.</param>
        /// <param name="psTablaDestino">The ps tabla destino.</param>
        private static void OriginalInsertBuilkCopy(DataTable pdtTablaOrigen, string psTablaDestino)
        {
            if (_CurrentSqlTransaction != null)
            {
                using (SqlBulkCopy loBulkCopy = new SqlBulkCopy((SqlConnection)_CurrentSqlConnection, SqlBulkCopyOptions.Default, (SqlTransaction)_CurrentSqlTransaction))
                {
                    loBulkCopy.BatchSize = pdtTablaOrigen.Rows.Count;
                    loBulkCopy.DestinationTableName = psTablaDestino;
                    loBulkCopy.BulkCopyTimeout = 0;
                    loBulkCopy.WriteToServer(pdtTablaOrigen);
                }
            }
            else
            {
                using (SqlBulkCopy loBulkCopy = new SqlBulkCopy((SqlConnection)_CurrentSqlConnection))
                {
                    loBulkCopy.NotifyAfter = 1;
                    loBulkCopy.BatchSize = pdtTablaOrigen.Rows.Count;
                    loBulkCopy.DestinationTableName = psTablaDestino;
                    loBulkCopy.BulkCopyTimeout = 0;
                    loBulkCopy.WriteToServer(pdtTablaOrigen);
                }
            }
        }
        #endregion Bulkcopy
    }
}
