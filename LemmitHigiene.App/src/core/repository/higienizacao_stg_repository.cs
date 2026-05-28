using LemmitHigiene.App.core.model;
using LemmitHigiene.App.infra.db;

namespace LemmitHigiene.App.core.repository;

public class higienizacao_stg_repository : base_repository<TbHigienizacaoStg>
{
    public higienizacao_stg_repository(AppDbContext ctx) : base(ctx) { }

    public List<TbHigienizacaoStg> get_por_lote(long idLote) =>
        query().Where(x => x.IdLote == idLote).ToList();
}
