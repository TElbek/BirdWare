using BirdWare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.CodeAnalysis;

namespace BirdWare.EF
{
    [ExcludeFromCodeCoverage]
    public class BirdWareContext : DbContext
    {
        //Used by Unit Testing
        public BirdWareContext()
        {
            
        }

        public BirdWareContext(DbContextOptions<BirdWareContext> options) : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Gruppe>(entity =>
                entity.HasOne(f => f.Familie)
                      .WithMany(g => g.Grupper)
                      .HasForeignKey(g => g.FamilieId));

            modelBuilder.Entity<Art>(entity =>
                entity.HasOne(g => g.Gruppe)
                      .WithMany(g => g.Arter)
                      .HasForeignKey(g => g.GruppeId));

            modelBuilder.Entity<Observation>(entity =>
                entity.HasOne(s => s.Art)
                      .WithMany(o => o.Observationer)
                      .HasForeignKey(s => s.ArtId));

            modelBuilder.Entity<Observation>(entity =>
                entity.HasOne(s => s.Fugletur)
                      .WithMany(o => o.Observationer)
                      .HasForeignKey(s => s.FugleturId));

            modelBuilder.Entity<Fugletur>(entity => 
                entity.HasOne(l => l.Lokalitet)
                      .WithMany(t => t.Fugleture)
                      .HasForeignKey(l => l.LokalitetId));

            modelBuilder.Entity<Kommune>(entity =>
                entity.HasOne(k => k.Region)
                .WithMany(l => l.Kommuner)
                .HasForeignKey(k => k.RegionId));

            modelBuilder.Entity<Lokalitet>(entity =>
                entity.HasOne(r => r.Region)
                .WithMany(t => t.Lokaliteter)
                .HasForeignKey(r => r.RegionId));

            modelBuilder.Entity<PolygonKoordinat>(entity =>
                entity.HasOne(r => r.Polygon)
                .WithMany(t => t.PolygonKoordinater)
                .HasForeignKey(r => r.PolygonId));
        }

        public virtual DbSet<Familie> Familie { get; set; }
        public virtual DbSet<Gruppe> Gruppe {get; set;}
        public virtual DbSet<Art> Art {get; set;}
        public virtual DbSet<Observation> Observation {get; set;}
        public virtual DbSet<Fugletur> Fugletur {get; set;}
        public virtual DbSet<Lokalitet> Lokalitet {get; set;}
        public virtual DbSet<Kommune> Kommune {get; set;}
        public virtual DbSet<Region> Region {get; set;}
        public virtual DbSet<Bruger> Bruger { get; set; }
        public virtual DbSet<Polygon> Polygon { get; set; }
        public virtual DbSet<PolygonKoordinat> PolygonKoordinat { get; set; }
    }
}