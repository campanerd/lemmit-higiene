using LemmitHigiene.App.core.model;

namespace LemmitHigiene.App.automation.send_files_for_enrichment.actions;

using System.Text;
using Console = System.Console;

public class csv_action
{
    public void gerar(List<higienizacao_saida> registros, string caminho)
    {
        // Cria a pasta se não existir
        var pasta = Path.GetDirectoryName(caminho);
        if (pasta != null) Directory.CreateDirectory(pasta);

        using var writer = new StreamWriter(caminho, false, Encoding.UTF8);

        // Cabeçalho
        writer.WriteLine("cpf;ddd;telefone");

        // Dados — aspas preservam os zeros à esquerda no Excel
        foreach (var registro in registros)
            writer.WriteLine($"\"{registro.cpf}\";\"{registro.ddd}\";\"{registro.telefone}\"");

        Console.WriteLine($"CSV gerado em: {caminho}");
        Console.WriteLine($"Total de registros: {registros.Count}");
    }
}
