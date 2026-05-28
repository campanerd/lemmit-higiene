namespace LemmitHigiene.App.automation.send_files_for_enrichment;

using LemmitHigiene.App.automation.send_files_for_enrichment.actions;
using LemmitHigiene.App.core.model;
using LemmitHigiene.App.core.repository;
using LemmitHigiene.App.infra.db;

public class send_files_for_enrichment_automation
{
    public void executar()
    {
        var localPath  = Environment.GetEnvironmentVariable("SFTP_LOCAL_PATH")  ?? throw new Exception("SFTP_LOCAL_PATH não definido no .env");
        var remotePath = Environment.GetEnvironmentVariable("SFTP_REMOTE_PATH") ?? throw new Exception("SFTP_REMOTE_PATH não definido no .env");

        var dataHora    = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var nomeArquivo = $"higienizacao_telefone_plus_{dataHora}.csv";
        var csvLocal    = Path.Combine(localPath, nomeArquivo);
        var csvRemoto   = $"{remotePath}/{nomeArquivo}";

        // 1. Busca os dados no banco
        using var connection = db_connection.criar();
        var registros = new higienizacao_repository(connection).get_saida_telefone_plus();

        // 2. Gera o CSV
        new csv_action().gerar(registros, csvLocal);

        // 3. Envia para o SFTP
        var sftp = new sftp_action();
        sftp.enviar_arquivo(csvLocal, csvRemoto);

        // 4. Aguarda e baixa o retorno
        var retornoCaminho = Environment.GetEnvironmentVariable("SFTP_RETURN_PATH") ?? throw new Exception("SFTP_RETURN_PATH não definido no .env");
        sftp.aguardar_e_baixar_retorno(retornoCaminho, localPath, nomeArquivo);

        // 5. Lê o arquivo de retorno (CPF;DDD;Telefone;TipoTelefone;Ranking;Score)
        var nomeRetorno  = $"retorno_{nomeArquivo}";
        var arquivoLocal = Path.Combine(localPath, nomeRetorno);
        var linhas       = File.ReadAllLines(arquivoLocal)
                               .Skip(1)
                               .Where(l => !string.IsNullOrWhiteSpace(l))
                               .ToList();

        // 6. Registra o lote e obtém o id_lote
        var idLote = new higienizacao_repository(connection).registrar_lote(nomeRetorno, linhas.Count);

        // 7. Monta e insere os itens na staging via EF Core
        // col[0]=CPF, col[1]=DDD, col[2]=Telefone, col[3]=TipoTelefone, col[4]=Ranking, col[5]=Score
        var props = Enumerable.Range(1, 100)
            .Select(i => typeof(TbHigienizacaoStg).GetProperty($"Col{i:D3}"))
            .ToArray();

        var itens = linhas.Select((linha, index) =>
        {
            var col  = linha.Split(';').Select(c => c.Trim('"')).ToArray();
            var item = new TbHigienizacaoStg { IdLote = idLote, NrLinha = index + 1 };

            for (var i = 0; i < props.Length; i++)
                props[i]?.SetValue(item, col.ElementAtOrDefault(i));

            return item;
        }).ToList();

        using var ctx = AppDbContext.criar();
        new higienizacao_stg_repository(ctx).inserir_lote(itens);
    }
}
