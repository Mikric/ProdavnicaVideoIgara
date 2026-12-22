using Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure
{
    public class VideoIgreContext : IdentityDbContext<Korisnik>
    {
        public DbSet<Izdavac> Izdavaci { get; set; }
        public DbSet<VideoIgra> VideoIgre { get; set; }
        public DbSet<Zanr> Zanrovi { get; set; }
        public DbSet<VideoIgraZanr> VideoIgraZanrovi { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=(localdb)\mssqllocaldb;Initial Catalog=VideoIgre;Integrated Security=True;").LogTo(Console.WriteLine);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<VideoIgra>()
                .HasOne(v => v.Izdavac)
                .WithMany(i => i.VideoIgre)
                .HasForeignKey(v => v.IzdavacId);

            modelBuilder.Entity<VideoIgra>()
                .Property(v => v.Cena)
                .HasPrecision(10, 2);

            modelBuilder.Entity<VideoIgra>()
                .HasMany(vi => vi.Zanrovi)
                .WithMany()
                .UsingEntity<VideoIgraZanr>(mb =>
                {
                    mb.HasKey(vz => new { vz.VideoIgraId, vz.ZanrId });
                    mb.HasOne(vz => vz.VideoIgra)
                    .WithMany(v => v.VideoIgraZanrovi)
                    .HasForeignKey(vz => vz.VideoIgraId);

                    mb.HasOne(vz => vz.Zanr)
                    .WithMany()
                    .HasForeignKey(vz => vz.ZanrId);
                });

            modelBuilder.Entity<Izdavac>().HasData(PocetniPodaci.Izdavaci);

            modelBuilder.Entity<Zanr>().HasData(PocetniPodaci.Zanrovi);

            modelBuilder.Entity<VideoIgra>().HasData(PocetniPodaci.VideoIgre);

            modelBuilder.Entity<VideoIgraZanr>().HasData(PocetniPodaci.VideoIgraZanrovi);
        }
    }
}
