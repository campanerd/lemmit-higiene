namespace LemmitHigiene.App.core.repository;

using Dapper;
using LemmitHigiene.App.core.model;
using Microsoft.Data.SqlClient;

public class HigienizacaoRepository
{
    private readonly SqlConnection _connection;

    public HigienizacaoRepository(SqlConnection connection)
    {
        _connection = connection;
    }

    public void marcar_enviada()
    {
        var lote = $"telefone-plus_{DateTime.Now:yyyyMMdd}";
        _connection.Execute(@"
            EXEC dbo.sp_marcar_higienizacao_telefone_plus_enviada
                @lote_higienizacao = @lote
        ", new { lote });

        Console.WriteLine($"Higienização marcada como enviada — lote: {lote}");
    }

    public long registrar_lote(string nomeArquivo, int qtdLinhas)
    {
        var resultado = _connection.QuerySingle<long>(@"
            EXEC dbo.sp_higienizacao_criar_lote_automacao
                @id_layout            = @id_layout,
                @nome_arquivo         = @nome_arquivo,
                @qtd_linhas           = @qtd_linhas,
                @usuario_importacao   = @usuario_importacao
        ", new
        {
            id_layout           = 2,
            nome_arquivo        = nomeArquivo,
            qtd_linhas          = qtdLinhas,
            usuario_importacao  = "AUTOMACAO_LEMIT_SFTP"
        });

        Console.WriteLine($"Lote registrado — id_lote: {resultado} | arquivo: {nomeArquivo} | linhas: {qtdLinhas}");
        return resultado;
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
    
    public List<IDictionary<string, object>> get_telefone_para_crm()
    {
        return _connection.Query("SELECT * FROM dbo.vw_higienizacao_telefone_para_crm")
            .Select(row => (IDictionary<string, object>)row)
            .ToList();
    }

    public void processar_retorno(long idLote)
    {
        _connection.Execute(@"
            EXEC dbo.sp_higienizacao_processar_retorno_automacao
                @id_lote                    = @id_lote,
                @canal                      = @canal,
                @tipo_entrada               = @tipo_entrada,
                @data_enviado_higienizacao  = @data_enviado_higienizacao
        ", new
        {
            id_lote                   = idLote,
            canal                     = "DISCADOR",
            tipo_entrada              = "AUTOMATICA",
            data_enviado_higienizacao = DateTime.Now.ToString("yyyy-MM-dd")
        });

        Console.WriteLine($"Retorno processado — id_lote: {idLote}");
    }
}
