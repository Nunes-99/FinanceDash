namespace FinanceDash.Core.Interfaces.Database;

public interface IUnitOfWork : IDisposable
{
    Task SaveChangesAsync();
}
