namespace SupplierPortal.ProviderData.ADONET.Utilities
{
    /// <summary>
    /// 
    /// </summary>
    public class DataBaseConfig
    {
        #region Properties        
        /// <summary>
        /// Obtiene o establece the linked server.
        /// </summary>
        /// <value>
        /// The linked server.
        /// </value>
        public string LinkedServer { get; set; }
        /// <summary>
        /// Obtiene o establece the server.
        /// </summary>
        /// <value>
        /// The server.
        /// </value>
        public string Server { get; set; }
        /// <summary>
        /// Obtiene o establece the catalog.
        /// </summary>
        /// <value>
        /// The catalog.
        /// </value>
        public string Catalog { get; set; }
        /// <summary>
        /// Obtiene o establece the user.
        /// </summary>
        /// <value>
        /// The user.
        /// </value>
        public string User { get; set; }
        /// <summary>
        /// Obtiene o establece the password.
        /// </summary>
        /// <value>
        /// The password.
        /// </value>
        public string Password { get; set; }
        /// <summary>
        /// Obtiene o establece the owner.
        /// </summary>
        /// <value>
        /// The owner.
        /// </value>
        public string Owner { get; set; }
        /// <summary>
        /// Obtiene o establece the prefix.
        /// </summary>
        /// <value>
        /// The prefix.
        /// </value>
        public string Prefix { get; set; }
        /// <summary>
        /// Obtiene o establece the postfix.
        /// </summary>
        /// <value>
        /// The postfix.
        /// </value>
        public string Postfix { get; set; }
        /// <summary>
        /// Obtiene o establece the string connection.
        /// </summary>
        /// <value>
        /// The string connection.
        /// </value>
        public string StringConnection { get; set; }
        /// <summary>
        /// Obtiene o establece the engine.
        /// </summary>
        /// <value>
        /// The engine.
        /// </value>
        public DatabaseEngines Engine { get; set; }
        /// <summary>
        /// Gets the data base object prefix log data.
        /// </summary>
        /// <value>
        /// The data base object prefix log data.
        /// </value>
        public string DataBaseObjectPrefixLogData
        {
            get
            {
                return "xsH";
            }
        }
        /// <summary>
        /// Obtiene o establece a value indicating whether [use SQL parameters].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use SQL parameters]; otherwise, <c>false</c>.
        /// </value>
        public bool UseSqlParameters { get; set; }
        /// <summary>
        /// Obtiene o establece a value indicating whether [exists connection].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [exists connection]; otherwise, <c>false</c>.
        /// </value>
        public bool ExistsConnection { get; set; }

