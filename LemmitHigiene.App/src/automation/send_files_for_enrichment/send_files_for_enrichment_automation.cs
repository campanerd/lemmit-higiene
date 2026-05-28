namespace LemmitHigiene.App.automation.send_files_for_enrichment;

using LemmitHigiene.App.automation.send_files_for_enrichment.actions;
using LemmitHigiene.App.core.repository;
using LemmitHigiene.App.infra.db;

public class send_files_for_enrichment_automation
{
    public void executar()
    {
        var localPath  = Environment.GetEnvironmentVariable("SFTP_LOCAL_PATH")  ?? throw new Exception("SFTP_LOCAL_PATH não definido no .env");
        var remotePath = Environment.GetEnvironmentVariable("SFTP_REMOTE_PATH") ?? throw new Exception("SFTP_REMOTE_PATH não definido no .env");

        var nomeArquivo = "higienizacao_telefone_plus.csv";
        var csvLocal    = Path.Combine(localPath, nomeArquivo);
        var csvRemoto   = $"{remotePath}/{nomeArquivo}";

        // 1. Busca os dados no banco
        using var connection = db_connection.criar();
        var registros = new higienizacao_repository(connection).get_saida_telefone_plus();

        // 2. Gera o CSV
        new csv_action().gerar(registros, csvLocal);

        // 3. Envia para o SFTP
        new sftp_action().enviar_arquivo(csvLocal, csvRemoto);
    }
}
