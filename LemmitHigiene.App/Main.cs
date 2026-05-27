namespace LemmitHigiene.App;

using Dapper;
using DotNetEnv;
using LemmitHigiene.App.infra.db;

public class Main
{
    public static void Run()
    {
        Env.Load();

        // Teste de conexão com o banco
        using var connection = db_connection.criar();
        var versao = connection.QuerySingle<string>("SELECT @@VERSION");
        Console.WriteLine("Conectado ao banco!");
        Console.WriteLine(versao);
    }
}
