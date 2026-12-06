using GymManagement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Configuration
{
    public class SesstionConfiguration : IEntityTypeConfiguration<Sesstion>
    {
        public void Configure(EntityTypeBuilder<Sesstion> builder)
        {
            builder.Property(p => p.CreatedAt).HasDefaultValueSql("GETDATE()");

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("SesstionCapacityConstrain", "Capacity between 1 and 25 ");
                t.HasCheckConstraint("SesstionEndDateAfterStartDate", "EndDate  > StartDate ");

            });
            builder.HasOne( p=> p.Trainer)
                   .WithMany( p=> p.Sesstion)
                   .HasForeignKey(p => p.TrainerId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
