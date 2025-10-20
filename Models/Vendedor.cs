using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarCenter.Models
{
    public class Vendedor
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nome { get; set; } = string.Empty;

        [Display(Name = "Data de Admissão")]
        [DataType(DataType.Date)]
        public DateTime DataAdmissao { get; set; }

        public string Matricula { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Salario { get; set; }

        public ICollection<Nota> Notas { get; set; } = new List<Nota>();

        
        public static decimal CalcularComissaoPorVenda(decimal valorVenda)
        {
            if (valorVenda <= 50000.00m)
            {
                // 5% para vendas até 50.000
                return valorVenda * 0.05m;
            }
            else if (valorVenda > 50000.00m && valorVenda <= 200000.00m)
            {
                // 10% para vendas entre 50.001 e 200.000 (cobrindo o exemplo de 100k)
                return valorVenda * 0.10m;
            }
            else
            {
                // 15% para vendas acima de 200.000
                return valorVenda * 0.15m;
            }
        }

        
        public decimal CalcularComissao()
        {
            // 'Notas' não foi carregada ou está vazia, a comissão é zero.
            if (Notas == null || !Notas.Any())
            {
                return 0;
            }

            decimal comissaoTotal = 0;
            foreach (var nota in Notas)
            {
                //calcular a comissão de cada nota
                comissaoTotal += CalcularComissaoPorVenda(nota.ValorVenda);
            }

            return comissaoTotal;
        }
    }
}