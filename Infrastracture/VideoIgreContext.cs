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

            modelBuilder.Entity<Izdavac>().HasData(
                new Izdavac { Id = 1, Naziv = "CD Projekt Red", Drzava = "Poljska" },
                new Izdavac { Id = 2, Naziv = "Nintendo", Drzava = "Japan" },
                new Izdavac { Id = 3, Naziv = "Valve", Drzava = "SAD" });

            modelBuilder.Entity<Zanr>().HasData(
                new Zanr { Id = 1, Naziv = "RPG" },
                new Zanr { Id = 2, Naziv = "Akcija" },
                new Zanr { Id = 3, Naziv = "Avantura" },
                new Zanr { Id = 4, Naziv = "Platformer" },
                new Zanr { Id = 5, Naziv = "Puzzle" },
                new Zanr { Id = 6, Naziv = "Pucacina" });

            modelBuilder.Entity<VideoIgra>().HasData(
                new VideoIgra { Id = 1, Naziv = "The Witcher 3", Opis = "Epska igra uloga otvorenog sveta u kojoj lovac na cudovista trazi izgubljeno dete.", GodinaIzdavanja = 2015, Cena = 39.99m, IzdavacId = 1 },
                new VideoIgra { Id = 2, Naziv = "Cyberpunk 2077", Opis = "Igra uloga u futuristickom gradu punom implantata, korporacija i kriminala.", GodinaIzdavanja = 2020, Cena = 49.99m, IzdavacId = 1 },
                new VideoIgra { Id = 3, Naziv = "Zelda: Breath of the Wild", Opis = "Avantura otvorenog sveta u kojoj junak istrazuje kraljevstvo i spasava princezu.", GodinaIzdavanja = 2017, Cena = 59.99m, IzdavacId = 2 },
                new VideoIgra { Id = 4, Naziv = "Super Mario Odyssey", Opis = "Sarena platformska avantura u kojoj Mario putuje kroz razlicita kraljevstva.", GodinaIzdavanja = 2017, Cena = 49.99m, IzdavacId = 2 },
                new VideoIgra { Id = 5, Naziv = "Portal 2", Opis = "Logicka igra u kojoj se zagonetke u laboratoriji resavaju pomocu portala.", GodinaIzdavanja = 2011, Cena = 9.99m, IzdavacId = 3 },
                new VideoIgra { Id = 6, Naziv = "Half-Life 2", Opis = "Pucacina iz prvog lica o otporu protiv vanzemaljske okupacije.", GodinaIzdavanja = 2004, Cena = 9.99m, IzdavacId = 3 });

            modelBuilder.Entity<VideoIgraZanr>().HasData(
                new VideoIgraZanr { VideoIgraId = 1, ZanrId = 1, Primarni = true },
                new VideoIgraZanr { VideoIgraId = 1, ZanrId = 3, Primarni = false },
                new VideoIgraZanr { VideoIgraId = 1, ZanrId = 2, Primarni = false },
                new VideoIgraZanr { VideoIgraId = 2, ZanrId = 1, Primarni = true },
                new VideoIgraZanr { VideoIgraId = 2, ZanrId = 2, Primarni = false },
                new VideoIgraZanr { VideoIgraId = 3, ZanrId = 3, Primarni = true },
                new VideoIgraZanr { VideoIgraId = 3, ZanrId = 2, Primarni = false },
                new VideoIgraZanr { VideoIgraId = 4, ZanrId = 4, Primarni = true },
                new VideoIgraZanr { VideoIgraId = 4, ZanrId = 3, Primarni = false },
                new VideoIgraZanr { VideoIgraId = 5, ZanrId = 5, Primarni = true },
                new VideoIgraZanr { VideoIgraId = 5, ZanrId = 3, Primarni = false },
                new VideoIgraZanr { VideoIgraId = 6, ZanrId = 6, Primarni = true },
                new VideoIgraZanr { VideoIgraId = 6, ZanrId = 2, Primarni = false });
        }
    }
}
