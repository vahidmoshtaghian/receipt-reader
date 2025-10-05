#nullable disable
namespace Core.Domain.Dto;

public record PaymentResponse(string BankName, string TransactionNumber, DateTime? Date, decimal Price);
public record ReceiptImageRequest(string FileName, string ContentType, long Size, DateTime UploadedAt, string ImageData);