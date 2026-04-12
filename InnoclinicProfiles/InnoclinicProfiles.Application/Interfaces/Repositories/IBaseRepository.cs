using InnoclinicProfiles.Domain.Common;

namespace InnoclinicProfiles.Application.Interfaces.Repositories;

public interface IBaseRepository<T> where T : BaseEntity
{
    Task SaveAsync(CancellationToken cancellationToken = default);
}
