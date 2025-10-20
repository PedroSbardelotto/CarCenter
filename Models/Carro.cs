using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarCenter.Models
{
    public class Carro
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Marca { get; set; } = string.Empty;

        [Required]
        public string Modelo { get; set; } = string.Empty;

        [Display(Name = "Ano de Fabricação")]
        public int AnoFabricacao { get; set; }

        [Display(Name = "Ano do Modelo")]
        public int AnoModelo { get; set; }

        public string Chassi { get; set; } = string.Empty;

        [Display(Name = "Preço")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Preco { get; set; }

        public ICollection<Nota> Notas { get; set; } = new List<Nota>();

        // Propriedade para exibição no dropdown (MARCA + MODELO)
        [NotMapped] 
        public string MarcaModelo => $"{Marca} {Modelo}";
    }
}