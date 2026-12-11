using EvaWoods.Domain.Produse;
using EvaWoods.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EvaWoods.Infrastructure.Produse;

public class CategorieCatalogRepository : ICategorieCatalogRepository
{
    private readonly ApplicationDbContext _context;

    public CategorieCatalogRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<CategorieCatalog>> ObtineToateAsync(CancellationToken ct = default) =>
        await _context.CategoriiCatalog.OrderBy(c => c.Ordine).ThenBy(c => c.Nume).ToListAsync(ct);

    public async Task<CategorieCatalog?> ObtineDupaIdAsync(Guid id, CancellationToken ct = default) =>
        await _context.CategoriiCatalog.FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task AdaugaAsync(CategorieCatalog categorie, CancellationToken ct = default) =>
        await _context.CategoriiCatalog.AddAsync(categorie, ct);

    public Task StergeAsync(CategorieCatalog categorie, CancellationToken ct = default)
    {
        _context.CategoriiCatalog.Remove(categorie);
        return Task.CompletedTask;
    }
}
