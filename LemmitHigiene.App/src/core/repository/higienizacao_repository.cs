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

    public int registrar_lote(string nomeArquivo, int qtdLinhas)
    {
        var resultado = _connection.QuerySingle<int>(@"
            EXEC dbo.sp_higienizacao_criar_lote_automacao
                @id_layout            = @id_layout,
                @nome_arquivo         = @nome_arquivo,
                @qtd_linhas           = @qtd_linhas,
                @usuario_importacao   = @usuario_importacao
        ", new
        {
            id_layout           = 5,
            nome_arquivo        = nomeArquivo,
            qtd_linhas          = qtdLinhas,
            usuario_importacao  = "AUTOMACAO_LEMIT_SFTP"
        });

        Console.WriteLine($"Lote registrado — id_lote: {resultado} | arquivo: {nomeArquivo} | linhas: {qtdLinhas}");
        return resultado;
    }

    public void inserir_stg(List<higienizacao_stg> itens)
    {
        _connection.Execute(@"
            INSERT INTO PLANEJAMENTO.dbo.tb_higienizacao_stg
                (id_lote, nr_linha, col_001, col_002, col_003)
            VALUES
                (@id_lote, @nr_linha, @col_001, @col_002, @col_003)
        ", itens);

        Console.WriteLine($"Staging preenchida — {itens.Count} linhas inseridas.");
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
