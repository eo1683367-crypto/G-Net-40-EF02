using System;
using System.Collections.Generic;
using System.Text;
using G_Net_40_EF02.Models;
using Microsoft.EntityFrameworkCore;

namespace G_Net_40_EF02.EventHubCore
{
    public class EventHubDbContext : DbContext
    {
        // Configure the database connection string and other options here
        #region Configure Connection String
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // configure the connection string to your database
            optionsBuilder.UseSqlServer("Server=.; Database= EventHubDb; trusted_connection= True; trustservercertificate= True;");
        }
        #endregion

        // Define your DbSet properties for each entity here
        #region My DbSet
        public DbSet<Event> Events { get; set; }
        public DbSet<Attendee> Attendees { get; set; }
        public DbSet<Registration> Registrations { get; set; }
        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<ProfilePage> ProfilePages { get; set; }
        public DbSet<Badge> Badges { get; set; }


        #endregion


        #region Fluent API Configuration
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // السطر الواحد ده بيلاقي كل الـ Configuration Classes 
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(EventHubDbContext).Assembly);

            //-------------------------------------------------------------------------------

            #region Configuration Of Organizer : Fluent API
            modelBuilder.Entity<Organizer>(entity =>
                {
                    entity.ToTable("Organizers").HasKey(o => o.OrganizerId);
                    entity.Property(o => o.Name)
                          .IsRequired()
                          .HasColumnName("OrganizerName")
                          .HasMaxLength(100);

                    entity.Property(o => o.CompanyName)
                          .IsRequired(false)                  
                          .HasMaxLength(150);

                    entity.Property(o => o.IsVerifiedStatus)
                          .IsRequired();

                    

                });
            #endregion

            //-------------------------------------------------------------------------------

            #region Configuration Of ProfilePage : Fluent API
            modelBuilder.Entity<ProfilePage>(entity =>
              {
                  entity.ToTable("ProfilePages")
                        .HasKey(p => p.OrganizerId);

                  entity.Property(o => o.Biography)
                        .IsRequired(false)
                        .HasMaxLength(500);

                  entity.Property(o => o.WebsiteUrl)
                     .IsRequired(false)
                     .HasMaxLength(200);

                  entity.Property(o => o.LogoUrl)
                     .IsRequired(false)
                     .HasMaxLength(200);

                  // Relation With Organizer

                  entity.HasOne(p => p.Organizer)
                        .WithOne(o => o.ProfilePage)
                        .HasForeignKey<ProfilePage>(p => p.OrganizerId)
                        .OnDelete(DeleteBehavior.Cascade);




              }); 
            #endregion
        }
        #endregion
    }
}
