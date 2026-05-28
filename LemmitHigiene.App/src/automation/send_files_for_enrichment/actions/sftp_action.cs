namespace LemmitHigiene.App.automation.send_files_for_enrichment.actions;

using Renci.SshNet;

public class sftp_action
{
    private readonly string _host;
    private readonly int    _port;
    private readonly string _user;
    private readonly string _password;

    public sftp_action()
    {
        _host     = Environment.GetEnvironmentVariable("SFTP_HOST")     ?? throw new Exception("SFTP_HOST não definido no .env");
        _port     = int.Parse(Environment.GetEnvironmentVariable("SFTP_PORT") ?? "22");
        _user     = Environment.GetEnvironmentVariable("SFTP_USER")     ?? throw new Exception("SFTP_USER não definido no .env");
        _password = Environment.GetEnvironmentVariable("SFTP_PASSWORD") ?? throw new Exception("SFTP_PASSWORD não definido no .env");
    }

    public void enviar_arquivo(string caminhoLocal, string caminhoRemoto)
    {
        using var client = new SftpClient(_host, _port, _user, _password);
        client.Connect();
        Console.WriteLine("Conectado ao SFTP!");

        using var arquivo = File.OpenRead(caminhoLocal);
        client.UploadFile(arquivo, caminhoRemoto, true);

        Console.WriteLine($"Arquivo enviado para: {caminhoRemoto}");
        client.Disconnect();
    }

    public void listar_arquivos(string caminho)
    {
        using var client = new SftpClient(_host, _port, _user, _password);
        client.Connect();

        var arquivos = client.ListDirectory(caminho);
        foreach (var arquivo in arquivos)
        {
            if (arquivo.Name == "." || arquivo.Name == "..") continue;
            Console.WriteLine(arquivo.Name);
        }

        client.Disconnect();
    }
}
