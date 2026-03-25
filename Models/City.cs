using System.ComponentModel.DataAnnotations;

namespace CityBreaks.Web.Models
{
    public class City
    {
      
        public int Id { get; set; }

        
        [Required(ErrorMessage = "O nome da cidade é obrigatório.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Nome deve ter entre 2 e 100 caracteres.")]
        public string Name { get; set; } = string.Empty;

        
        public int CountryId { get; set; }

      
        public Country? Country { get; set; }

        public List<Property> Properties { get; set; } = new();
    }
}