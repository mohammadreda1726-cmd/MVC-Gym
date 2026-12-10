using MVC___Session_1.Entities;
using System.Linq.Expressions;

namespace MVC___Session_1.Repositoriies
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership , bool >> expression , CancellationToken ct = default);
    }
}
