using GymManagement.Entities;
using System.Linq.Expressions;

namespace GymManagement.Ropositories.Interfaces
{
    public interface IMemberShipRopository
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default);
    }
}
