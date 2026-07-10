using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Runtime.Caching;
using System.Configuration;
using VENTAS.Dominio.EntidadesTransaccionales;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;
using VENTAS.Infraestructura.Helper;
using System.Dynamic;
using System.Collections;

namespace VENTAS.Infraestructura.Dao
{
    public class SqlAdapter
    {
        public string ConexionString { get; set; }
        public int Timeout { get; set; }

        public SqlTransaction MySqlTransaction { get; set; }
        public SqlConnection MySqlConnection { get; set; }

        #region TRANSACTION
        public void BeginTransaction()
        {
            MySqlConnection = new SqlConnection(ConexionString);

            if (MySqlConnection.State == ConnectionState.Closed)
                MySqlConnection.Open();

            MySqlTransaction = MySqlConnection.BeginTransaction("MySqlTransaction");


        }
        public void CommitTransaction()
        {
            MySqlTransaction.Commit();
            MySqlConnection.Close();
            MySqlConnection.Dispose();

        }
        public void RollBackTransaction()
        {
            MySqlTransaction.Rollback();
            MySqlConnection.Close();
            MySqlConnection.Dispose();

        }

        public object ExecuteQueryTransaction(string query, params object[] parameters)
        {
            return ExecuteQueryTransaction(query, CommandType.StoredProcedure, parameters);
        }
        public object ExecuteQueryTransaction(string query, CommandType tipoComando, params object[] parameters)
        {

            try
            {
                SqlParameter[] parametersSql = null;
                if (parameters.Any())
                    parametersSql = (tipoComando == CommandType.StoredProcedure
                                                       ? getParameters(parameters, query)
                                                       : getParameters(parameters));

                using (var cm = new SqlCommand(query, MySqlConnection))
                {
                    cm.Transaction = MySqlTransaction;
                    cm.CommandType = tipoComando;
                    if (Timeout >= 0)
                        cm.CommandTimeout = Timeout;

                    if (parameters.Any())
                        cm.Parameters.AddRange(parametersSql);


                    return cm.ExecuteScalar();

                }

            }
            catch (SqlException sq)
            {
                throw sq;
            }



        }

        #endregion

        #region FUNCIONES
        public SqlAdapter()
        {

            ConexionString = ConfigurationManager.ConnectionStrings["default"].ConnectionString;
            Timeout = -1;
        }
        public SqlAdapter(string cn)
        {
            ConexionString = cn;
            Timeout = -1;
        }

        public Paginado<T> Paginar<T>(string query, params object[] parameters)
        {
            return Paginar<T>(query, CommandType.StoredProcedure, parameters);
        }

        public Paginado<T> Paginar<T>(string query, CommandType tipoComando, params object[] parameters)
        {
            Paginado<T> result = new Paginado<T> { Data = new List<T>(), TotalRows = 0, TotalPages = 1 };
            ICollection<T> list = new List<T>();
            var drIndex = 0;


            try
            {
                SqlParameter[] parametersSql = null;
                if (parameters.Any())
                    parametersSql = (tipoComando == CommandType.StoredProcedure
                                                       ? getParameters(parameters, query)
                                                       : getParameters(parameters));

                using (var cn = new SqlConnection(ConexionString))
                {

                    if (cn.State == ConnectionState.Closed)
                        cn.Open();

                    using (var cm = new SqlCommand(query, cn))
                    {
                        cm.CommandType = tipoComando;
                        if (Timeout >= 0)
                            cm.CommandTimeout = Timeout;

                        if (parameters.Any())
                            cm.Parameters.AddRange(parametersSql);


                        using (var dr = cm.ExecuteReader())
                        {
                            if (dr.HasRows)
                            {

                                var columns = from DataRow r in dr.GetSchemaTable().Rows select r["ColumnName"].ToString();

                                var dt = new DataTable();
                                dt.Load(dr);

                                if (dt.Rows.Count > 0)
                                {
                                    var dr2 = dt.CreateDataReader();
                                    while (dr2.Read())
                                    {
                                        drIndex++;
                                        list.Add(DataReaderMap<T>(dr2, columns, drIndex));

                                    }
                                    result = new Paginado<T> { Data = list, TotalRows = (int)dt.Rows[0][0], TotalPages = Convert.ToInt32(parameters[parameters.Length - 1]) };
                                }

                                dt.Dispose();


                            }
                        }
                    }

                }
            }
            catch (SqlException sq)
            {
                sq.WriteLogExeption();
                throw sq;
            }

            return result;
        }

