using Microsoft.AspNetCore.Mvc;
using MyRecipeBook.Application.UseCases.User.Register;
using MyRecipeBook.Communication.Requests;
using MyRecipeBook.Exception.ExceptionsBase;

namespace MyRecipeBook.Api.Controllers;

[Route("[controller]")]
[ApiController]

public class UsersController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Register(
        [FromBody]RequestRegisterUserAccauntsJSON request, 
        [FromServices] IRegisterUserAccountUseCase useCase)
    {
            await useCase.Execute(request);

            return Ok();
    }
}