namespace EvaWoods.Domain.Piese;

public interface ISetariConstructieRepository
{
    Task<SetariConstructie?> ObtineAsync(CancellationToken ct = default);
    Task AdaugaAsync(SetariConstructie setari, CancellationToken ct = default);
}