        public IEnumerable<T> Listar<T>(string query, params object[] parameters)
        {
            return Listar<T>(query, CommandType.StoredProcedure, parameters);
        }
        public IEnumerable<T> Listar<T>(string query, CommandType tipoComando, params object[] parameters)
        {
            var list = new List<T>();
            var drIndex = 0;

            try
            {
                SqlParameter[] parametersSql = null;
                if (parameters.Any())
                    parametersSql = (tipoComando == CommandType.StoredProcedure
                                                       ? getParameters(parameters, query)
                                                       : getParameters(parameters));

                using (var cn = new SqlConnection(ConexionString))
                {

                    if (cn.State == ConnectionState.Closed)
                        cn.Open();

                    using (var cm = new SqlCommand(query, cn))
                    {
                        cm.CommandType = tipoComando;
                        if (Timeout >= 0)
                            cm.CommandTimeout = Timeout;

                        if (parameters.Any())
                            cm.Parameters.AddRange(parametersSql);


                        using (var dr = cm.ExecuteReader())
                        {
                            if (dr.HasRows)
                            {


                                while (dr.Read())
                                {
                                    drIndex++;
                                    if (typeof(T).Equals(typeof(object)))
                                    {
                                        //var columns0 = from DataRow r in dr.GetSchemaTable().Rows select r["ColumnName"].ToString();
                                        var columns = dr.GetSchemaTable().Rows.Cast<DataRow>().Select((r, i) => new KeyValuePair<int, string>(i, r["ColumnName"].ToString()));
                                        list.Add((T)DataReaderMap(dr, columns, drIndex));
                                    }
                                    else
                                    {
                                        var columns = from DataRow r in dr.GetSchemaTable().Rows select r["ColumnName"].ToString();
                                        list.Add(DataReaderMap<T>(dr, columns, drIndex));
                                    }


                                }

                            }
                        }
                    }

                }
            }
            catch (SqlException sq)
            {
                throw;
            }


            return list;
        }
        public ICollection<T> ListarCollection<T>(string query, params object[] parameters)
        {
            return ListarCollection<T>(query, CommandType.StoredProcedure, parameters);
        }
        public ICollection<T> ListarCollection<T>(string query, CommandType tipoComando, params object[] parameters)
        {
            ICollection<T> list = new List<T>();
            var drIndex = 0;

            try
            {
                SqlParameter[] parametersSql = null;
                if (parameters.Any())
                    parametersSql = (tipoComando == CommandType.StoredProcedure
                                                       ? getParameters(parameters, query)
                                                       : getParameters(parameters));

                using (var cn = new SqlConnection(ConexionString))
                {

                    if (cn.State == ConnectionState.Closed)
                        cn.Open();

                    using (var cm = new SqlCommand(query, cn))
                    {
                        cm.CommandType = tipoComando;
                        if (Timeout >= 0)
                            cm.CommandTimeout = Timeout;

                        if (parameters.Any())
                            cm.Parameters.AddRange(parametersSql);


                        using (var dr = cm.ExecuteReader())
                        {
                            if (dr.HasRows)
                            {
                                var columns = from DataRow r in dr.GetSchemaTable().Rows select r["ColumnName"].ToString();
                                while (dr.Read())
                                {
                                    drIndex++;
                                    list.Add(DataReaderMap<T>(dr, columns, drIndex));

                                }

                            }
                        }
                    }

                }
            }
            catch (SqlException sq)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw;
            }


            return list;
        }

