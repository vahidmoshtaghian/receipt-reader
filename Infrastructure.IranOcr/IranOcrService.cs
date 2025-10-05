using Core.Domain.Contract;
using Core.Domain.Setting;
using RestSharp;

namespace Infrastructure.IranOcr;

public class IranOcrService(IranOcrConfig config) : IOcrService
{
    public async ValueTask<string> ReadTextFromReceipt(byte[] imageBytes, CancellationToken cancellationToken = default)
    {
        using RestClient client = new("https://www.iranocr.ir/api");
        var imageToken = await CreateText(client, imageBytes, cancellationToken);

        return await GetText(client, imageToken, cancellationToken);
    }

    private async ValueTask<string> CreateText(RestClient client, byte[] imageBytes,
        CancellationToken cancellationToken)
    {
        const string imageName = "receipt.jpg";
        RestRequest readPictureRequest = new("OCR_Picture", Method.Post);
        readPictureRequest.AddParameter("UserName", config.Username);
        readPictureRequest.AddParameter("WebServiceKey", config.WebServiceKey);
        readPictureRequest.AddParameter("WebServicePassword", config.Password);
        readPictureRequest.AddParameter("PictureFileName", imageName);
        readPictureRequest.AddParameter("PictureContentType", "image/jpg");
        readPictureRequest.AddParameter("LanguageTag", "fa");
        readPictureRequest.AddFile("file", imageBytes, imageName);
        var pictureResponse = await client.ExecuteAsync<string>(readPictureRequest, cancellationToken);
        var imageToken = pictureResponse.Content;

        if (!pictureResponse.IsSuccessStatusCode || string.IsNullOrWhiteSpace(imageToken) ||
            imageToken.Contains("ERR"))
            throw new ArgumentException("Failed to read receipt. Error: " + pictureResponse.Content);

        return imageToken;
    }

    private static async ValueTask<string> GetText(RestClient client, string imageToken, CancellationToken cancellationToken)
    {
        RestRequest getTextRequest = new("Get_TXT ", Method.Post);
        getTextRequest.AddParameter("FileID", imageToken);
        var imageContentResponse = await client.ExecuteAsync<string>(getTextRequest, cancellationToken);

        if (!imageContentResponse.IsSuccessStatusCode || string.IsNullOrWhiteSpace(imageContentResponse.Content) ||
            imageContentResponse.Content.Contains("ERR"))
            throw new ArgumentException("Failed to get text receipt. Error: " + imageContentResponse.Content);

        return imageContentResponse.Content;
    }
}