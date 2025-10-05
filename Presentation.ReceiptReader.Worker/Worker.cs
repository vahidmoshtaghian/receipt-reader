using System.Text.Json;
using Core.Domain.Contract;
using Core.Domain.Dto;
using Core.Domain.EnumType;
using Core.Domain.Extension;

namespace Presentation.ReceiptReader.Worker;

public class Worker(ILogger<Worker> logger, IServiceScopeFactory scopeFactory) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        var provider = scopeFactory.CreateScope().ServiceProvider;
        var messageQueueService = provider.GetRequiredService<IMessageQueueService>();

        while (!cancellationToken.IsCancellationRequested)
        {
            await messageQueueService.ReadyToReceive(MessageQueueType.NeedToExtractText, OnReceiveMessage,
                cancellationToken);
            await Task.Delay(1000, cancellationToken);
        }

        return;

        async Task OnReceiveMessage(string message)
        {
            try
            {
                // var pureText = ExampleMellatReceiptResult;
                var request =JsonSerializer.Deserialize<ReceiptImageRequest>(message);
                if(request is null)
                    throw new ArgumentException("Invalid json format");
                var imageBytes = Convert.FromBase64String(request.ImageData);

                var pureText = await provider.GetRequiredService<IOcrService>()
                    .ReadTextFromReceipt(imageBytes, cancellationToken);
                pureText = pureText.ConvertPersianToEnglishNumber();

                var payment = provider.GetRequiredService<IReceiptReaderService>().ReadReceipt(pureText);

                await messageQueueService.Send(MessageQueueType.TextExtracted, payment, cancellationToken);
            }
            catch (Exception e)
            {
                if (logger.IsEnabled(LogLevel.Information))
                    logger.LogError("Error : {time} - {Message}", DateTimeOffset.Now, e.Message);
            }
            finally
            {
                if (logger.IsEnabled(LogLevel.Information))
                {
                    logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                }
            }
        }
    }
}