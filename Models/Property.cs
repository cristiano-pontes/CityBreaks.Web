using System.ComponentModel.DataAnnotations;

namespace CityBreaks.Web.Models
{
    public class Property
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome da propriedade é obrigatório.")]
        [StringLength(200, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "O preço por noite é obrigatório.")]
        [Range(0.01, 9999.99)]
        public decimal PricePerNight { get; set; }

        public int CityId { get; set; }
        public City? City { get; set; }

        public DateTime? DeletedAt { get; set; }
    }
}