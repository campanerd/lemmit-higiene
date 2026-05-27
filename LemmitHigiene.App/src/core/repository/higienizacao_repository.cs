namespace LemmitHigiene.App.core.repository;

using Dapper;
using Microsoft.Data.SqlClient;
using LemmitHigiene.App.core.model;

public class higienizacao_repository
{
    private readonly SqlConnection _connection;

    public higienizacao_repository(SqlConnection connection)
    {
        _connection = connection;
    }

    public List<higienizacao_saida> get_saida_telefone_plus()
    {
        return _connection.Query<higienizacao_saida>(@"
            SELECT
                cpf,
                telefone
            FROM dbo.vw_higienizacao_saida_telefone_plus
        ").ToList();
    }
}
