using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CityBreaks.Web.Models;

namespace CityBreaks.Web.Data.Configurations
{
    public class CountryConfiguration : IEntityTypeConfiguration<Country>
    {
        public void Configure(EntityTypeBuilder<Country> builder)
        {
            // Tamanho máximo para CountryName (sobrescreve DataAnnotations se necessário)
            builder.Property(c => c.CountryName)
                .HasMaxLength(100)
                .HasColumnName("Country_Name");  // Nome personalizado da coluna no banco

            // Tamanho máximo para CountryCode
            builder.Property(c => c.CountryCode)
                .HasMaxLength(2)
                .HasColumnName("Country_Code");


            builder.HasKey(c => c.Id);

            
            builder.HasIndex(c => c.CountryCode)
                .IsUnique();


            // SEED: Dados iniciais de países (IDs explícitos para FKs)
            builder.HasData(
                new Country { Id = 1, CountryName = "Brasil", CountryCode = "BR" },
                new Country { Id = 2, CountryName = "Estados Unidos", CountryCode = "US" },
                new Country { Id = 3, CountryName = "França", CountryCode = "FR" }
            );
        }
    }
}