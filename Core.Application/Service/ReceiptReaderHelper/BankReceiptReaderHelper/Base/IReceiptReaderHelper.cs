namespace Core.Application.Service.ReceiptReaderHelper.BankReceiptReaderHelper.Base;

public interface IReceiptReaderHelper
{
    decimal ExtractPrice(string inputText);
    DateTime? ExtractDate(string text);
    string ExtractTransactionNumber(string text);
}