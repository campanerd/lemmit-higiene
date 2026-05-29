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

    public void gerar(IList<IDictionary<string, object>> registros, string caminho)
    {
        if (registros.Count == 0)
        {
            Console.WriteLine("Nenhum registro para exportar.");
            return;
        }

        var pasta = Path.GetDirectoryName(caminho);
        if (pasta != null) Directory.CreateDirectory(pasta);

        using var writer = new StreamWriter(caminho, false, Encoding.UTF8);

        // Mapeamento de renomeação de colunas
        var renomear = new Dictionary<string, string>
        {
            { "Código do Credor Telefone", "Código do Credor" }
        };

        // Cabeçalho dinâmico baseado nas colunas da view
        var colunas  = registros[0].Keys.ToList();
        var cabecalho = colunas.Select(col => renomear.TryGetValue(col, out var novoNome) ? novoNome : col);
        writer.WriteLine(string.Join(";", cabecalho));

        // Dados
        foreach (var registro in registros)
        {
            var valores = colunas.Select(col =>
            {
                var val = registro[col]?.ToString() ?? string.Empty;
                return $"\"{val}\"";
            });
            writer.WriteLine(string.Join(";", valores));
        }

        Console.WriteLine($"CSV gerado em: {caminho}");
        Console.WriteLine($"Total de registros: {registros.Count}");
    }
}
