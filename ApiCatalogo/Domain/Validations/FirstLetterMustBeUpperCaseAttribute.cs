using System.ComponentModel.DataAnnotations;

namespace ApiCatalogo.Domain.Validations;

public class FirstLetterMustBeUpperCaseAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null || string.IsNullOrEmpty(value.ToString()))
        {
            return new ValidationResult("O nome deve ser obrigatoriamente informado ");
        }
        var firstLetter = value.ToString()?[0].ToString();

        if (firstLetter != firstLetter?.ToUpper())
        {
            return new ValidationResult("A primeira letra  deve ser obrigatoriamente maiúscula ");
        }

        return ValidationResult.Success;
    }
}
