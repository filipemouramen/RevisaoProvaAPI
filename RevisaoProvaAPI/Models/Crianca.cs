using System.ComponentModel.DataAnnotations;
using RevisaoProvaAPI.Validations;  

namespace RevisaoProvaAPI.Models
{
    public class Crianca
    {
        [Required(ErrorMessage = "O nome é obrigatório!")]
        [StringLength(255, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 a 255 caracteres!")]
        public string Nome { get; set; }

        [IdadeValidation]
        public int Idade { get; set; }

        [Required(ErrorMessage = "A rua é obrigatória!")]
        public string Rua { get; set; }

        [Required(ErrorMessage = "O número é obrigatório!")]
        public int Numero { get; set; }

        [Required(ErrorMessage = "O bairro é obrigatório!")]
        public string Bairro { get; set; }
        [Required(ErrorMessage = "A cidade é obrigatória!")]
        public string Cidade { get; set; }
        [Required(ErrorMessage = "O estado é obrigatório!")]
        public string Estado { get; set; }
        [Required(ErrorMessage = "O CEP é obrigatório!")]
        public string Cep { get; set; } = string.Empty;

        [Required(ErrorMessage = "O texto da cartinha é obrigatório!")]
        [StringLength(500, ErrorMessage = "O texto da cartinha deve ter até 500 caracteres!")]
        public string TextoCartinha { get; set; }
    }
}