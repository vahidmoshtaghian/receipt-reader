using Core.Domain.Dto;

namespace Core.Domain.Contract;

public interface IReceiptReaderService
{
    PaymentResponse ReadReceipt(string receiptString);
}