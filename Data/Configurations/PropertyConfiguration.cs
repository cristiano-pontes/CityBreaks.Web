using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CityBreaks.Web.Models;

namespace CityBreaks.Web.Data.Configurations
{
    public class PropertyConfiguration : IEntityTypeConfiguration<Property>
    {
        public void Configure(EntityTypeBuilder<Property> builder)
        {
            
            builder.Property(p => p.Name)
                .HasMaxLength(200)
                .HasColumnName("Property_Name");

         
            builder.Property(p => p.PricePerNight)
                .HasColumnType("decimal(18,2)")
                .HasColumnName("Price_Per_Night");

            // Foreign Key para CityId
            builder.HasOne(p => p.City)
                .WithMany(c => c.Properties)
                .HasForeignKey(p => p.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            // Chave primária
            builder.HasKey(p => p.Id);

            
            builder.Property(p => p.DeletedAt)
                .HasColumnName("Deleted_At")
                .HasDefaultValue(null);  // Inicializa null (ativo)

            // SEED: Propriedades com CityId referenciando cidades (IDs 1-5)
            builder.HasData(
                new Property { Id = 1, Name = "Hotel Copacabana Palace", PricePerNight = 850.00m, CityId = 1 },
                new Property { Id = 2, Name = "Hotel Fasano", PricePerNight = 1200.00m, CityId = 2 },
                new Property { Id = 3, Name = "The Plaza Hotel", PricePerNight = 950.00m, CityId = 3 },
                new Property { Id = 4, Name = "Beverly Hills Hotel", PricePerNight = 1800.00m, CityId = 4 },
                new Property { Id = 5, Name = "Ritz Paris", PricePerNight = 2200.00m, CityId = 5 }
            );
        }
    }
}