using MyRecipeBook.Application.UseCases.User.Register;
using MyRecipeBook.Communication.Requests;

namespace Validators.Tests.User.Register;

public class RegisterUserAccountValidatorTests
{
    [Fact]
    public void Sucsess()
    {
        //AAA
        //Arrange (Preparação)
        var request = new RequestRegisterUserAccauntsJSON
        {
            Name = "caiobinha",
            Email = "caiobinha@gmail.com",
            Password = "Caiobinha2408@"
        };
        var validator = new RegisterUserAccountValidator();
        
        //Act (Ação)
        var result = validator.Validate(request);
        
        //Assert (Validação)
        Assert.True(result.IsValid);
    }
}