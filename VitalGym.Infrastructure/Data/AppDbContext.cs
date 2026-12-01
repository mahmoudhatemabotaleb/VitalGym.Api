using Microsoft.EntityFrameworkCore;
using VitalGym.Domain.Entities;

namespace VitalGym.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Member> Members => Set<Member>();
    public DbSet<MembershipPlan> Plans => Set<MembershipPlan>();
    public DbSet<MemberSubscription> Subscriptions => Set<MemberSubscription>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}