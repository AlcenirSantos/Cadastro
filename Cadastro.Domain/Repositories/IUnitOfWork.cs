

namespace Cadastro.Domain.Repositories
{
    public interface IUnitOfWork
    {
        Task BeginTransictonAsync();
        Task CommitAsync();
        Task RollbackAsync();
        Task SaveChangesAsync();
    }
}
