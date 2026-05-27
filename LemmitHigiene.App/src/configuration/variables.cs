namespace LemmitHigiene.App.configuration;

public class Variables
{
    // SFTP
    public string SftpHost     => Environment.GetEnvironmentVariable("SFTP_HOST")     ?? throw new Exception("SFTP_HOST não definido no .env");
    public int    SftpPort     => int.Parse(Environment.GetEnvironmentVariable("SFTP_PORT") ?? "22");
    public string SftpUser     => Environment.GetEnvironmentVariable("SFTP_USER")     ?? throw new Exception("SFTP_USER não definido no .env");
    public string SftpPassword => Environment.GetEnvironmentVariable("SFTP_PASSWORD") ?? throw new Exception("SFTP_PASSWORD não definido no .env");

    // Banco de dados
    public string DbServer   => Environment.GetEnvironmentVariable("DB_SERVER")   ?? throw new Exception("DB_SERVER não definido no .env");
    public string DbDatabase => Environment.GetEnvironmentVariable("DB_DATABASE") ?? throw new Exception("DB_DATABASE não definido no .env");
    public string DbUsername => Environment.GetEnvironmentVariable("DB_USERNAME") ?? throw new Exception("DB_USERNAME não definido no .env");
    public string DbPassword => Environment.GetEnvironmentVariable("DB_PASSWORD") ?? throw new Exception("DB_PASSWORD não definido no .env");

    public string ConnectionString =>
        $"Server={DbServer};Database={DbDatabase};User Id={DbUsername};Password={DbPassword};TrustServerCertificate=True;";
}
