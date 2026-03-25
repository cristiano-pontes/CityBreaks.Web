using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace CityBreaks.Web.Pages
{
    public class CreatePropertyModel : PageModel
    {
        private readonly CityBreaksContext _context;

        public CreatePropertyModel(CityBreaksContext context)
        {
            _context = context;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public SelectList? CityList { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "O nome da propriedade é obrigatório.")]
            [StringLength(200, MinimumLength = 2, ErrorMessage = "Nome deve ter entre 2 e 200 caracteres.")]
            public string Name { get; set; } = string.Empty;

            [Required(ErrorMessage = "O preço por noite é obrigatório.")]
            [Range(0.01, 9999.99, ErrorMessage = "Preço deve estar entre R$ 0,01 e R$ 9.999,99.")]
            public decimal PricePerNight { get; set; }

            [Required(ErrorMessage = "Selecione uma cidade.")]
            public int CityId { get; set; }
        }

        public async Task OnGetAsync()
        {
            // Carrega lista de cidades para o dropdown (apenas Id e Name para simplicidade)
            CityList = new SelectList(await _context.Cities.Select(c => new { c.Id, c.Name }).ToListAsync(),
                "Id", "Name");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // Recarrega lista de cidades se inválido (para manter dropdown)
                CityList = new SelectList(await _context.Cities.Select(c => new { c.Id, c.Name }).ToListAsync(),
                    "Id", "Name");
                return Page();
            }

            // Cria nova Property
            var property = new Property
            {
                Name = Input.Name,
                PricePerNight = Input.PricePerNight,
                CityId = Input.CityId
            };

            // Salva no banco
            await _context.Properties.AddAsync(property);
            await _context.SaveChangesAsync();

            // Redireciona para Index com mensagem de sucesso (TempData)
            TempData["SuccessMessage"] = $"Propriedade '{property.Name}' cadastrada com sucesso!";

            return RedirectToPage("/Index");
        }
    }
}