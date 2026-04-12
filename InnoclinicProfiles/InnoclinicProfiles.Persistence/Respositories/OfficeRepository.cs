using InnoclinicProfiles.Application.Interfaces;
using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InnoclinicProfiles.Persistence.Respositories;

public class OfficeRepository : BaseRepository<Office>, IOfficeRepository
{
    public OfficeRepository(IApiDbContext dbContext) : base(dbContext) { }

    public async Task DeleteAsync(Guid id)
    {
        Office? office = await _dbContext.Offices.FirstOrDefaultAsync(u => u.Id == id);

        if (office != null)
            _dbContext.Offices.Remove(office);
    }

    public async Task<IEnumerable<Office>> GetAllAsync()
    {
        return await _dbContext.Offices.ToListAsync();
    }

    public async Task<Office?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Offices.FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<Office?> GetByAddressAsync(string address, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Offices.FirstOrDefaultAsync(o => o.Address == address);
    }

    public void Insert(Office office)
    {
        _dbContext.Offices.Add(office);
    }

    public void Update(Office office)
    {
        _dbContext.Offices.Entry(office).State = EntityState.Modified;
    }
}
