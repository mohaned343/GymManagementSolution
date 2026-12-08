using GymManagement.Contexts;
using GymManagement.Entities;
using GymManagement.Ropositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagement.Ropositories.Classes
{
    public class MemberShipRopositroy : IMemberShipRopository
    {
        private readonly GymDbContext _dbContext;

        public MemberShipRopositroy(GymDbContext dbContext) 
        {
            _dbContext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default)
        {
           return await  _dbContext.MemberShips.AnyAsync (predicate, ct);
        }
    }
}
