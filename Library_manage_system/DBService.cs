using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace utils.Service
{
    class DBService
    {
        // 从配置文件取得的SQL Server连接字符串。
        private string ConStr;
        // 保存共用的数据库操作对象。
        private static DBService _m_instance = null;

        // 沿用指导书的单例写法，项目共用一个DBService对象。
        public static DBService getInstance(string dbStr)
        {
            if (_m_instance == null)
            {
                _m_instance = new DBService(dbStr);
            }

            return _m_instance;
        }

        // 根据配置项名称，从App.config读取实际的数据库连接字符串。
        private DBService(string dbStr)
        {
            ConStr = ConfigurationManager
                .ConnectionStrings[dbStr].ConnectionString;
        }

        // 执行SELECT查询，返回可包含多张结果表的DataSet。
        public DataSet GetDataSetBySql(
            string sql, SqlParameter[] para = null)
        {
            using (SqlConnection sqlcon = new SqlConnection(ConStr))
            {
                using (SqlDataAdapter sqlda =
                    new SqlDataAdapter(sql, sqlcon))
                {
                    if (para != null)
                    {
                        sqlda.SelectCommand.Parameters.AddRange(para);
                    }

                    DataSet ds = new DataSet();
                    // 执行查询并把结果填入内存中的DataSet，供调用方读取。
                    sqlda.Fill(ds);

                    return ds;
                }
            }
        }

        // 执行SELECT查询，返回第一张结果表，没有结果表时返回空DataTable。
        public DataTable GetDataTableBySql(
            string sql, SqlParameter[] para = null)
        {
            using (SqlConnection sqlcon = new SqlConnection(ConStr))
            {
                using (SqlDataAdapter sqlda =
                    new SqlDataAdapter(sql, sqlcon))
                {
                    if (para != null)
                    {
                        sqlda.SelectCommand.Parameters.AddRange(para);
                    }

                    DataSet ds = new DataSet();
                    // 执行查询并把结果填入内存中的DataSet，供调用方读取。
                    sqlda.Fill(ds);

                    if (ds.Tables.Count > 0)
                    {
                        return ds.Tables[0];
                    }
                    else
                    {
                        return new DataTable();
                    }
                }
            }
        }

        // 执行新增、修改或删除SQL，返回受影响的行数。
        public int ExecuteSql(
            string sql, SqlParameter[] para = null)
        {
            int effectCount = 0;

            using (SqlConnection sqlcon = new SqlConnection(ConStr))
            {
                try
                {
                    sqlcon.Open();

                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandTimeout = 300;

                        if (para != null)
                        {
                            // 把参数值交给SQL命令，避免将读者输入直接拼入SQL语句。
                            cmd.Parameters.AddRange(para);
                        }

                        cmd.CommandText = sql;
                        cmd.CommandType = CommandType.Text;
                        cmd.Connection = sqlcon;

                        // 执行写入命令并取得受影响行数，调用方用它判断是否写入成功。
                        effectCount = cmd.ExecuteNonQuery();
                    }

                    sqlcon.Close();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(ex.Message);
                    // 保留指导书的异常返回方式：写入出错时返回初始值0。
                    return effectCount;
                }
            }

            return effectCount;
        }
    }
}
