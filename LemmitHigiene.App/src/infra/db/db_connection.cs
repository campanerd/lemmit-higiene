namespace LemmitHigiene.App.infra.db;

using Microsoft.Data.SqlClient;
using LemmitHigiene.App.configuration;

public class db_connection
{
    public static SqlConnection criar()
    {
        var variables = new Variables();
        return new SqlConnection(variables.ConnectionString);
    }
}
