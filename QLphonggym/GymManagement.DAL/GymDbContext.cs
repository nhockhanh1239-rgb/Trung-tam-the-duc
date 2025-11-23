using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using GymManagement.DAL.Entities;

namespace GymManagement.DAL;

public class GymDbContext : IdentityDbContext<ApplicationUser>
{
    public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
    {
    }

    public DbSet<Member> Members { get; set; }
    public DbSet<Package> Packages { get; set; }
    public DbSet<MembershipCard> MembershipCards { get; set; }
    public DbSet<Trainer> Trainers { get; set; }
    public DbSet<TrainingSession> TrainingSessions { get; set; }
    public DbSet<Attendance> Attendances { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Cấu hình Member
        builder.Entity<Member>(entity =>
        {
            entity.ToTable("Members");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(255);
            entity.Property(e => e.DateOfBirth).IsRequired();
            entity.Property(e => e.Gender).IsRequired().HasMaxLength(10);
            entity.Property(e => e.Phone).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.CreatedDate).IsRequired();
            entity.Property(e => e.IsActive).IsRequired();

            entity.HasIndex(e => e.Email).HasDatabaseName("IX_Members_Email");
            entity.HasIndex(e => e.Phone).HasDatabaseName("IX_Members_Phone");
            entity.HasIndex(e => e.IsActive).HasDatabaseName("IX_Members_IsActive");
        });

        // Cấu hình Package
        builder.Entity<Package>(entity =>
        {
            entity.ToTable("Packages");
            entity.HasKey(e => e.PackageId);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.DurationInDays).IsRequired();
            entity.Property(e => e.Price).HasColumnType("decimal(18,2)").IsRequired();
            entity.Property(e => e.IsActive).IsRequired();

            entity.HasIndex(e => e.IsActive).HasDatabaseName("IX_Packages_IsActive");
        });

        // Cấu hình MembershipCard
        builder.Entity<MembershipCard>(entity =>
        {
            entity.ToTable("MembershipCards");
            entity.HasKey(e => e.CardId);
            entity.Property(e => e.MemberId).IsRequired();
            entity.Property(e => e.PackageId).IsRequired();
            entity.Property(e => e.StartDate).IsRequired();
            entity.Property(e => e.EndDate).IsRequired();
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20);
            entity.Property(e => e.CreatedDate).IsRequired();

            entity.HasOne(e => e.Member)
                .WithMany(m => m.MembershipCards)
                .HasForeignKey(e => e.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Package)
                .WithMany(p => p.MembershipCards)
                .HasForeignKey(e => e.PackageId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => e.MemberId).HasDatabaseName("IX_MembershipCards_MemberId");
            entity.HasIndex(e => e.Status).HasDatabaseName("IX_MembershipCards_Status");
            entity.HasIndex(e => new { e.StartDate, e.EndDate }).HasDatabaseName("IX_MembershipCards_StartDate_EndDate");
        });

        // Cấu hình Trainer
        builder.Entity<Trainer>(entity =>
        {
            entity.ToTable("Trainers");
            entity.HasKey(e => e.TrainerId);
            entity.Property(e => e.UserId).IsRequired().HasMaxLength(450);
            entity.Property(e => e.Specialization).HasMaxLength(255);
            entity.Property(e => e.IsActive).IsRequired();
            entity.Property(e => e.CreatedDate).IsRequired();

            entity.HasOne(e => e.User)
                .WithOne(u => u.Trainer)
                .HasForeignKey<Trainer>(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.UserId).IsUnique().HasDatabaseName("IX_Trainers_UserId");
            entity.HasIndex(e => e.IsActive).HasDatabaseName("IX_Trainers_IsActive");
        });

        // Cấu hình TrainingSession
        builder.Entity<TrainingSession>(entity =>
        {
            entity.ToTable("TrainingSessions", t => t.HasCheckConstraint("CK_TrainingSessions_EndTime_After_StartTime", "[EndTime] > [StartTime]"));
            entity.HasKey(e => e.SessionId);
            entity.Property(e => e.MemberId).IsRequired();
            entity.Property(e => e.TrainerId).IsRequired();
            entity.Property(e => e.StartTime).IsRequired();
            entity.Property(e => e.EndTime).IsRequired();
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.CreatedDate).IsRequired();

            entity.HasOne(e => e.Member)
                .WithMany(m => m.TrainingSessions)
                .HasForeignKey(e => e.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Trainer)
                .WithMany(t => t.TrainingSessions)
                .HasForeignKey(e => e.TrainerId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => e.MemberId).HasDatabaseName("IX_TrainingSessions_MemberId");
            entity.HasIndex(e => e.TrainerId).HasDatabaseName("IX_TrainingSessions_TrainerId");
            entity.HasIndex(e => new { e.StartTime, e.EndTime }).HasDatabaseName("IX_TrainingSessions_StartTime_EndTime");
            entity.HasIndex(e => e.Status).HasDatabaseName("IX_TrainingSessions_Status");
        });

        // Cấu hình Attendance
        builder.Entity<Attendance>(entity =>
        {
            entity.ToTable("Attendance");
            entity.HasKey(e => e.AttendanceId);
            entity.Property(e => e.MemberId).IsRequired();
            entity.Property(e => e.CheckInTime).IsRequired();
            entity.Property(e => e.CreatedDate).IsRequired();

            entity.HasOne(e => e.Member)
                .WithMany(m => m.Attendances)
                .HasForeignKey(e => e.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.MembershipCard)
                .WithMany(mc => mc.Attendances)
                .HasForeignKey(e => e.CardId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => e.MemberId).HasDatabaseName("IX_Attendance_MemberId");
            entity.HasIndex(e => e.CardId).HasDatabaseName("IX_Attendance_CardId");
            entity.HasIndex(e => e.CheckInTime).HasDatabaseName("IX_Attendance_CheckInTime");
        });

        // Cấu hình ApplicationUser
        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(e => e.FullName).HasMaxLength(255);
            entity.Property(e => e.Gender).HasMaxLength(10);
            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.IsActive).IsRequired();
            entity.Property(e => e.CreatedDate).IsRequired();
        });
    }
}

