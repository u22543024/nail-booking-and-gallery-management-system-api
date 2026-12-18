using Microsoft.EntityFrameworkCore;
using NailBookingAndGalleryManagementSystemAPI.Models;
using System.Reflection.Emit;

namespace NailBookingAndGalleryManagementSystemAPI.Data
{
    public class NailDbContext : DbContext
    {
      public NailDbContext(DbContextOptions<NailDbContext>options) : base(options)
      { 
      }
        public DbSet<Customer> Customer { get; set; }
        public DbSet<Service> Service { get; set; }
        public DbSet<Appointment> Appointment { get; set; }
        public DbSet<AppointmentService> AppointmentService { get; set; }
        public DbSet<BusinessHour> BusinessHour { get; set; }
        public DbSet<User> User { get; set; }
        public DbSet<Role> Role { get; set; }
        public DbSet<AuditLog> AuditLog { get; set; }
        public DbSet<Gallery> Gallery { get; set; }
        public DbSet<Category> Category { get; set; }
        public DbSet<PasswordResetToken> PasswordResetToken { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>().HasKey(x => x.CustomerID);
            //Service configuration
            modelBuilder.Entity<Service>().HasKey(x => x.ServiceID);

            modelBuilder.Entity<Service>().HasOne(s => s.Category).WithMany(c => c.Services).HasForeignKey(s => s.CategoryID).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Service>().Property(x => x.Price).HasColumnType("decimal(10,2)");
            //Appointment configuration
            modelBuilder.Entity<Appointment>().HasKey(x => x.AppointmentID);

            modelBuilder.Entity<Appointment>().HasOne(x => x.Customer).WithMany(x => x.Appointments).HasForeignKey(x => x.CustomerID);
            //AppointmentService configuration
            modelBuilder.Entity<AppointmentService>().HasKey(x => x.AppointmentServiceID);
            
            modelBuilder.Entity<AppointmentService>().Property(x => x.PriceAtBooking).HasColumnType("decimal(10,2)");

            modelBuilder.Entity<AppointmentService>().HasOne(x => x.Appointment).WithMany(x => x.AppointmentServices).HasForeignKey(x => x.AppointmentID);

            modelBuilder.Entity<AppointmentService>().HasOne(x => x.Service).WithMany(x => x.AppointmentServices).HasForeignKey(x => x.ServiceID);
            //BusinessHour configuration
            modelBuilder.Entity<BusinessHour>().HasKey(x => x.BusinessHourID);

            modelBuilder.Entity<BusinessHour>().HasIndex(x => x.DayOfWeek).IsUnique();
            // Role configuration
            modelBuilder.Entity<Role>(entity => entity.HasKey(x => x.RoleID));

            modelBuilder.Entity<Role>(entity => entity.Property(x => x.RoleName).IsRequired().HasMaxLength(50));

            modelBuilder.Entity<Role>(entity => entity.Property(x => x.Description).HasMaxLength(250));

            modelBuilder.Entity<Role>(entity => entity.HasIndex(x => x.RoleName).IsUnique());
            // User configuration
            modelBuilder.Entity<User>(entity => entity.HasKey(x => x.UserID));

            modelBuilder.Entity<User>(entity => entity.Property(x => x.FullName).IsRequired().HasMaxLength(150));

            modelBuilder.Entity<User>(entity => entity.Property(x => x.Email).IsRequired().HasMaxLength(150));

            modelBuilder.Entity<User>(entity =>  entity.Property(x => x.PasswordHash).IsRequired());

            modelBuilder.Entity<User>(entity => entity.Property(x => x.Phone).HasMaxLength(20));

            modelBuilder.Entity<User>(entity =>  entity.HasIndex(x => x.Email).IsUnique());

            modelBuilder.Entity<User>(entity => entity.HasOne(x => x.Role).WithMany(x => x.Users).HasForeignKey(x => x.RoleID).OnDelete(DeleteBehavior.Restrict));

            modelBuilder.Entity<User>().HasOne(u => u.Customer).WithOne(c => c.User).HasForeignKey<Customer>(c => c.UserID).OnDelete(DeleteBehavior.SetNull);
            // AuditLog configuration
            modelBuilder.Entity<AuditLog>(entity => entity.HasKey(x => x.AuditLogID));

            modelBuilder.Entity<AuditLog>(entity => entity.Property(x => x.Action).IsRequired().HasMaxLength(50));

            modelBuilder.Entity<AuditLog>(entity => entity.Property(x => x.EntityName).IsRequired().HasMaxLength(100));

            modelBuilder.Entity<AuditLog>(entity => entity.Property(x => x.EntityID).HasMaxLength(100));

            modelBuilder.Entity<AuditLog>(entity => entity.HasOne(x => x.User).WithMany(x => x.AuditLogs).HasForeignKey(x => x.UserID));

            modelBuilder.Entity<AuditLog>(entity => entity.HasIndex(x => x.CreatedDate));

            modelBuilder.Entity<AuditLog>(entity => entity.HasIndex(x => x.UserID));
            //Gallery
            modelBuilder.Entity<Gallery>().HasKey(x => x.GalleryID);
            // Category
            modelBuilder.Entity<Category>().HasKey(x => x.CategoryID);
            // Password Reset Token configuration
            modelBuilder.Entity<PasswordResetToken>(entity => entity.HasKey(x => x.TokenID));

            modelBuilder.Entity<PasswordResetToken>(entity => entity.Property(x => x.TokenHash).IsRequired().HasMaxLength(64));

            modelBuilder.Entity<PasswordResetToken>(entity => entity.HasIndex(x => x.TokenHash).IsUnique());

            modelBuilder.Entity<PasswordResetToken>(entity => entity.HasOne<User>().WithMany().HasForeignKey(x => x.UserID).OnDelete(DeleteBehavior.Cascade));
        }

    }  
    

}
