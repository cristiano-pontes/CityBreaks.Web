using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CityBreaks.Web.Models;

namespace CityBreaks.Web.Data.Configurations
{
    public class CityConfiguration : IEntityTypeConfiguration<City>
    {
        public void Configure(EntityTypeBuilder<City> builder)
        {
            // Tamanho máximo para Name
            builder.Property(c => c.Name)
                .HasMaxLength(100)
                .HasColumnName("City_Name");

            // Foreign Key explícita para CountryId
            builder.HasOne(c => c.Country)
                .WithMany(co => co.Cities)
                .HasForeignKey(c => c.CountryId)
                .OnDelete(DeleteBehavior.Restrict);  // Impede delete em cascata

            // Chave primária
            builder.HasKey(c => c.Id);


            // SEED: Cidades com CountryId referenciando países (IDs 1,2,3)
            builder.HasData(
                new City { Id = 1, Name = "Rio de Janeiro", CountryId = 1 },
                new City { Id = 2, Name = "São Paulo", CountryId = 1 },
                new City { Id = 3, Name = "Nova York", CountryId = 2 },
                new City { Id = 4, Name = "Los Angeles", CountryId = 2 },
                new City { Id = 5, Name = "Paris", CountryId = 3 }
            );
        }
    }
}