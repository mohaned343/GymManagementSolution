using GymManagement.Contexts;
using GymManagement.Entities;
using GymManagement.Ropositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Ropositories.Classes
{
    public class PlanRopository : IPlanRopository
    {
        private readonly GymDbContext _dbContext;

        //private readonly GymDbContext _DbContext = new GymDbContext();
        public PlanRopository(GymDbContext dbContext)
        {
            this._dbContext = dbContext;
        }

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Plans.FindAsync([id], cancellationToken: ct);
        }

        public async Task<IEnumerable<Plan>> GetPlansAsync(CancellationToken ct = default)
        {
           return await _dbContext.Plans.AsNoTracking().ToListAsync(ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"{ex}");
                return 0;
            }
        }
    }
}
