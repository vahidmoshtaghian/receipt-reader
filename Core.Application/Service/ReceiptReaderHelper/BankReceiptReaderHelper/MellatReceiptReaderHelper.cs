using System.Text.RegularExpressions;
using Core.Application.Service.ReceiptReaderHelper.BankReceiptReaderHelper.Base;

namespace Core.Application.Service.ReceiptReaderHelper.BankReceiptReaderHelper;

public class MellatReceiptReaderHelper : IReceiptReaderHelper
{
    public decimal ExtractPrice(string inputText)
    {
        const string priceLabel = "مبلغ";
        var index = inputText.IndexOf(priceLabel, StringComparison.Ordinal);
        if (index < 0)
            return 0;

        var remainder = inputText[(index + priceLabel.Length)..].Trim();
        var price = Regex.Match(remainder, @"\d+[,.]?\d*").Value;

        return decimal.Parse(price);
    }

    public DateTime? ExtractDate(string text)
    {
        const string dateLabel = "تاریخ";
        var index = text.IndexOf(dateLabel, StringComparison.Ordinal);
        if (index < 0)
            return null;

        var remainder = text[(index + dateLabel.Length)..].Trim();
        var date = Regex.Match(remainder, @"\d{4}/\d{2}/\d{2}").Value;

        return DateTime.Parse(date);
    }

    public string ExtractTransactionNumber(string text)
    {
        const string transLabel = "شماره پیگیری";
        var index = text.IndexOf(transLabel, StringComparison.Ordinal);
        if (index < 0)
            return string.Empty;

        var remainder = text[(index + transLabel.Length)..].Trim();
        var transNum = Regex.Match(remainder, @"\d+").Value;

        return transNum;
    }
}