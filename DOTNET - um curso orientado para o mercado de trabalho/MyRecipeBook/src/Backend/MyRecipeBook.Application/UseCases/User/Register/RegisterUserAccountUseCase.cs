using Mapster;
using MyRecipeBook.Communication.Requests;
using MyRecipeBook.Exception.ExceptionsBase;

namespace MyRecipeBook.Application.UseCases.User.Register;

public class RegisterUserAccountUseCase
{
    public void Execute(RequestRegisterUserAccauntsJSON request)
    {
        ValidateAndTrowOnFailures(request);

        var user = request.Adapt<Domain.Entities.User>();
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