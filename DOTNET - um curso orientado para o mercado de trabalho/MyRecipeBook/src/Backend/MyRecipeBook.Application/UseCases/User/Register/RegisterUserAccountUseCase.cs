using Mapster;
using MyRecipeBook.Communication.Requests;
using MyRecipeBook.Domain.Security.PasswordHashing;
using MyRecipeBook.Exception.ExceptionsBase;

namespace MyRecipeBook.Application.UseCases.User.Register;

public class RegisterUserAccountUseCase : IRegisterUserAccountUseCase
{
    private readonly IPasswordHasher _passwordHasher;
    public RegisterUserAccountUseCase(IPasswordHasher passwordHasher)
    {
        _passwordHasher = passwordHasher;
    }
    public void Execute(RequestRegisterUserAccauntsJSON request)
    {
        ValidateAndTrowOnFailures(request);

        var user = request.Adapt<Domain.Entities.User>();
        user.Password = _passwordHasher.HashPassword(request.Password);
    }

    private void ValidateAndTrowOnFailures(RequestRegisterUserAccauntsJSON request)
    {
        var validator = new RegisterUserAccountValidator();
        var result = validator.Validate(request);

        if (!result.IsValid)
        {
            var errorMessage = result.Errors.Select(error =>error.ErrorMessage).ToList();
            
            throw new ErrorOnValidationException(errorMessage);
        }
    }
}