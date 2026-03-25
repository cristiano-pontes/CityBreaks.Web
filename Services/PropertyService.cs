using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using CityBreaks.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Web.Services
{
    public class PropertyService : IPropertyService
    {
        private readonly CityBreaksContext _context;

        public PropertyService(CityBreaksContext context)
        {
            _context = context;
        }

        public async Task<List<Property>> GetFilteredAsync(decimal? minPrice, decimal? maxPrice, string? cityName, string? propertyName)
        {
            // Query inicial com Include e filtro global soft delete (executa no banco)
            IQueryable<Property> query = _context.Properties
                .Include(p => p.City)
                    .ThenInclude(c => c.Country)
                .Where(p => p.DeletedAt == null);  // Ignora excluídos logicamente

            // Filtros condicionais (aplicados no banco para performance)
            if (minPrice.HasValue)
                query = query.Where(p => p.PricePerNight >= minPrice.Value);
            if (maxPrice.HasValue)
                query = query.Where(p => p.PricePerNight <= maxPrice.Value);
            if (!string.IsNullOrWhiteSpace(cityName))
                query = query.Where(p => EF.Functions.Collate(p.City.Name, "NOCASE").Contains(EF.Functions.Collate(cityName, "NOCASE")));
            if (!string.IsNullOrWhiteSpace(propertyName))
                query = query.Where(p => EF.Functions.Collate(p.Name, "NOCASE").Contains(EF.Functions.Collate(propertyName, "NOCASE")));

            // Materializa resultados (executa SQL com filtros)
            var results = await query.ToListAsync();

            // Ordena client-side (LINQ-to-Objects): SQLite não suporta decimal em ORDER BY
            return results.OrderBy(p => p.PricePerNight).ToList();
        }

        public async Task DeleteAsync(int id)
        {
            var property = await _context.Properties.FindAsync(id);
            if (property != null && property.DeletedAt == null)
            {
                property.DeletedAt = DateTime.UtcNow;  // Marca como excluído logicamente
                await _context.SaveChangesAsync();
            }
        }
    }
}