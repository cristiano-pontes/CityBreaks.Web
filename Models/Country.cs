using System.ComponentModel.DataAnnotations;

namespace CityBreaks.Web.Models
{
    public class Country
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do país é obrigatório.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Nome deve ter entre 2 e 100 caracteres.")]
    
        public string CountryName { get; set; } = string.Empty;
        [Required(ErrorMessage = "O código do país é obrigatório.")]
        [StringLength(2, MinimumLength = 2, ErrorMessage = "Código deve ter exatamente 2 caracteres.")]
        public string CountryCode { get; set; } = string.Empty;

        public List<City> Cities { get; set; } = new();
    }
}