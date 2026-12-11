namespace EvaWoods.Domain.Piese;

public interface IMobilaRepository
{
    Task AdaugaAsync(Mobila mobila, CancellationToken ct = default);
    Task<IReadOnlyList<Mobila>> ObtineDupaProiectAsync(Guid proiectId, CancellationToken ct = default);
    Task<Mobila?> ObtineDupaIdAsync(Guid id, CancellationToken ct = default);
    Task StergeAsync(Mobila mobila, CancellationToken ct = default);
}
