namespace MyRecipeBook.Communication.Responses;

public class ResponseRegisteredUserJSON
{
    public string Name { get; set; } = string.Empty;

    public ResponseTokensJSON Tokens { get; set; } = new ResponseTokensJSON();
}