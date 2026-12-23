using FluentValidation;
using MyRecipeBook.Communication.Requests;

namespace MyRecipeBook.Application.UseCases.User.Register;

public class RegisterUserAccountValidator : AbstractValidator<RequestRegisterUserAccauntsJSON>
{
    public RegisterUserAccountValidator()
    {
        RuleFor(user => user.Name).NotEmpty().WithMessage("O nome não pode ser vazio.");
        RuleFor(user => user.Email).NotEmpty().WithMessage("O email não pode ser vazio.");
        RuleFor(user => user.Password).NotEmpty().WithMessage("A senha não pode ser vazio.");
        When(user => string.IsNullOrWhiteSpace(user.Email) == false, () =>
        {
            RuleFor(user => user.Email).EmailAddress().WithMessage("O email deve ser válido!");
        });
    }
}