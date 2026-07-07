using EFC02.EventHub.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC02.EventHub
{
    public class AppDbContext : DbContext
    {
        public DbSet<Models.Organizer> Organizers { get; set; }
        public DbSet<Models.Profile> Profiles { get; set; }
        public DbSet<Models.Event> Events { get; set; }
        public DbSet<Models.Session> Sessions { get; set; }

        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=EFCore02;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Command Timeout=0;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Organizer>()
                        .HasOne(org => org.OrganizerProfile)
                        .WithOne(prof => prof.ProfileOrganizer)
                        .HasForeignKey<Profile>(prof => prof.organizerId)
                        .IsRequired();

            modelBuilder.Entity<Event>()
                        .HasOne(e => e.EventOrganizer)
                        .WithMany(org => org.OrganizerEvents)
                        .HasForeignKey(e => e.OrganizerId)
                        .IsRequired();

            modelBuilder.Entity<Session>()
                        .HasOne(s => s.SessionEvent)
                        .WithMany(e => e.EventSessions)
                        .HasForeignKey(s => s.EventId)
                        .IsRequired();

            modelBuilder.Entity<Attendee>().HasOne(a=> a.HomeAddress).WithOne().HasForeignKey<Attendee>(a => a.AddressId).IsRequired();
            modelBuilder.Entity<Attendee>().HasMany(a=> a.Registrations).WithOne(reg => reg.Attendee).HasForeignKey(r => r.AttendeeId).IsRequired();
            modelBuilder.Entity<Event>().HasMany(e => e.Registrations).WithOne(reg => reg.Event).HasForeignKey(r => r.EventId).IsRequired();
            modelBuilder.Entity<Registration>().HasKey(r => new { r.AttendeeId, r.EventId });
            modelBuilder.Entity<Badge>().HasOne(a=> a.attendee).WithOne().HasForeignKey<Badge>(b => b.AttendeeId);
            modelBuilder.Entity<Badge>().Property(b => b.tier).HasDefaultValue(Tier.Standard);
            modelBuilder.Entity<Badge>().Property(b => b.IssuedAt).HasDefaultValue(DateTime.Now);   

        }

    }
}
