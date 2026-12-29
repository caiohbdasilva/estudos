using Microsoft.AspNetCore.Mvc;
using MyRecipeBook.Application.UseCases.User.Register;
using MyRecipeBook.Communication.Requests;
using MyRecipeBook.Communication.Responses;
using MyRecipeBook.Exception.ExceptionsBase;

namespace MyRecipeBook.Api.Controllers;

[Route("[controller]")]
[ApiController]

public class UsersController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ResponseRegisteredUserJSON), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorJSON), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(
        [FromBody]RequestRegisterUserAccauntsJSON request, 
        [FromServices] IRegisterUserAccountUseCase useCase)
    {
            var result = await useCase.Execute(request);

            return Created(string.Empty, result);
    }
}