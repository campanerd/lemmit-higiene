namespace LemmitHigiene.App;

using DotNetEnv;
using LemmitHigiene.App.automation.send_files_for_enrichment;

public class Main
{
    public static void Run()
    {
        Env.TraversePath().Load();

        new send_files_for_enrichment_automation().executar();
    }
}
