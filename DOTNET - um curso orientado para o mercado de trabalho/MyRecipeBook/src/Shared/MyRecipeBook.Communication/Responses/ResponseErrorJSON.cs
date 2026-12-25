namespace MyRecipeBook.Communication.Responses;

public class ResponseErrorJSON
{
    public List<string> Errors { get; private set; }

    public ResponseErrorJSON(List<string> errorMessages) => Errors = errorMessages;

    public ResponseErrorJSON(string errorMessage) => Errors = [errorMessage];
}