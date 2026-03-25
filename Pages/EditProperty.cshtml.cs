using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Web.Pages
{
    public class EditPropertyModel : PageModel
    {
        private readonly CityBreaksContext _context;

        public EditPropertyModel(CityBreaksContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        public Property? Property { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            // Carrega propriedade com relacionamentos (para exibir Cidade/País readonly)
            Property = await _context.Properties
                 .Where(p => p.DeletedAt == null)
                .Include(p => p.City)
                    .ThenInclude(c => c.Country)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (Property == null)
            {
                return NotFound($"Propriedade ID {id} não encontrada.");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            // Recarrega entidade fresca do banco (evita conflitos de concorrência)
            var propertyToUpdate = await _context.Properties
                 .Where(p => p.DeletedAt == null)
                .Include(p => p.City)                
                    .ThenInclude(c => c.Country)
                    
                .FirstOrDefaultAsync(p => p.Id == id);
            

            if (propertyToUpdate == null)
            {
                return NotFound($"Propriedade ID {id} não encontrada.");
            }

            // TryUpdateModelAsync: Atualiza APENAS campos permitidos (whitelist)
            // nameof(Property) define o prefixo; propriedades listadas evitam overposting
            if (await TryUpdateModelAsync(propertyToUpdate,
                nameof(Property),
                p => p.Name,          // Permitido: nome
                p => p.PricePerNight)) // Permitido: preço (CityId IGNORADO)
            {
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Propriedade '{propertyToUpdate.Name}' atualizada com sucesso!";
                return RedirectToPage("/Index");
            }

            // Se falhar (ex.: validação), recarrega para exibir erros
            Property = propertyToUpdate;
            return Page();

            
        }
    }
}