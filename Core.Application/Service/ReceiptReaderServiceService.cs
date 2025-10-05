using Core.Application.Service.ReceiptReaderHelper;
using Core.Application.Service.ReceiptReaderHelper.BankReceiptReaderHelper.Base;
using Core.Domain.Contract;
using Core.Domain.Dto;
using Core.Domain.EnumType;
using Microsoft.Extensions.DependencyInjection;

namespace Core.Application.Service;

public class ReceiptReaderServiceService(IServiceProvider provider) : IReceiptReaderService
{
    public PaymentResponse ReadReceipt(string receiptString)
    {
        var bank = GetBankName(receiptString);
        var service = provider.GetRequiredKeyedService<IReceiptReaderHelper>(bank.type);

        var price = service.ExtractPrice(receiptString);
        var date = service.ExtractDate(receiptString);
        var transactionNumber = service.ExtractTransactionNumber(receiptString);

        return new(bank.name, transactionNumber, date, price);
    }

    private (BankType type, string name) GetBankName(string text)
    {
        HashSet<( BankType type, string name)> banks =
        [
            (BankType.Mellat, "بانک ملت"),
            (BankType.Melli, "بانک ملی")
        ];

        foreach (var keyword in banks)
        {
            if (text.Contains(keyword.name))
                return keyword;
        }

        throw new IndexOutOfRangeException("Bank not supported");
    }
}