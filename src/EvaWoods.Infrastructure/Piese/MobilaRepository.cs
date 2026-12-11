using EvaWoods.Domain.Piese;
using EvaWoods.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EvaWoods.Infrastructure.Piese;

public class MobilaRepository : IMobilaRepository
{
    private readonly ApplicationDbContext _context;

    public MobilaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AdaugaAsync(Mobila mobila, CancellationToken ct = default)
    {
        await _context.Mobile.AddAsync(mobila, ct);
    }

    public async Task<IReadOnlyList<Mobila>> ObtineDupaProiectAsync(Guid proiectId, CancellationToken ct = default)
    {
        return await _context.Mobile
            .Where(m => m.ProiectId == proiectId)
            .OrderBy(m => m.Ordine)
            .ThenBy(m => m.DataCreare)
            .ToListAsync(ct);
    }

    public async Task<Mobila?> ObtineDupaIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Mobile.FirstOrDefaultAsync(m => m.Id == id, ct);
    }

    public Task StergeAsync(Mobila mobila, CancellationToken ct = default)
    {
        _context.Mobile.Remove(mobila);
        return Task.CompletedTask;
    }
}
