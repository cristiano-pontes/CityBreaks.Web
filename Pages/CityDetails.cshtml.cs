using Microsoft.AspNetCore.Mvc.RazorPages;
using CityBreaks.Web.Models;
using CityBreaks.Web.Services;

namespace CityBreaks.Web.Pages
{
    public class CityDetailsModel : PageModel
    {
        private readonly ICityService _cityService;

        public CityDetailsModel(ICityService cityService)
        {
            _cityService = cityService;
        }

        public City? City { get; set; }
        public string SearchName { get; private set; } = string.Empty;

        public async Task OnGetAsync(string name)
        {
            SearchName = name ?? string.Empty;
            City = await _cityService.GetByNameAsync(SearchName);
        }
    }
}