        public T[] ListarArray<T>(string query, params object[] parameters)
        {
            return ListarArray<T>(query, CommandType.StoredProcedure, parameters);
        }
        /// <summary>
        /// Devuelve arrays T[] de variables primitivas int,string,double
        /// </summary>
        /// <typeparam name="T">parametro primitivo</typeparam>
        /// <param name="query">Consulta simple que devuelve un solo campo\n Ej:select id from persona where estado=1</param>
        /// <param name="tipoComando"></param>
        /// <param name="parameters"></param>
        /// <returns>T[]- Ej:int[];string[],etc</returns>

        public T[] ListarArray<T>(string query, CommandType tipoComando, params object[] parameters)
        {
            var list = new List<T>();


            try
            {
                SqlParameter[] parametersSql = null;
                if (parameters.Any())
                    parametersSql = (tipoComando == CommandType.StoredProcedure
                                                       ? getParameters(parameters, query)
                                                       : getParameters(parameters));

                using (var cn = new SqlConnection(ConexionString))
                {

                    if (cn.State == ConnectionState.Closed)
                        cn.Open();

                    using (var cm = new SqlCommand(query, cn))
                    {
                        cm.CommandType = tipoComando;
                        if (Timeout >= 0)
                            cm.CommandTimeout = Timeout;

                        if (parameters.Any())
                            cm.Parameters.AddRange(parametersSql);


                        using (var dr = cm.ExecuteReader())
                        {
                            if (dr.HasRows)
                            {
                                while (dr.Read())
                                {
                                    list.Add((T)dr[0]);
                                }


                            }
                        }
                    }

                }
            }
            catch (SqlException sq)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw;
            }


