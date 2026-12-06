using GymManagement.Entities.Enums;

namespace GymManagement.Entities
{
    public class Trainer : GymUser
    {

        public Specialties Specialties { get; set; }
        public DateTime HireDate { get; set; }

        public ICollection<Sesstion> Sesstion { get; set; } = default!;
    }
}
