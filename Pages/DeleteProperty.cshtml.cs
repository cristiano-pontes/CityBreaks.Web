using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CityBreaks.Web.Services;

namespace CityBreaks.Web.Pages
{
    public class DeletePropertyModel : PageModel
    {
        private readonly ICityService _cityService;

        public DeletePropertyModel(ICityService cityService)
        {
            _cityService = cityService;
        }

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            await _cityService.DeleteAsync(id);
            TempData["SuccessMessage"] = $"Propriedade ID {id} excluída logicamente.";
            return RedirectToPage("/Index");
        }
    }
}