            return list.ToArray();
        }

        public T Dar<T>(string query, params object[] parameters)
        {
            return Dar<T>(query, CommandType.StoredProcedure, parameters);
        }

        public T Dar<T>(string query, CommandType tipoComando, params object[] parameters)
        {
            T result = default(T);
            var drIndex = 1;
            try
            {
                SqlParameter[] parametersSql = null;
                if (parameters.Any())
                    parametersSql = (tipoComando == CommandType.StoredProcedure
                                                       ? getParameters(parameters, query)
                                                       : getParameters(parameters));

                using (var cn = new SqlConnection(ConexionString))
                {
                    if (cn.State == ConnectionState.Closed)
                        cn.Open();

                    using (var cm = new SqlCommand(query, cn))
                    {
                        cm.CommandType = tipoComando;
                        if (Timeout >= 0)
                            cm.CommandTimeout = Timeout;

                        if (parameters.Any())
                            cm.Parameters.AddRange(parametersSql);

                        using (var dr = cm.ExecuteReader())
                        {
                            if (dr.HasRows)
                            {
                                var columns = from DataRow r in dr.GetSchemaTable().Rows select r["ColumnName"].ToString();
                                while (dr.Read())
                                {
                                    drIndex++;
                                    result = DataReaderMap<T>(dr, columns, drIndex);

                                }
                            }
                        }
                    }

                }


            }
            catch (SqlException sq)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw;
            }

            return result;

        }

        public T DarScalar<T>(string query, params object[] parameters)
        {
            return DarScalar<T>(query, CommandType.StoredProcedure, parameters);
        }
        public T DarScalar<T>(string query, CommandType tipoComando, params object[] parameters)
        {
            T data = default(T);
            try
            {
                SqlParameter[] parametersSql = null;
                if (parameters.Any())
                    parametersSql = (tipoComando == CommandType.StoredProcedure
                                                       ? getParameters(parameters, query)
                                                       : getParameters(parameters));

                using (var cn = new SqlConnection(ConexionString))
                {
                    if (cn.State == ConnectionState.Closed)
                        cn.Open();

                    using (var cm = new SqlCommand(query, cn))
                    {
                        cm.CommandType = tipoComando;
                        if (Timeout >= 0)
                            cm.CommandTimeout = Timeout;

                        if (parameters.Any())
                            cm.Parameters.AddRange(parametersSql);

                        var result = cm.ExecuteScalar();
                        if (result != null)
                            data = (T)Convert.ChangeType(result, typeof(T));

                    }
                }
            }
            catch (SqlException sq)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw;
            }

            return data;

        }


        public int ExecuteQuery(string query, params object[] parameters)
        {
            return ExecuteQuery(query, CommandType.StoredProcedure, parameters);
        }
        public int ExecuteQuery(string query, CommandType tipoComando, params object[] parameters)
        {

            try
            {
                SqlParameter[] parametersSql = null;
                if (parameters.Any())
                    parametersSql = (tipoComando == CommandType.StoredProcedure
                                                       ? getParameters(parameters, query)
                                                       : getParameters(parameters));

                using (var cn = new SqlConnection(ConexionString))
                {
                    if (cn.State == ConnectionState.Closed)
                        cn.Open();

                    using (var cm = new SqlCommand(query, cn))
                    {
                        cm.CommandType = tipoComando;
                        if (Timeout >= 0)
                            cm.CommandTimeout = Timeout;

                        if (parameters.Any())
                            cm.Parameters.AddRange(parametersSql);

                        var result = cm.ExecuteNonQuery();
                        return result;
                        //if (result > 0)
                        //    return result.ToString();

                        //return "";
                    }
                }
            }
            catch (SqlException sq)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw;
            }



        }


        public DataTable DarTable(string query, params object[] parameters)
        {
            return DarTable(query, CommandType.StoredProcedure, parameters);
        }
        public DataTable DarTable(string query, CommandType tipoComando, params object[] parameters)
        {
            var data = new DataTable();
            try
            {
                SqlParameter[] parametersSql = null;
                if (parameters.Any())
                    parametersSql = (tipoComando == CommandType.StoredProcedure
                                                       ? getParameters(parameters, query)
                                                       : getParameters(parameters));

                using (var cn = new SqlConnection(ConexionString))
                {
                    if (cn.State == ConnectionState.Closed)
                        cn.Open();

                    using (var cm = new SqlCommand(query, cn))
                    {
                        cm.CommandType = tipoComando;
                        if (Timeout >= 0)
                            cm.CommandTimeout = Timeout;

                        if (parameters.Any())
                            cm.Parameters.AddRange(parametersSql);

                        var ad = new SqlDataAdapter(cm);
                        ad.Fill(data);

                    }
                }
            }
            catch (SqlException sq)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw;
            }

            return data;

        }
        #endregion

        #region PARAMETERS CACHE
        private SqlParameter[] getParameters(object[] parameters)
        {
            var sqlParam = new List<SqlParameter>();

            for (int i = 0; i < parameters.Length; i++)
            {
                if (parameters[i] is string && i < (parameters.Length - 1))
                    sqlParam.Add(new SqlParameter((string)parameters[i], parameters[++i]));
                else if (parameters[i] is SqlParameter)
                    sqlParam.Add((SqlParameter)parameters[i]);
                else throw new ArgumentException("El número o tipo de parametros es Invalido.");
            }
            return sqlParam.ToArray();
        }
        private SqlParameter[] getParameters(object[] parameters, string nameStoredProcedure)
        {
            var sqlParam = new List<SqlParameter>();
            IEnumerable<ParameterEntity> parametersName = null;

            var parametersCached = MemoryCache.Default;
            parametersName = parametersCached[nameStoredProcedure] as IEnumerable<ParameterEntity>;


            if (parametersName == null)
            {
                //Se limpia el nombre del SP si contien . or []
                var nameStoredProcedureString = nameStoredProcedure;
                var tienePunto = nameStoredProcedureString.IndexOf(".");
                if (tienePunto > -1)
                {
                    nameStoredProcedureString = nameStoredProcedureString.Substring(tienePunto + 1, nameStoredProcedureString.Length - (1 + tienePunto));
                }
                nameStoredProcedureString = nameStoredProcedureString.Trim(new char[] { '[', ']' });

                string sqlQuery = string.Format(@"SELECT p.name NAME,TYPE_NAME(p.user_type_id) TYPE,p.max_length LENGTH
                                FROM sys.objects o 
                                INNER JOIN sys.parameters p ON o.object_id=p.object_id
                                WHERE o.type IN ('P','FN')
                                AND o.name='{0}'", nameStoredProcedureString);
                parametersName = Listar<ParameterEntity>(sqlQuery, CommandType.Text);
                var timeParameterCache = ConfigurationManager.AppSettings["timeParameterCache"];
                parametersCached.Add(nameStoredProcedure, parametersName, DateTime.Now.AddMinutes(Convert.ToDouble(timeParameterCache == null ? "30" : timeParameterCache)));

            }


            if (parametersName.Any())
            {
                for (int i = 0; i < parameters.Length; i++)
                {
                    if (parametersName.ElementAt(i).TYPE.ToUpper() == "VARBINARY")
                    {
                        if (parameters[i] != null)
                        {
                            var paramBinary = new SqlParameter(parametersName.ElementAt(i).NAME, SqlDbType.VarBinary);
                            byte[] dataBinary;
                            BinaryFormatter bf = new BinaryFormatter();
                            using (MemoryStream ms = new MemoryStream())
                            {
                                bf.Serialize(ms, parameters[i]);
                                dataBinary = ms.ToArray();
                            }
                            paramBinary.Value = dataBinary;
                            sqlParam.Add(paramBinary);

                        }
                        else
                        {
                            sqlParam.Add(new SqlParameter(parametersName.ElementAt(i).NAME, System.Data.SqlTypes.SqlBinary.Null));
                        }

                    }
                    else
                    {
                        sqlParam.Add(new SqlParameter(parametersName.ElementAt(i).NAME, parameters[i] ?? DBNull.Value));
                    }

                }

            }

            return sqlParam.ToArray();
        }
        public class ParameterEntity
        {
            public string NAME { get; set; }
            public string TYPE { get; set; }
            public int LENGTH { get; set; }
        }
        #endregion

        #region MAPPER
        public T DataReaderMap<T>(IDataReader dr, IEnumerable<string> columns, int drIndex)
        {
            string columnName = "";
            string columnValue = "";
            try
            {
                T objMapped = default(T);
                objMapped = Activator.CreateInstance<T>();

                foreach (var column in columns)
                {
                    columnName = column;
                    PropertyInfo prop = objMapped.GetType().GetProperty(column);
                    if (prop != null && !string.IsNullOrEmpty(prop.Name))
                    {
                        if (!Equals(dr[prop.Name], DBNull.Value))
                        {
                            columnValue = dr[prop.Name].ToString();
                            if (prop.PropertyType.FullName.ToUpper() == "SYSTEM.STRING")
                                prop.SetValue(objMapped, dr[prop.Name].ToString(), null);
                            else
                            {
                                //Solo cuando devuelve Bytes[] ose cualquier tipo de Documento
                                if (prop.PropertyType.IsArray)
                                {
                                    //var elementType = prop.PropertyType.GetElementType().GetGenericArguments()[0];

                                    var dataArray = (byte[])dr[prop.Name];
                                    if (Nullable.GetUnderlyingType(prop.PropertyType.GetElementType()) != null)
                                    {
                                        var dataArrayNull = Array.ConvertAll<byte, byte?>(dataArray, value => value);
                                        prop.SetValue(objMapped, dataArrayNull, null);

                                    }
                                    else
                                    {
                                        prop.SetValue(objMapped, dataArray, null);
                                    }
                                }
                                else
                                {
                                    Type propertyType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                                    prop.SetValue(objMapped, Convert.ChangeType(dr[prop.Name], propertyType), null);
                                }

                            }
                        }
                    }

                }
                return objMapped;
            }
            catch (Exception ex)
            {
                //var exCustom = new Exception(String.Format("Ha ocurrido un error en la columna [{0}] \r\n Con el valor {1} y el nro. de fila {2}\n\r Detalle:{3}", columnName, columnValue, drIndex, ex.InnerException.Message));
                var detalle = ex.InnerException == null ? ex.Message : ex.InnerException.InnerException == null ? ex.InnerException.Message : ex.InnerException.InnerException.Message;
                var exCustom = new Exception(String.Format("Ha ocurrido un error en la columna [{0}] \r\n Con el valor {1} y el nro. de fila {2}\n\r Detalle:{3}", columnName, columnValue, drIndex, detalle));
                throw exCustom;
            }
        }
        public object DataReaderMap(IDataReader dr, IEnumerable<KeyValuePair<int, string>> columns, int drIndex)
        {
            string columnName = "";
            string columnValue = "";
            try
            {
                dynamic objMapped = new ExpandoObject();
                var expandoDict = objMapped as IDictionary<string, object>;

                //objMapped = new Dictionary<string, object>();

                foreach (var column in columns)
                {
                    columnName = column.Value;
                    /***********************************************************/

                    var fieldType = dr.GetFieldType(column.Key);
                    if (fieldType.FullName.ToUpper() == "SYSTEM.STRING")
                        expandoDict.Add(columnName, (!Equals(dr[columnName], DBNull.Value) ? dr[columnName].ToString() : null)); //objMapped[columnName]=(!Equals(dr[columnName], DBNull.Value)?dr[columnName].ToString():null);
                    else
                    {
                        //Solo cuando devuelve Bytes[] ose cualquier tipo de Documento
                        if (fieldType.IsArray)
                        {

                            var dataArray = (!Equals(dr[columnName], DBNull.Value) ? (byte[])dr[columnName] : null);//(byte[])dr[prop.Name];
                            if (Nullable.GetUnderlyingType(fieldType.GetElementType()) != null)
                            {
                                var dataArrayNull = Array.ConvertAll<byte, byte?>(dataArray, value => value);
                                
                                expandoDict.Add(columnName, (!Equals(dr[columnName], DBNull.Value) ? (byte?[])dr[columnName] : null));//objMapped[columnName] = (!Equals(dr[columnName], DBNull.Value) ? (byte?[])dr[columnName] : null);
                            }
                            else
                            {
                                expandoDict.Add(columnName, (!Equals(dr[columnName], DBNull.Value) ? (byte[])dr[columnName] : null));
                                //objMapped[columnName] = (!Equals(dr[columnName], DBNull.Value) ? (byte[])dr[columnName] : null);
                            }
                        }
                        else
                        {
                            Type propertyType = Nullable.GetUnderlyingType(fieldType) ?? fieldType;
                            
                            //objMapped[columnName] = (!Equals(dr[columnName], DBNull.Value) ? Convert.ChangeType(dr[columnName], propertyType) : null);
                            expandoDict.Add(columnName, (!Equals(dr[columnName], DBNull.Value) ? Convert.ChangeType(dr[columnName], propertyType) : null));
                        }

                    }



                    /***********************************************************/

                }
                return objMapped;
            }
            catch (Exception ex)
            {
                //var exCustom = new Exception(String.Format("Ha ocurrido un error en la columna [{0}] \r\n Con el valor {1} y el nro. de fila {2}\n\r Detalle:{3}", columnName, columnValue, drIndex, ex.InnerException.Message));
                var detalle = ex.InnerException == null ? ex.Message : ex.InnerException.InnerException == null ? ex.InnerException.Message : ex.InnerException.InnerException.Message;
                var exCustom = new Exception(String.Format("Ha ocurrido un error en la columna [{0}] \r\n Con el valor {1} y el nro. de fila {2}\n\r Detalle:{3}", columnName, columnValue, drIndex, detalle));
                throw exCustom;
            }
        }
        public T DataReaderMap<T>(IDataReader dr)
        {


            try
            {
                var columns = from DataRow r in dr.GetSchemaTable().Rows select r["ColumnName"].ToString();
                T objMapped = default(T);
                objMapped = Activator.CreateInstance<T>();

                foreach (var column in columns)
                {
                    PropertyInfo prop = objMapped.GetType().GetProperty(column);
                    if (prop != null && !string.IsNullOrEmpty(prop.Name))
                    {
                        if (!Equals(dr[prop.Name], DBNull.Value))
                        {
                            Type propertyType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                            prop.SetValue(objMapped, Convert.ChangeType(dr[prop.Name], propertyType), null);
                        }
                    }

                }
                return objMapped;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        #endregion
    }
    
}
