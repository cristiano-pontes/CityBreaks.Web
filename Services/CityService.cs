using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using CityBreaks.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Web.Services
{
    public class CityService : ICityService
    {
        private readonly CityBreaksContext _context;

        public CityService(CityBreaksContext context)
        {
            _context = context;
        }

        public async Task<List<City>> GetAllAsync()
        {
            return await _context.Cities
                .Include(c => c.Country)
                .Include(c => c.Properties.Where(p => p.DeletedAt == null))  // Ignora excluídos
                .ToListAsync();
        }

        public async Task<City?> GetByNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            return await _context.Cities
                .Include(c => c.Country)
                .Include(c => c.Properties.Where(p => p.DeletedAt == null))  // Ignora excluídos
                .FirstOrDefaultAsync(c =>
                    EF.Functions.Collate(c.Name, "NOCASE") == EF.Functions.Collate(name, "NOCASE"));
        }

        public async Task DeleteAsync(int id)
        {
            var property = await _context.Properties.FindAsync(id);
            if (property != null)
            {
                property.DeletedAt = DateTime.UtcNow;  // Marca como excluído
                await _context.SaveChangesAsync();
            }
        }
    }
}