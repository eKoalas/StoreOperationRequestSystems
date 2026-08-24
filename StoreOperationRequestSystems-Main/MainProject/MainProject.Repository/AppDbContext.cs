using MainProject.Repository.Entities;
using MainProject.Repository.Enums;
using Microsoft.EntityFrameworkCore;

namespace MainProject.Repository;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketHistory> TicketHistories => Set<TicketHistory>();
    public DbSet<Comment> Comments => Set<Comment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(u => u.Username).IsRequired();
            entity.Property(u => u.Password).IsRequired();
            entity.Property(u => u.Role).HasConversion<string>().IsRequired();
            entity.HasIndex(u => u.Username).IsUnique();

            entity.HasData(
                new User { Id = 100, Username = "merkez_admin", Password = "123", Role = UserRole.CenterUser },
                new User { Id = 101, Username = "magaza_kadikoy", Password = "123", Role = UserRole.StoreUser },
                new User { Id = 102, Username = "magaza_besitas", Password = "123", Role = UserRole.StoreUser }
            );
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.Property(t => t.Description).IsRequired();
            entity.Property(t => t.Type).IsRequired();
            entity.Property(t => t.Status).HasConversion<string>().IsRequired();

            entity.HasOne(t => t.User)
                .WithMany(u => u.Tickets)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Comment>(entity =>
        {
            entity.Property(c => c.Text).IsRequired();

            entity.HasOne(c => c.Ticket)
                .WithMany(t => t.Comments)
                .HasForeignKey(c => c.TicketId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TicketHistory>(entity =>
        {
            entity.Property(h => h.OldStatus).HasConversion<string>().IsRequired();
            entity.Property(h => h.NewStatus).HasConversion<string>().IsRequired();

            entity.HasOne(h => h.Ticket)
                .WithMany(t => t.Histories)
                .HasForeignKey(h => h.TicketId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(h => h.ChangedByUser)
                .WithMany()
                .HasForeignKey(h => h.ChangedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
