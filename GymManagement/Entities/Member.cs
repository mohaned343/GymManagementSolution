using GymManagement.Entities.Enums;

namespace GymManagement.Entities
{
    public class Member : GymUser
    {
        public string? Photo { get; set; } = default!;
        public ICollection<MemberShip> MemberSubscriptions { get; set; } = default!;

    }
}
