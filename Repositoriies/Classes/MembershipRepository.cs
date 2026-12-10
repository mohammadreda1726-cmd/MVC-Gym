using Microsoft.EntityFrameworkCore;
using MVC___Session_1.Context;
using MVC___Session_1.Entities;
using System.Linq.Expressions;

namespace MVC___Session_1.Repositoriies.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private GymDbContext dbContext;

        public MembershipRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> expression, CancellationToken ct = default)
        {
            return await dbContext.Memberships.AnyAsync(expression, ct);
        }
    }
}
