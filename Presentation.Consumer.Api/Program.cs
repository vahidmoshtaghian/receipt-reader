using System.Text.Json;
using Core.Domain.Contract;
using Core.Domain.Dto;
using Core.Domain.EnumType;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RabbitMqService;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddRabbitMq(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapPost("/UploadImage", async (
        [FromForm] IFormFile file,
        [FromServices] IMessageQueueService messageQueueService,
        CancellationToken cancellationToken
    ) =>
    {
        try
        {
            if (file.Length == 0)
                return Results.BadRequest(new { error = "No image file provided" });

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                return Results.BadRequest(new { error = "Invalid file type. Only image files are allowed." });
            }

            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);
            var imageBytes = memoryStream.ToArray();

            ReceiptImageRequest message = new(file.FileName, file.ContentType, file.Length, DateTime.UtcNow,
                    Convert.ToBase64String(imageBytes));

            await messageQueueService.Send(MessageQueueType.NeedToExtractText, message, cancellationToken);

            var tcs = new TaskCompletionSource<IResult>();
            await messageQueueService.ReadyToReceive(MessageQueueType.TextExtracted, mqMessage =>
            {
                var response = JsonSerializer.Deserialize<PaymentResponse>(mqMessage);
                if (response is not null)
                    tcs.TrySetResult(Results.Ok(response));
                else
                    tcs.TrySetResult(Results.BadRequest(new { error = "Invalid response from queue" }));
                
                return Task.CompletedTask;
            }, cancellationToken);

            return await tcs.Task;
        }
        catch (Exception ex)
        {
            return Results.Problem(
                detail: ex.Message,
                statusCode: 500,
                title: "Error uploading image"
            );
        }
    })
    .WithName("UploadImage")
    .WithOpenApi()
    .Accepts<IFormFile>("multipart/form-data")
    .Produces(200)
    .Produces(400)
    .Produces(500)
    .DisableAntiforgery();

app.Run();