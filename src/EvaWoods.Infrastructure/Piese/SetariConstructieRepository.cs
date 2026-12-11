using EvaWoods.Domain.Piese;
using EvaWoods.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EvaWoods.Infrastructure.Piese;

public class SetariConstructieRepository : ISetariConstructieRepository
{
    private readonly ApplicationDbContext _context;

    public SetariConstructieRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<SetariConstructie?> ObtineAsync(CancellationToken ct = default)
    {
        return await _context.SetariConstructie.FirstOrDefaultAsync(ct);
    }

    public async Task AdaugaAsync(SetariConstructie setari, CancellationToken ct = default)
    {
        await _context.SetariConstructie.AddAsync(setari, ct);
    }
}
