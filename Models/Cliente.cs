using System.ComponentModel.DataAnnotations;

namespace CarCenter.Models
{
    public class Cliente
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nome { get; set; } = string.Empty;

        [Display(Name = "Data de Nascimento")]
        [DataType(DataType.Date)]
        public DateTime DataNasc { get; set; }

        public string? Email { get; set; }

        public string? Telefone { get; set; }

        [Display(Name = "Endereço")]
        public string? Endereco { get; set; }

        public string Cpf { get; set; } = string.Empty;

        public ICollection<Nota> Notas { get; set; } = new List<Nota>();
    }
}