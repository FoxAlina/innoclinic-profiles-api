using InnoclinicProfiles.Application.Interfaces;
using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InnoclinicProfiles.Persistence.Respositories;

public class OfficeRepository : BaseRepository<Office>, IOfficeRepository
{
    public OfficeRepository(IApiDbContext dbContext) : base(dbContext) { }

    public override async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Office? office = await _dbContext.Offices.FirstOrDefaultAsync(u => u.Id == id, cancellationToken: cancellationToken);

        if (office != null)
            _dbContext.Offices.Remove(office);
    }

    public override async Task<IEnumerable<Office>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Offices.ToListAsync(cancellationToken: cancellationToken);
    }

    public override async Task<Office?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Offices.FirstOrDefaultAsync(o => o.Id == id, cancellationToken: cancellationToken);
    }

    public async Task<Office?> GetByAddressAsync(string address, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Offices.FirstOrDefaultAsync(o => o.Address == address, cancellationToken: cancellationToken);
    }

    public override void Insert(Office office)
    {
        _dbContext.Offices.Add(office);
    }

    public override void Update(Office office)
    {
        _dbContext.Offices.Entry(office).State = EntityState.Modified;
    }

    public async override Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Offices.AnyAsync(d => d.Id == id, cancellationToken);
    }

}
