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

        // 5. Lê o arquivo de retorno
        var nomeRetorno  = $"retorno_{nomeArquivo}";
        var arquivoLocal = Path.Combine(localPath, nomeRetorno);
        var linhas       = File.ReadAllLines(arquivoLocal)
                               .Skip(1) // ignora cabeçalho
                               .Where(l => !string.IsNullOrWhiteSpace(l))
                               .ToList();

        var repository = new higienizacao_repository(connection);

        // 6. Registra o lote e obtém o id_lote
        var idLote = repository.registrar_lote(nomeRetorno, linhas.Count);

        // 7. Monta e insere os itens na staging
        var itens = linhas.Select((linha, index) =>
        {
            var colunas = linha.Split(';').Select(c => c.Trim('"')).ToArray();
            return new higienizacao_stg
            {
                id_lote  = idLote,
                nr_linha = index + 1,
                col_001  = colunas.Length > 0 ? colunas[0] : null,
                col_002  = colunas.Length > 1 ? colunas[1] : null,
                col_003  = colunas.Length > 2 ? colunas[2] : null
            };
        }).ToList();

        repository.inserir_stg(itens);
    }
}