        #endregion Properties        
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="DataBaseConfig"/> 
        /// </summary>
        public DataBaseConfig()
        {
        }
        /// <summary>
        /// Tables the name.
        /// </summary>
        /// <param name="tableName">Name of the table.</param>
        /// <param name="usePrefixObject">if set to <c>true</c> [use prefix object].</param>
        /// <param name="isHistoryCatalog">if set to <c>true</c> [is history catalog].</param>
        /// <param name="isHistoryTable">if set to <c>true</c> [is history table].</param>
        /// <returns></returns>
        public string TableName(string tableName, bool usePrefixObject, bool isHistoryCatalog, bool isHistoryTable)
        {
            string catalogName;
            string localTableName;
            StringBuilder stringName;
            catalogName = Catalog;
            if (isHistoryTable)
                localTableName = String.Format("{0}{1}{2}{3}", usePrefixObject ? Prefix : "", DataBaseObjectPrefixLogData, tableName, Convert.ToString(Postfix));
            else
            {
                localTableName = String.Format("{0}{1}{2}", usePrefixObject ? Prefix : "", tableName, Convert.ToString(Postfix));
            }
            stringName = new StringBuilder();
            switch (Engine)
            {
                case DatabaseEngines.SqlServer:
                    if (!String.IsNullOrEmpty(LinkedServer))
                        stringName.AppendFormat("[{0}].", LinkedServer);
                    stringName.AppendFormat("[{0}].[{1}].[{2}]", catalogName, Owner, localTableName);
                    break;

                default:
                    stringName.AppendFormat("[{0}].[{1}].[{2}]", catalogName, Owner, localTableName);
                    break;
            }
            return stringName.ToString();
        }
        /// <summary>
        /// Tables the name.
        /// </summary>
        /// <param name="tableName">Name of the table.</param>
        /// <param name="usePrefixObject">if set to <c>true</c> [use prefix object].</param>
        /// <param name="isHistoryCatalog">if set to <c>true</c> [is history catalog].</param>
        /// <returns></returns>
        public string TableName(string tableName, bool usePrefixObject, bool isHistoryCatalog)
        {
            return TableName(tableName, usePrefixObject, isHistoryCatalog, false);
        }
        /// <summary>
        /// Tables the name.
        /// </summary>
        /// <param name="tableName">Name of the table.</param>
        /// <param name="usePrefixObject">if set to <c>true</c> [use prefix object].</param>
        /// <returns></returns>
        public string TableName(string tableName, bool usePrefixObject)
        {
            return TableName(tableName, usePrefixObject, false, false);
        }
        /// <summary>
        /// Tables the name.
        /// </summary>
        /// <param name="tableName">Name of the table.</param>
        /// <returns></returns>
        public string TableName(string tableName)
        {
            return TableName(tableName, true, false, false);
        }
        /// <summary>
        /// Creates the string conection.
        /// </summary>
        public void CreateStringConection()
        {
            StringBuilder connection;
            if (!String.IsNullOrEmpty(StringConnection))
            {
                GetValueFromStringConnection();
                return;
            }
            connection = new StringBuilder();

            switch (Engine)
            {
                case DatabaseEngines.SqlServer:
                    connection.AppendFormat("Persist Security Info=True");
                    connection.AppendFormat(";Initial Catalog={0}", Catalog);
                    connection.AppendFormat(";Data Source={0}", Server);
                    if (!string.IsNullOrEmpty(User) && !string.IsNullOrEmpty(Password))
                    {
                        connection.AppendFormat(";User id={0}", User);
                        connection.AppendFormat(";Password={0}", Password);
                    }
                    else
                    {
                        connection.AppendFormat(" ;Integrated Security=True ");
                    }
                    connection.AppendFormat(" ;MultipleActiveResultSets=True ");
                    break;

                default:
                    connection.AppendFormat("Persist Security Info=True");
                    connection.AppendFormat(";Initial Catalog={0}", Catalog);
                    connection.AppendFormat(";Data Source={0}", Server);
                    if (!string.IsNullOrEmpty(User) && !string.IsNullOrEmpty(Password))
                    {
                        connection.AppendFormat(";User id={0}", User);
                        connection.AppendFormat(";Password={0}", Password);
                    }
                    else
                    {
                        connection.AppendFormat(" ;Integrated Security=True ");
                    }
                    connection.AppendFormat(" ;MultipleActiveResultSets=True ");
                    break;
            }
            StringConnection = connection.ToString();
        }
        /// <summary>
        /// Gets the value from string connection.
        /// </summary>
        public void GetValueFromStringConnection()
        {
            SqlConnectionStringBuilder sqlConnection;

            switch (Engine)
            {
                case DatabaseEngines.SqlServer:
                default:
                    sqlConnection = new SqlConnectionStringBuilder(StringConnection);
                    if (String.IsNullOrEmpty(Catalog))
                        Catalog = sqlConnection.InitialCatalog;
                    if (String.IsNullOrEmpty(User))
                        User = sqlConnection.UserID;
                    if (String.IsNullOrEmpty(Password))
                        Password = sqlConnection.Password;
                    if (String.IsNullOrEmpty(Server))
                        Server = sqlConnection.DataSource;
                    break;

            }
        }
    }
}
