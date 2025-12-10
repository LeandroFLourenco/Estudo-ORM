using ChicoMVC.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;

namespace ChicoMVC.Context
{
    public class ChicoContext : DbContext
    {
        public ChicoContext(DbContextOptions<ChicoContext> options) : base(options)
        {
            
        }


        public DbSet<Pet> Pets { get; set; }
        public DbSet<Tutor> Tutor { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Tutor>(x => { 
                x.ToTable("Tutor").HasKey(x => x.Id);
                x.Property(x => x.Id).HasColumnName("Id");
                x.Property(x => x.Nome).HasColumnName("Nome");

                x.HasOne(x => x.Pet).WithOne(x => x.Tutor).HasForeignKey<Tutor>(e => e.PetId);
            });

            modelBuilder.Entity<Pet>(x => {
                x.ToTable("Pet").HasKey(x => x.Id);
                x.Property(x => x.Id).HasColumnName("Id");
                x.Property(x => x.NomePet).HasColumnName("NomePet");
                x.Property(x => x.DataNascimento).HasColumnName("DataNascimento");
            });


            base.OnModelCreating(modelBuilder);
        }


    }
}
