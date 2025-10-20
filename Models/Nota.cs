using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarCenter.Models
{
    public class Nota
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Número")]
        public string Numero { get; set; } = string.Empty;

        [Display(Name = "Data de Emissão")]
        [DataType(DataType.Date)]
        public DateTime DataEmissao { get; set; }

        public string? Garantia { get; set; }

        [Display(Name = "Valor da Venda")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ValorVenda { get; set; }

        [Display(Name = "Comprador")]
        public int CompradorId { get; set; }

        [Display(Name = "Vendedor")]
        public int VendedorId { get; set; }

        [Display(Name = "Carro")]
        public int CarroId { get; set; }

        public Cliente? Comprador { get; set; }
        public Vendedor? Vendedor { get; set; }
        public Carro? Carro { get; set; }
    }
}