namespace EvaWoods.Domain.Piese;

public interface ICorpProiectRepository
{
    Task AdaugaAsync(CorpProiect corp, CancellationToken ct = default);
    Task<IReadOnlyList<CorpProiect>> ObtineDupaProiectAsync(Guid proiectId, CancellationToken ct = default);
    Task<CorpProiect?> ObtineDupaIdAsync(Guid id, CancellationToken ct = default);
    Task StergeAsync(CorpProiect corp, CancellationToken ct = default);
}
