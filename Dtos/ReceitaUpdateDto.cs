using System.ComponentModel.DataAnnotations;

namespace ApiFinanceiro.Dtos
{
    public class ReceitaUpdateDto : ReceitaDto
    {
        [Required(ErrorMessage = "O campo Situação é obrigatório")]
        public required string Situacao { get; set; }

        public DateOnly? DataRecebimento { get; set; }
    }
}
