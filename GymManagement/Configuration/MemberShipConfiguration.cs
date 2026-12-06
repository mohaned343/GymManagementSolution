using GymManagement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Configuration
{
    public class MemberShipConfiguration : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.Property(p => p.CreatedAt).HasDefaultValueSql("GETDATE()");
            builder.HasKey(p => p.Id);
            builder.HasOne(p => p.Plan)
                    .WithMany(p=> p.PlanrSubscriptions)
                    .HasForeignKey(p => p.PlanId)
                    .OnDelete(DeleteBehavior.Restrict);


            builder.HasOne(p => p.Member)
                    .WithMany(p=> p.MemberSubscriptions)
                    .HasForeignKey(p => p.MemberId)
                    .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
