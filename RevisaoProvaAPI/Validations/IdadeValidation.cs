using System.ComponentModel.DataAnnotations;

namespace RevisaoProvaAPI.Validations
{
    public class IdadeValidation : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is int idade)
            {
                if (idade < 0 || idade > 15)
                {
                    return new ValidationResult("A idade deve ser entre 0 e 15 anos");
                }
                return ValidationResult.Success;

            }
            return new ValidationResult("Idade inválida!");
        }
    }
}