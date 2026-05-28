using LemmitHigiene.App.core.model;

namespace LemmitHigiene.App.core.repository;

using Dapper;
using Microsoft.Data.SqlClient;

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
                LEFT(RTRIM(LTRIM(telefone)), 2) AS ddd,
                SUBSTRING(RTRIM(LTRIM(telefone)), 3, LEN(RTRIM(LTRIM(telefone)))) AS telefone
            FROM dbo.vw_higienizacao_saida_telefone_plus
            ORDER BY data_entrada
        ").ToList();
    }
}
