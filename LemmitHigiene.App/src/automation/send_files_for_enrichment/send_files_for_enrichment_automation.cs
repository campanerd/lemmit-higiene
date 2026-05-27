namespace LemmitHigiene.App.automation.send_files_for_enrichment;

using LemmitHigiene.App.automation.send_files_for_enrichment.actions;

public class send_files_for_enrichment_automation
{
    public void executar()
    {
        var sftp = new sftp_action();
        sftp.listar_arquivos();
    }
}
