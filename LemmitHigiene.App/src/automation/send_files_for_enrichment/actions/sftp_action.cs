namespace LemmitHigiene.App.automation.send_files_for_enrichment.actions;

using Renci.SshNet;

public class sftp_action
{
    public void listar_arquivos()
    {
        var host     = Environment.GetEnvironmentVariable("SFTP_HOST")     ?? throw new Exception("SFTP_HOST não definido no .env");
        var port     = int.Parse(Environment.GetEnvironmentVariable("SFTP_PORT") ?? "22");
        var user     = Environment.GetEnvironmentVariable("SFTP_USER")     ?? throw new Exception("SFTP_USER não definido no .env");
        var password = Environment.GetEnvironmentVariable("SFTP_PASSWORD") ?? throw new Exception("SFTP_PASSWORD não definido no .env");

        // Conectar
        using var client = new SftpClient(host, port, user, password);
        client.Connect();
        Console.WriteLine("Conectado ao SFTP!");

        // Listar arquivos
        var arquivos = client.ListDirectory("/ICR/telefone-plus/Envio");
        foreach (var arquivo in arquivos)
        {
            if (arquivo.Name == "." || arquivo.Name == "..") continue;
            Console.WriteLine(arquivo.Name);
        }

        client.Disconnect();
        Console.WriteLine("Desconectado.");
    }
}
