namespace Core.Domain.Contract;

public interface IOcrService
{
    ValueTask<string> ReadTextFromReceipt(byte[] imageBytes, CancellationToken cancellationToken = default);
}