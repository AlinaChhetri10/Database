using System;
using System.Configuration;
using System.Data;
using System.Data.OracleClient;

public static class OracleDb
{
    private static string ConnectionString
    {
        get { return ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString; }
    }

    public static DataTable GetDataTable(string sql, params OracleParameter[] parameters)
    {
        using (var connection = new OracleConnection(ConnectionString))
        using (var command = new OracleCommand(sql, connection))
        using (var adapter = new OracleDataAdapter(command))
        {
            if (parameters != null)
            {
                command.Parameters.AddRange(parameters);
            }

            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }
    }

    public static int Execute(string sql, params OracleParameter[] parameters)
    {
        using (var connection = new OracleConnection(ConnectionString))
        using (var command = new OracleCommand(sql, connection))
        {
            if (parameters != null)
            {
                command.Parameters.AddRange(parameters);
            }

            connection.Open();
            return command.ExecuteNonQuery();
        }
    }

    public static void ExecuteInTransaction(Action<OracleConnection, OracleTransaction> work)
    {
        using (var connection = new OracleConnection(ConnectionString))
        {
            connection.Open();

            using (var transaction = connection.BeginTransaction())
            {
                try
                {
                    work(connection, transaction);
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }

    public static OracleParameter Param(string name, object value)
    {
        return new OracleParameter(name, value ?? DBNull.Value);
    }
}
