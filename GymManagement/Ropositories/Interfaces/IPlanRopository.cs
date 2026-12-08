using GymManagement.Entities;

namespace GymManagement.Ropositories.Interfaces
{
    public interface IPlanRopository
    {
        Task<IEnumerable<Plan>> GetPlansAsync(CancellationToken ct = default);
        Task<Plan> GetPlanByIdAsync(int id , CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
    }
}
